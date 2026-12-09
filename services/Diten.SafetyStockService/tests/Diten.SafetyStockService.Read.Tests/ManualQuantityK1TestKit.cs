using Diten.SafetyStockService.Application;
using Diten.SafetyStockService.Application.Features.ManualQuantities;
using Diten.SafetyStockService.Application.Features.ManualQuantities.Commands;
using Diten.SafetyStockService.Domain;
using Diten.SafetyStockService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>A hand-set clock (r7, F-7): S-13 day boundaries are measured at fixed instants, independent of the real date.</summary>
public sealed class ManualClock(DateTimeOffset now) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = now;
    public override DateTimeOffset GetUtcNow() => Now;
}

/// <summary>
/// MOD-0191 DL-2 test kit: one policy series per call (fresh tenant and company unless given), driven only through the
/// production stores — r1 create / submit / approve, the policy mutation store and the DL-2 activation.
/// </summary>
internal sealed class K1Series
{
    public static readonly ActorSeriesScope All = new(new HashSet<SeriesKey>(), true);

    private K1Series(SafetyStockMongoContext context, ManualQuantityMongoStore store, ManualClock clock,
        Guid tenant, Guid company, Guid sku, Guid warehouse, Guid author, Guid reviewer, PolicyMutationReceipt policy)
    {
        Context = context;
        Store = store;
        Clock = clock;
        Tenant = tenant;
        Company = company;
        Sku = sku;
        Warehouse = warehouse;
        Author = author;
        Reviewer = reviewer;
        Policy = policy;
    }

    public SafetyStockMongoContext Context { get; }
    public ManualQuantityMongoStore Store { get; }
    public ManualClock Clock { get; }
    public Guid Tenant { get; }
    public Guid Company { get; }
    public Guid Sku { get; }
    public Guid Warehouse { get; }
    public Guid Author { get; }
    public Guid Reviewer { get; }
    public PolicyMutationReceipt Policy { get; private set; }

    public static async Task<K1Series> StartAsync(SafetyStockMongoContext context, ManualClock clock,
        IPolicyAuditAppender? audit = null, Guid? tenant = null, Guid? company = null, Guid? sku = null,
        Guid? warehouse = null)
    {
        var store = new ManualQuantityMongoStore(context, audit ?? new PolicyAuditAppender(context), clock);
        var (t, c, s, w) = (tenant ?? Guid.NewGuid(), company ?? Guid.NewGuid(), sku ?? Guid.NewGuid(),
            warehouse ?? Guid.NewGuid());
        var author = Guid.NewGuid();
        var reviewer = Guid.NewGuid();
        var policies = new MongoPolicyMutationStore(context, new PolicyAuditAppender(context));
        var created = Ok((await policies.ExecuteAsync(new(PolicyOperation.Create, t, c, author, Guid.Empty, Guid.Empty,
            s, w, 5, null, null, Key()), All, default)).Receipt);
        var submitted = Ok((await policies.ExecuteAsync(new(PolicyOperation.Submit, t, c, author, created.PolicyId,
            created.RevisionId, s, w, null, created.Version, null, Key()), All, default)).Receipt);
        var approved = Ok((await policies.ExecuteAsync(new(PolicyOperation.Approve, t, c, reviewer,
            submitted.PolicyId, submitted.RevisionId, s, w, null, submitted.Version, null, Key()), All, default)).Receipt);
        return new K1Series(context, store, clock, t, c, s, w, author, reviewer, approved);
    }

    public K1Series WithStore(IPolicyAuditAppender audit) =>
        new(Context, new ManualQuantityMongoStore(Context, audit, Clock), Clock, Tenant, Company, Sku, Warehouse,
            Author, Reviewer, Policy);

    public static string Key() => Guid.NewGuid().ToString("N");

    /// <summary>Policy revision step on the production policy store (revise by the author, decide by the reviewer).</summary>
    public async Task<PolicyMutationReceipt> PolicyAsync(PolicyOperation operation, int coverageDays = 0)
    {
        var actor = operation is PolicyOperation.Approve or PolicyOperation.Reject ? Reviewer : Author;
        var result = await new MongoPolicyMutationStore(Context, new PolicyAuditAppender(Context)).ExecuteAsync(
            new(operation, Tenant, Company, actor, Policy.PolicyId, Policy.RevisionId, Sku, Warehouse,
                operation == PolicyOperation.Revise ? coverageDays : null, Policy.Version,
                operation is PolicyOperation.Revise or PolicyOperation.Reject ? "Coverage review" : null, Key()),
            All, default);
        Policy = Ok(result.Receipt);
        return Policy;
    }

    public Task<ManualQuantityResult> CreateAsync(DateOnly from, DateOnly until, decimal quantity = 12m,
        Guid? revision = null) =>
        Store.ExecuteAsync(new ManualQuantityCommand(ManualQuantityOperation.Create, Tenant, Company, Author,
            Policy.PolicyId, revision ?? Policy.RevisionId, Guid.Empty, Sku, Warehouse, quantity, from, until,
            "Manual safety buffer", null, Key()), All, "EA", default);

    public Task<ManualQuantityResult> SubmitAsync(ManualQuantityReceipt record, Guid? revision = null) =>
        Store.ExecuteAsync(Transition(ManualQuantityOperation.Submit, Author, record, revision), All, "EA", default);

    public Task<ManualQuantityResult> ApproveAsync(ManualQuantityReceipt record, Guid? revision = null) =>
        Store.ExecuteAsync(Transition(ManualQuantityOperation.Approve, Reviewer, record, revision), All, "EA", default);

    /// <summary>Create → submit (author) → approve (reviewer): an r1 Approved record, Version 3, three trail rows.</summary>
    public async Task<ManualQuantityReceipt> ApprovedAsync(DateOnly from, DateOnly until, decimal quantity = 12m)
    {
        var created = Ok((await CreateAsync(from, until, quantity)).Value);
        var submitted = Ok((await SubmitAsync(created)).Value);
        var approved = Ok((await ApproveAsync(submitted)).Value);
        Assert.Equal(ManualQuantityStates.Approved, approved.State);
        return approved;
    }

    public ActivateManualQuantityCommand Activation(ManualQuantityReceipt record, Guid? actor = null,
        Guid? revision = null, long? version = null, string? key = null, Guid? tenant = null, Guid? company = null) =>
        new(tenant ?? Tenant, company ?? Company, actor ?? Author, record.PolicyId, record.Id,
            revision ?? record.PolicyRevisionId, Sku, Warehouse, version ?? record.Version, key ?? Key());

    public Task<ManualQuantityResult> ActivateAsync(ManualQuantityReceipt record, Guid? actor = null,
        Guid? revision = null, string baseUom = "EA") =>
        Store.ExecuteAsync(Activation(record, actor, revision), All, baseUom, default);

    public Task<ManualQuantityResult> ReadAsync(DateOnly asOf, ManualQuantityMongoStore? store = null) =>
        (store ?? Store).ReadEffectiveAsync(new(Tenant, Company, Reviewer, Sku, Warehouse, asOf), All, "EA", default);

    public Task<ManualQuantityDocument> DocumentAsync(Guid id) =>
        Context.ManualQuantities.Find(q => q.Id == id.ToString("D") && q.TenantId == Tenant.ToString("D")).FirstAsync();

    public Task<long> TrailCountAsync(Guid id) =>
        Context.Audit.CountDocumentsAsync(a => a.TenantId == Tenant.ToString("D") && a.RevisionId == id.ToString("D"));

    public Task<long> ReceiptCountAsync() =>
        Context.ManualQuantityReceipts.CountDocumentsAsync(r => r.TenantId == Tenant.ToString("D"));

    public async Task<long> PolicyVersionAsync() =>
        (await Context.Policies.Find(p => p.Id == Policy.PolicyId.ToString("D")).FirstAsync()).Version;

    private ManualQuantityCommand Transition(ManualQuantityOperation operation, Guid actor,
        ManualQuantityReceipt record, Guid? revision) =>
        new(operation, Tenant, Company, actor, record.PolicyId, revision ?? record.PolicyRevisionId, record.Id, Sku,
            Warehouse, null, null, null, null, record.Version, Key());

    public static T Ok<T>(T? value) where T : class
    {
        Assert.NotNull(value);
        return value!;
    }
}

internal sealed class ThrowingAuditAppender(Func<PolicyAuditDocument, bool>? when = null) : IPolicyAuditAppender
{
    private readonly PolicyAuditAppender? _inner;

    public ThrowingAuditAppender(SafetyStockMongoContext context, Func<PolicyAuditDocument, bool> when) : this(when)
        => _inner = new PolicyAuditAppender(context);

    public Task AppendAsync(IClientSessionHandle session, PolicyAuditDocument record, CancellationToken ct)
    {
        if (when is null || when(record))
            throw new InvalidOperationException("Intentional audit failure");
        return _inner!.AppendAsync(session, record, ct);
    }
}
