using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.BuildingBlocks.CentralAudit.Tests;

/// <summary>
/// MOD-0021-FU03 DL-2 (G-c) — the refusal record of a REGULATED declaration (<see cref="ICentralAuditRegulated"/>): a failed
/// command is classified by its declaration and leaves one Failed / Denied row OUTSIDE its aborted transaction (or nothing,
/// when the declaration says NotRecorded); an unregulated declaration behaves as today. AC-6, AC-7, AC-8, AC-22, AC-32, AC-33,
/// AC-35 (cases 1–2), and the DL-1 acceptance's open item: a classifier that throws abandons the event.
/// </summary>
[Collection(CentralAuditMongoCollection.Name)]
public sealed class CentralAuditRefusalTests(CentralAuditTestMongo mongo)
{
    /// <summary>AC-6 (real Mongo) — the business write and its enlisted row abort together; the Failed row is a separate insert.</summary>
    [Fact]
    public async Task Regulated_command_that_throws_leaves_one_failed_row_outside_the_aborted_transaction()
    {
        var database = mongo.CreateDatabase();
        await MongoOutbox.CreateAsync(database);
        await database.CreateCollectionAsync("widgets");
        var widgets = database.GetCollection<BsonDocument>("widgets");
        using var host = new CoreHost(services =>
        {
            services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(failureReasons: ["widget-write-failed"]));
            services.Replace(ServiceDescriptor.Scoped<ICentralAuditOutboxStore>(_ => new MongoCentralAuditOutboxStore(database)));
        });

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() => host.RunAsync<Guid>(
            new RegulatedCaseDeclaration(),
            nameof(RegulatedCaseDeclaration),
            async ct =>
            {
                using var session = await mongo.Client.StartSessionAsync(cancellationToken: ct);
                return await session.WithTransactionAsync<Guid>(async (s, t) =>
                {
                    await widgets.InsertOneAsync(s, new BsonDocument { { "_id", "widget-1" }, { "version", 1 } }, cancellationToken: t);
                    await CentralAuditTransaction.EnlistAsync(s, RegulatedCaseDeclaration.CaseId, t);
                    throw new InvalidOperationException("widget write failed (test)");
                }, cancellationToken: ct);
            },
            id => CentralAuditEnding.Succeeded(id)));
        Assert.Equal("widget write failed (test)", thrown.Message);

        Assert.Equal(0, await widgets.CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty));
        var row = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(CentralAuditFailureClass.FailedOutcome, row.Outcome);
        Assert.Equal("widget-write-failed", row.FailureReason);
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, row.Status);
        Assert.False(row.WrittenInCommandTransaction);
        Assert.Equal(Harness.Tenant, row.TenantId);
        Assert.Equal(nameof(RegulatedCaseDeclaration), row.RequestType);
        Assert.Equal("CaseIntake", row.EntityType);
    }

    /// <summary>AC-7 — without the marker a failed command leaves nothing, whatever way it failed.</summary>
    [Theory]
    [InlineData(Ending.Throws)]
    [InlineData(Ending.AnswersFailure)]
    [InlineData(Ending.TransactionAbortsThenFails)]
    [InlineData(Ending.TransactionCommitsThenFails)]
    public async Task Unregulated_command_that_fails_leaves_nothing_as_today(Ending ending)
    {
        using var harness = new Harness(configure: services =>
            services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(failureReasons: ["widget-write-failed"])));

        if (ending is Ending.Throws or Ending.TransactionCommitsThenFails)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => harness.SendAsync(new CreateWidgetCommand(ending)));
        }
        else
        {
            Assert.False((await harness.SendAsync(new CreateWidgetCommand(ending))).IsSuccessful);
        }

        Assert.DoesNotContain(harness.Store.Rows, r => r.Outcome is not null);
        Assert.All(harness.Store.Rows, r => Assert.Equal(CentralAuditOutboxStatus.Abandoned, r.Status));
    }

    /// <summary>AC-8 — a failed envelope is NOT a denial: Denied only when the declaration's classifier says so.</summary>
    [Fact]
    public async Task Denied_is_written_only_when_the_body_reports_it()
    {
        using var harness = new Harness(configure: services =>
            services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(failureReasons: ["widget-not-found", "widget-locked-by-owner"])));

        Assert.False((await harness.SendAsync(new RefusedWidgetCommand(Refusal.NotFound))).IsSuccessful);
        var failed = Assert.Single(harness.Store.Rows);
        Assert.Equal(CentralAuditFailureClass.FailedOutcome, failed.Outcome);
        Assert.Equal("widget-not-found", failed.FailureReason);

        Assert.False((await harness.SendAsync(new RefusedWidgetCommand(Refusal.LockedByOwner))).IsSuccessful);
        var denied = Assert.Single(harness.Store.Rows, r => r.Id != failed.Id);
        Assert.Equal(CentralAuditFailureClass.DeniedOutcome, denied.Outcome);
        Assert.Equal("widget-locked-by-owner", denied.FailureReason);

        Assert.Single(harness.Store.Rows, r => r.Outcome == CentralAuditFailureClass.DeniedOutcome);
    }

    /// <summary>AC-32 — a SupplyChain-shaped 400 validation envelope: the declaration says NotRecorded → no row; a 409 → a row.</summary>
    [Fact]
    public async Task Regulated_validation_envelope_is_not_recorded_when_the_declaration_classifies_it_so()
    {
        using var harness = new Harness(configure: services =>
            services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(failureReasons: ["SHIPMENT_CONFLICT"])));

        var validation = await harness.SendAsync(new ShipWidgetCommand(400, "VALIDATION_ERROR"));
        Assert.False(validation.IsSuccessful);
        Assert.Empty(harness.Store.Rows);

        var conflict = await harness.SendAsync(new ShipWidgetCommand(409, "SHIPMENT_CONFLICT"));
        Assert.False(conflict.IsSuccessful);
        var row = Assert.Single(harness.Store.Rows);
        Assert.Equal(CentralAuditFailureClass.FailedOutcome, row.Outcome);
        Assert.Equal("SHIPMENT_CONFLICT", row.FailureReason);
    }

    /// <summary>AC-32 — the marker carries the classifier as a REQUIRED member returning the Abstractions type.</summary>
    [Fact]
    public void Regulated_marker_requires_a_failure_classifier()
    {
        var marker = typeof(ICentralAuditRegulated);
        Assert.True(marker.IsInterface);
        Assert.Contains(typeof(ICentralAuditDeclaration), marker.GetInterfaces());

        var method = Assert.Single(marker.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly),
            m => m.Name == "ClassifyFailure");
        Assert.True(method.IsAbstract, "ClassifyFailure must be a required member (no default implementation)");
        Assert.Equal("CentralAuditFailureClass", method.ReturnType.Name);
        Assert.Equal(new[] { typeof(object), typeof(Exception) }, method.GetParameters().Select(p => p.ParameterType));
    }

    /// <summary>AC-32 — the MediatR-less runner classifies through the declaration: NotRecorded → nothing; an exception → Failed.</summary>
    [Fact]
    public async Task Runner_without_mediatr_classifies_failures_through_the_declaration()
    {
        var declaration = new CaseDecisionDeclaration();
        using var host = new CoreHost(services =>
            services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(failureReasons: ["case-decision-failed", "case-decision-refused"])));

        // Not succeeded, a validation answer → the declaration says NotRecorded → nothing.
        var answer = await host.RunAsync(declaration, nameof(CaseDecisionDeclaration),
            _ => Task.FromResult("validation"), _ => CentralAuditEnding.NotSucceeded);
        Assert.Equal("validation", answer);
        Assert.Empty(host.Store.Rows);
        Assert.Equal(("validation", null), declaration.Seen.Single());

        // Not succeeded, another answer → Failed with the declaration's code.
        await host.RunAsync(declaration, nameof(CaseDecisionDeclaration), _ => Task.FromResult("refused"), _ => CentralAuditEnding.NotSucceeded);
        Assert.Equal("case-decision-refused", Assert.Single(host.Store.Rows).FailureReason);

        // The body throws → the declaration sees the exception (and no response) → Failed.
        await Assert.ThrowsAsync<InvalidOperationException>(() => host.RunAsync<string>(declaration, nameof(CaseDecisionDeclaration),
            _ => throw new InvalidOperationException("decision store down (test)"), _ => CentralAuditEnding.Succeeded(null)));
        Assert.Equal(2, host.Store.Rows.Count);
        Assert.Single(host.Store.Rows, r => r.FailureReason == "case-decision-failed");
        Assert.Equal(3, declaration.Seen.Count);
        Assert.Null(declaration.Seen[2].Response);
        Assert.Equal("InvalidOperationException", declaration.Seen[2].Exception);
        Assert.All(host.Store.Rows, r => Assert.Equal(CentralAuditOutboxStatus.PendingV2, r.Status));
    }

    /// <summary>AC-32 — the failure class (and the marker that returns it) live in the dependency-free Abstractions assembly.</summary>
    [Fact]
    public void Failure_class_type_lives_in_abstractions()
    {
        const string abstractions = "Diten.BuildingBlocks.CentralAudit.Abstractions";
        Assert.Equal(abstractions, typeof(CentralAuditFailureClass).Assembly.GetName().Name);
        Assert.Equal(abstractions, typeof(ICentralAuditRegulated).Assembly.GetName().Name);
        Assert.Same(typeof(ICentralAuditDeclaration).Assembly, typeof(CentralAuditFailureClass).Assembly);
        Assert.Empty(typeof(CentralAuditFailureClass).Assembly.GetReferencedAssemblies()
            .Where(a => a.Name?.StartsWith("Diten", StringComparison.Ordinal) == true || a.Name?.StartsWith("MongoDB", StringComparison.Ordinal) == true));
    }

    /// <summary>AC-6 — Platform AuditOutcome: Failed = 2, Denied = 3; a success 1, an orphan 4 as before; the reason as metadata.</summary>
    [Fact]
    public async Task Failed_row_is_sent_with_platform_outcome_2_and_denied_with_3()
    {
        using var harness = new Harness();
        var client = harness.Get<ICentralAuditPlatformClient>();

        var failed = MongoOutbox.Row(CentralAuditOutboxStatus.PendingV2, DateTime.UtcNow);
        failed.Outcome = CentralAuditFailureClass.FailedOutcome;
        failed.FailureReason = "widget-not-found";
        var denied = MongoOutbox.Row(CentralAuditOutboxStatus.PendingV2, DateTime.UtcNow);
        denied.Outcome = CentralAuditFailureClass.DeniedOutcome;
        denied.FailureReason = "widget-locked-by-owner";
        var succeeded = MongoOutbox.Row(CentralAuditOutboxStatus.Pending, DateTime.UtcNow);
        var orphan = MongoOutbox.Row(CentralAuditOutboxStatus.Pending, DateTime.UtcNow);
        orphan.ConfirmedByCommand = false;

        foreach (var record in new[] { failed, denied, succeeded, orphan })
        {
            Assert.Equal(CentralAuditDeliveryOutcome.Accepted, (await client.SendAsync(record, CancellationToken.None)).Outcome);
        }

        var payloads = harness.Platform.Calls.Select(c => JsonDocument.Parse(c.Body).RootElement).ToList();
        Assert.Equal(new[] { 2, 3, 1, 4 }, payloads.Select(p => p.GetProperty("outcome").GetInt32()));
        Assert.Equal("widget-not-found", payloads[0].GetProperty("metadata").GetProperty("failureReason").GetString());
        Assert.Equal("widget-locked-by-owner", payloads[1].GetProperty("metadata").GetProperty("failureReason").GetString());
        Assert.False(payloads[2].GetProperty("metadata").TryGetProperty("failureReason", out _));
        Assert.False(payloads[3].GetProperty("metadata").TryGetProperty("failureReason", out _));
    }

    /// <summary>AC-8 / K-8 — only the code reaches the row, the log and Platform: never the exception's message or stack.</summary>
    [Fact]
    public async Task Failure_reason_never_carries_exception_message_or_stack()
    {
        using var harness = new Harness(configure: services =>
            services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(failureReasons: ["case-intake-failed"])));

        await Assert.ThrowsAsync<InvalidOperationException>(() => harness.SendAsync(new FailingCaseIntakeCommand()));

        var row = Assert.Single(harness.Store.Rows);
        Assert.Equal("case-intake-failed", row.FailureReason);
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, row.Status);
        await harness.Get<ICentralAuditPlatformClient>().SendAsync(row, CancellationToken.None);

        var everything = string.Join("\n", new[]
            {
                string.Join("|", typeof(CentralAuditOutboxRecord).GetProperties().Select(p => p.GetValue(row)?.ToString())),
                string.Join("\n", harness.Logs.Entries.Select(e => e.Message)),
                string.Join("\n", harness.Platform.Calls.Select(c => c.Body))
            });
        Assert.DoesNotContain(FailingCaseIntakeCommand.Patient, everything, StringComparison.Ordinal);
        Assert.DoesNotContain("FailingCaseIntakeHandler", everything, StringComparison.Ordinal);
        Assert.DoesNotContain(" at ", string.Join("|", typeof(CentralAuditOutboxRecord).GetProperties().Select(p => p.GetValue(row)?.ToString())), StringComparison.Ordinal);
    }

    /// <summary>
    /// DL-1 acceptance's open item — classify (or ClassifyFailure) throwing abandons the event (no event left open on the
    /// recorder's stack) and the classifier's exception reaches the caller unchanged.
    /// </summary>
    [Fact]
    public async Task Classifier_exception_abandons_the_event_and_reaches_the_caller()
    {
        // classify throws after the body enlisted in a committed transaction.
        using (var host = new ScopedCoreHost())
        {
            var session = FakeSession.Start();
            var thrown = await Assert.ThrowsAsync<FormatException>(() => host.Runner.RunAsync(
                new CaseIntakeDeclaration(),
                nameof(CaseIntakeDeclaration),
                async ct =>
                {
                    await CentralAuditTransaction.EnlistAsync(session.Handle, CaseIntakeDeclaration.CaseId, ct);
                    session.Commit();
                    return CaseIntakeDeclaration.CaseId;
                },
                _ => throw new FormatException("classifier failed (test)")));
            Assert.Equal("classifier failed (test)", thrown.Message);
            Assert.Equal(CentralAuditOutboxStatus.Abandoned, Assert.Single(host.Store.Rows).Status);
            await host.AssertNoEventLeftOpenAsync();
        }

        // ClassifyFailure throws for a regulated command that answered a failure.
        using (var host = new ScopedCoreHost())
        {
            var session = FakeSession.Start();
            var thrown = await Assert.ThrowsAsync<NotSupportedException>(() => host.Runner.RunAsync(
                new ThrowingClassifierDeclaration(),
                nameof(ThrowingClassifierDeclaration),
                async ct =>
                {
                    await CentralAuditTransaction.EnlistAsync(session.Handle, CaseIntakeDeclaration.CaseId, ct);
                    session.Commit();
                    return Guid.Empty;
                },
                _ => CentralAuditEnding.NotSucceeded));
            Assert.Equal("ClassifyFailure failed (test)", thrown.Message);
            Assert.Equal(CentralAuditOutboxStatus.Abandoned, Assert.Single(host.Store.Rows).Status);
            await host.AssertNoEventLeftOpenAsync();
        }
    }

    /// <summary>AC-22 — an unknown category / operation name of a regulated declaration is refused before the body (both paths).</summary>
    [Fact]
    public async Task Regulated_declaration_with_unknown_category_refuses_before_the_body()
    {
        using var core = new CoreHost();
        var runs = 0;
        var refused = await Assert.ThrowsAsync<InvalidOperationException>(() => core.RunAsync(
            new UnknownCategoryDeclaration(), nameof(UnknownCategoryDeclaration),
            _ => { runs++; return Task.FromResult(1); }, _ => CentralAuditEnding.Succeeded(null)));
        Assert.StartsWith(CentralAuditCommandRunner.DeclarationUnknown, refused.Message, StringComparison.Ordinal);
        Assert.Equal(0, runs);
        Assert.Empty(core.Store.Rows);

        using var harness = new Harness();
        UnknownCategoryWidgetHandler.Runs = 0;
        var viaMediatr = await Assert.ThrowsAsync<InvalidOperationException>(() => harness.SendAsync(new UnknownCategoryWidgetCommand()));
        Assert.StartsWith(CentralAuditCommandRunner.DeclarationUnknown, viaMediatr.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("NotAPlatformCategory", viaMediatr.Message, StringComparison.Ordinal);
        Assert.Equal(0, UnknownCategoryWidgetHandler.Runs);
        Assert.Empty(harness.Store.Rows);
    }

    /// <summary>AC-33 — a catalogued write event name reaches the row (a V2 row: PendingV2) and Platform's Metadata["eventName"].</summary>
    [Fact]
    public async Task Write_event_name_reaches_the_platform_payload()
    {
        using var harness = new Harness(configure: services =>
            services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(eventNames: [NamedWidgetCommand.Name])));

        Assert.True((await harness.SendAsync(new NamedWidgetCommand())).IsSuccessful);
        var row = Assert.Single(harness.Store.Rows);
        Assert.Equal(NamedWidgetCommand.Name, row.EventName);
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, row.Status);

        Assert.Equal(CentralAuditDeliveryOutcome.Accepted, (await harness.Get<ICentralAuditPlatformClient>().SendAsync(row, CancellationToken.None)).Outcome);
        var payload = JsonDocument.Parse(Assert.Single(harness.Platform.Calls).Body).RootElement;
        Assert.Equal(NamedWidgetCommand.Name, payload.GetProperty("metadata").GetProperty("eventName").GetString());
        Assert.Equal(1, payload.GetProperty("outcome").GetInt32());
    }

    /// <summary>AC-35 (cases 1–2; read cases 3–4 are DL-4) — outside the catalog, or no catalog at all → refused before the body.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public async Task Event_name_not_in_the_service_catalog_is_refused(int @case)
    {
        if (@case >= 3)
        {
            // DL-4 (AC-37) — the read cases: (3) event name outside the catalog, (4) no catalog; load is never called.
            await ReadCases.EventNameOutsideTheCatalogIsRefusedAsync(@case);
            return;
        }

        const string outside = "pvg.case-intake.ahmet-yilmaz";
        const string catalogued = "pvg.case-intake.created";
        using var host = new CoreHost(services =>
        {
            if (@case == 1)
            {
                services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(eventNames: [catalogued]));
            }
        });

        var runs = 0;
        var refused = await Assert.ThrowsAsync<ArgumentException>(() => host.RunAsync(
            new NamedCaseDeclaration(@case == 1 ? outside : catalogued), nameof(NamedCaseDeclaration),
            _ => { runs++; return Task.FromResult(1); }, _ => CentralAuditEnding.Succeeded(null)));

        Assert.Equal(0, runs);
        Assert.Empty(host.Store.Rows);
        Assert.DoesNotContain("ahmet", refused.Message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("case-intake", refused.Message, StringComparison.Ordinal);
    }
}

// ── declarations and commands of the DL-2 tests ──────────────────────────────────────────────────────────────────────

/// <summary>A regulated MediatR-less declaration (what PVG marks its case commands with).</summary>
public sealed record RegulatedCaseDeclaration : ICentralAuditRegulated
{
    public static readonly Guid CaseId = Guid.Parse("50150150-0000-4000-8000-0000000000e4");

    public CentralAuditMetadata CentralAudit => new("MasterData", "Create", "CaseIntake", "case-intake");

    public Guid? CentralAuditEntityId(object? response) => response as Guid?;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) =>
        CentralAuditFailureClass.Failed("widget-write-failed");
}

/// <summary>Records what the runner hands its classifier.</summary>
public sealed class CaseDecisionDeclaration : ICentralAuditRegulated
{
    public List<(string? Response, string? Exception)> Seen { get; } = [];

    public CentralAuditMetadata CentralAudit => new("MasterData", "Update", "CaseDecision", "case-intake");

    public Guid? CentralAuditEntityId(object? response) => null;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception)
    {
        Seen.Add((response as string, exception?.GetType().Name));
        return exception is not null
            ? CentralAuditFailureClass.Failed("case-decision-failed")
            : response as string == "validation"
                ? CentralAuditFailureClass.NotRecorded
                : CentralAuditFailureClass.Failed("case-decision-refused");
    }
}

public sealed record ThrowingClassifierDeclaration : ICentralAuditRegulated
{
    public CentralAuditMetadata CentralAudit => new("MasterData", "Update", "CaseDecision", "case-intake");

    public Guid? CentralAuditEntityId(object? response) => null;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) =>
        throw new NotSupportedException("ClassifyFailure failed (test)");
}

public sealed record UnknownCategoryDeclaration : ICentralAuditRegulated
{
    public CentralAuditMetadata CentralAudit => new("NotAPlatformCategory", "Create", "CaseIntake", "case-intake");

    public Guid? CentralAuditEntityId(object? response) => null;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => CentralAuditFailureClass.Failed("x");
}

public sealed record NamedCaseDeclaration(string Name) : ICentralAuditEventName
{
    public string CentralAuditEventName => Name;

    public CentralAuditMetadata CentralAudit => new("MasterData", "Create", "CaseIntake", "case-intake");

    public Guid? CentralAuditEntityId(object? response) => null;
}

public enum Refusal
{
    NotFound,
    LockedByOwner
}

/// <summary>A regulated command whose handler answers a failed envelope; the declaration knows which failure it was.</summary>
public sealed record RefusedWidgetCommand(Refusal Refusal) : IRequest<Result<WidgetView>>, ICentralAuditRegulated
{
    public CentralAuditMetadata CentralAudit => new("MasterData", "Update", "Widget", "widget-catalog");

    public Guid? CentralAuditEntityId(object? response) => null;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => Refusal == Refusal.LockedByOwner
        ? CentralAuditFailureClass.Denied("widget-locked-by-owner")
        : CentralAuditFailureClass.Failed("widget-not-found");
}

internal sealed class RefusedWidgetHandler : IRequestHandler<RefusedWidgetCommand, Result<WidgetView>>
{
    public Task<Result<WidgetView>> Handle(RefusedWidgetCommand request, CancellationToken ct) => Task.FromResult(Result<WidgetView>.Fail());
}

/// <summary>SupplyChain's envelope shape (Response.cs): StatusCode + ErrorCode; IsSuccessful looks at 2xx only.</summary>
public sealed class StatusEnvelope
{
    public int StatusCode { get; init; }
    public string? ErrorCode { get; init; }
    public bool IsSuccessful => StatusCode is >= 200 and < 300;
}

public sealed record ShipWidgetCommand(int StatusCode, string ErrorCode) : IRequest<StatusEnvelope>, ICentralAuditRegulated
{
    public CentralAuditMetadata CentralAudit => new("MasterData", "Update", "Shipment", "widget-catalog");

    public Guid? CentralAuditEntityId(object? response) => null;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => response is StatusEnvelope { StatusCode: 400, ErrorCode: "VALIDATION_ERROR" }
        ? CentralAuditFailureClass.NotRecorded
        : CentralAuditFailureClass.Failed((response as StatusEnvelope)?.ErrorCode ?? "shipment-failed");
}

internal sealed class ShipWidgetHandler : IRequestHandler<ShipWidgetCommand, StatusEnvelope>
{
    public Task<StatusEnvelope> Handle(ShipWidgetCommand request, CancellationToken ct) =>
        Task.FromResult(new StatusEnvelope { StatusCode = request.StatusCode, ErrorCode = request.ErrorCode });
}

/// <summary>Throws with a message that carries a patient's name — it must reach nothing.</summary>
public sealed record FailingCaseIntakeCommand : IRequest<Result<WidgetView>>, ICentralAuditRegulated
{
    public const string Patient = "Ahmet Yılmaz";

    public CentralAuditMetadata CentralAudit => new("MasterData", "Create", "CaseIntake", "case-intake");

    public Guid? CentralAuditEntityId(object? response) => null;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => CentralAuditFailureClass.Failed("case-intake-failed");
}

internal sealed class FailingCaseIntakeHandler : IRequestHandler<FailingCaseIntakeCommand, Result<WidgetView>>
{
    public Task<Result<WidgetView>> Handle(FailingCaseIntakeCommand request, CancellationToken ct) =>
        throw new InvalidOperationException($"case of {FailingCaseIntakeCommand.Patient} could not be saved (test)");
}

public sealed record UnknownCategoryWidgetCommand : IRequest<Result<WidgetView>>, ICentralAuditRegulated
{
    public CentralAuditMetadata CentralAudit => new("NotAPlatformCategory", "Create", "Widget", "widget-catalog");

    public Guid? CentralAuditEntityId(object? response) => null;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => CentralAuditFailureClass.Failed("x");
}

internal sealed class UnknownCategoryWidgetHandler : IRequestHandler<UnknownCategoryWidgetCommand, Result<WidgetView>>
{
    public static int Runs;

    public Task<Result<WidgetView>> Handle(UnknownCategoryWidgetCommand request, CancellationToken ct)
    {
        Interlocked.Increment(ref Runs);
        return Task.FromResult(Result<WidgetView>.Ok(new WidgetView(Guid.NewGuid())));
    }
}

/// <summary>An unregulated write with a catalogued event name; it owns no transaction (written right after it succeeds).</summary>
public sealed record NamedWidgetCommand : IRequest<Result<WidgetView>>, ICentralAuditEventName
{
    public const string Name = "widget-catalog.widget.created";

    public string CentralAuditEventName => Name;

    public CentralAuditMetadata CentralAudit => new("MasterData", "Create", "Widget", "widget-catalog");

    public Guid? CentralAuditEntityId(object? response) => (response as Result<WidgetView>)?.Data?.WidgetId;
}

internal sealed class NamedWidgetHandler : IRequestHandler<NamedWidgetCommand, Result<WidgetView>>
{
    public Task<Result<WidgetView>> Handle(NamedWidgetCommand request, CancellationToken ct) =>
        Task.FromResult(Result<WidgetView>.Ok(new WidgetView(CreateWidgetCommand.CreatedId)));
}

/// <summary>
/// A MediatR-less host that keeps ONE request scope open, so a test can look at that scope's recorder after the runner
/// returned: an event left open on its stack would take the next enlistment.
/// </summary>
internal sealed class ScopedCoreHost : IDisposable
{
    private readonly ServiceProvider _provider;
    private readonly IServiceScope _scope;

    public ScopedCoreHost()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["CentralAudit:DispatcherEnabled"] = "false"
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(new TestScopeState { IsResolved = true });
        services.AddCentralAuditCore<TestScope>(configuration, "Diten.TestService");
        services.AddSingleton(Store);
        services.Replace(ServiceDescriptor.Scoped<ICentralAuditOutboxStore>(sp => sp.GetRequiredService<InMemoryOutboxStore>()));
        _provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        _scope = _provider.CreateScope();
        Runner = _scope.ServiceProvider.GetRequiredService<ICentralAuditCommandRunner>();
    }

    public ICentralAuditCommandRunner Runner { get; }

    public InMemoryOutboxStore Store { get; } = new();

    public async Task AssertNoEventLeftOpenAsync()
    {
        var before = Store.Rows.Count;
        var session = FakeSession.Start();
        await _scope.ServiceProvider.GetRequiredService<CentralAuditRecorder>().EnlistAsync(session.Handle, Guid.NewGuid());
        session.Commit();
        Assert.True(before == Store.Rows.Count, "an event was left open on the recorder's stack: a later enlistment wrote it");
    }

    public void Dispose()
    {
        _scope.Dispose();
        _provider.Dispose();
    }
}
