using System.Net;
using System.Security.Cryptography;
using System.Text;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Tests.Testing;
using Diten.AuthService.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 — the contract the eligibility reader is written against, pinned, and the reader measured on its own
/// (the production client from its production registration, a real <c>HttpClient</c>, the contract twin):
/// <list type="bullet">
/// <item>the file is <c>supplier.openapi.yaml</c> <b>1.4.0</b> (main, MOD-0140 DL-3), producer status <b>FROZEN</b>,
/// byte-identical (LF) to the version measured — a changed contract turns this red before any mapping test is trusted;</item>
/// <item>1.4.0 is additive: the eligibility surface the reader uses (path, SupplierEligibility, Error, the three error
/// responses) is canonically identical to the 1.3.0 the work pack measured;</item>
/// <item>the twin's bodies are the file's examples and they parse as the reader expects;</item>
/// <item>no address configured / no bearer to forward / nothing listening → Unavailable, never a call that "passes";</item>
/// <item>the administrator's bearer token never reaches a log line, even with the HTTP client's request logging at Trace.</item>
/// </list>
/// </summary>
public sealed class SupplierEligibilityContractTests
{
    // The LF sha256 of the frozen 1.4.0 contract on main (MOD-0140 DL-3, FROZEN 2026-11-23; measured 2026-12-02).
    // WP-0360-FU01-DL1 §0 measured 1.3.0 = 7204e6d4…bfd7035 (2026-11-13); 1.4.0 adds the relationship endpoints only.
    private const string FrozenContractSha256 = "ea9e470fab22d4735357c507ef9927bc0b0bdba09d1501c850c4c258375e0979";

    // The sha256 of EligibilitySurface(): the same value for 1.3.0 (cfd917df3) and 1.4.0 (main) — measured 2026-12-02.
    private const string EligibilitySurfaceSha256 = "073ef3316e0eaf2dfd5643e9841a4c10afc9502a1533d699f9cf99bf3371f82d";

    [Fact]
    public void The_contract_is_version_1_4_0_and_frozen()
    {
        Assert.Equal("1.4.0", SupplierEligibilityContract.Version);
        Assert.StartsWith("FROZEN", SupplierEligibilityContract.ProducerStatus, StringComparison.Ordinal);
        Assert.Equal("/api/suppliers/{supplierId}/eligibility", SupplierEligibilityContract.EligibilityRouteTemplate);
    }

    [Fact]
    public void The_eligibility_surface_is_unchanged_since_1_3_0()
    {
        var surface = SupplierEligibilityContract.EligibilitySurface();
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(surface))).ToLowerInvariant();

        Assert.True(EligibilitySurfaceSha256 == hash, $"the eligibility surface changed (sha256 {hash}):\n{surface}");
    }

    [Fact]
    public void The_contract_file_is_the_one_the_reader_was_written_against()
    {
        // Line endings normalised to LF (a Windows checkout may hold CRLF): the same measure the work pack states.
        var text = File.ReadAllText(SupplierEligibilityContract.FilePath).Replace("\r\n", "\n", StringComparison.Ordinal);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();

        Assert.Equal(FrozenContractSha256, hash);
    }

    [Fact]
    public void The_eligibility_operation_declares_exactly_the_answers_the_mapping_names()
    {
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["403"] = "LegalEntityLookupForbidden",
                ["404"] = "UnknownSupplierOrLegalEntity",
                ["503"] = "DependencyUnavailable"
            },
            SupplierEligibilityContract.DeclaredResponseReferences);

        Assert.Equal(
            new[] { "supplierId", "supplierMasterId", "relationshipExists", "status", "onboardingStatus", "purchasingEnabled", "eligibleForTransactions" },
            SupplierEligibilityContract.EligibilityRequiredMembers);
    }

    [Fact]
    public void The_files_examples_read_as_the_reader_expects()
    {
        // 200 example: a complete SupplierEligibility — canonical id, Blocked, not eligible.
        var facts = SupplierEligibilityClient.ReadEligibility(SupplierEligibilityContract.EligibilityExample().ToJsonString());
        Assert.NotNull(facts);
        Assert.Equal("SUP-2001", facts.SupplierId);
        Assert.Equal(Guid.Parse("0b6f3c2e-6d1a-4c8e-9a51-2f4e7d9b1a10"), facts.SupplierMasterId);
        Assert.True(facts.RelationshipExists);
        Assert.Equal(("Blocked", "Approved", true, false), (facts.Status, facts.OnboardingStatus, facts.PurchasingEnabled, facts.EligibleForTransactions));

        // Error examples: the code is error.code.
        Assert.Equal("UNKNOWN_SUPPLIER", SupplierEligibilityClient.ReadErrorCode(SupplierEligibilityContract.UnknownSupplier().ToJsonString()));
        Assert.Equal("UNKNOWN_LEGAL_ENTITY", SupplierEligibilityClient.ReadErrorCode(SupplierEligibilityContract.UnknownLegalEntity().ToJsonString()));
        Assert.Equal("LEGAL_ENTITY_LOOKUP_FORBIDDEN", SupplierEligibilityClient.ReadErrorCode(SupplierEligibilityContract.LegalEntityLookupForbidden().ToJsonString()));
        Assert.Equal("DEPENDENCY_UNAVAILABLE", SupplierEligibilityClient.ReadErrorCode(SupplierEligibilityContract.DependencyUnavailable().ToJsonString()));

        // MOD-0140's envelope (owner decision 2026-11-17 "zarf ↔ sözleşme"): a failed envelope's code is errors[0].
        Assert.Equal("UNKNOWN_SUPPLIER", SupplierEligibilityClient.ReadErrorCode("""{"data":null,"statusCode":404,"isSuccessful":false,"errors":["UNKNOWN_SUPPLIER"]}"""));
        Assert.Equal("UNKNOWN_SUPPLIER", SupplierEligibilityClient.ReadErrorCode("""{"data":null,"statusCode":404,"isSuccessful":false,"errors":[{"code":"UNKNOWN_SUPPLIER"}]}"""));
        // … and the envelope's data is the SupplierEligibility only when isSuccessful is true.
        var enveloped = new System.Text.Json.Nodes.JsonObject
        {
            ["data"] = SupplierEligibilityContract.EligibilityExample(),
            ["statusCode"] = 200,
            ["isSuccessful"] = true,
            ["errors"] = new System.Text.Json.Nodes.JsonArray()
        };
        Assert.Equal("SUP-2001", SupplierEligibilityClient.ReadEligibility(enveloped.ToJsonString())?.SupplierId);
        enveloped["isSuccessful"] = false;
        Assert.Null(SupplierEligibilityClient.ReadEligibility(enveloped.ToJsonString()));

        // Neither shape: no code is read from anywhere else.
        Assert.Null(SupplierEligibilityClient.ReadErrorCode("""{"errors":["UNKNOWN_SUPPLIER"]}"""));
        Assert.Null(SupplierEligibilityClient.ReadErrorCode("""{"isSuccessful":true,"errors":["UNKNOWN_SUPPLIER"]}"""));
        Assert.Null(SupplierEligibilityClient.ReadErrorCode("""{"isSuccessful":false,"errors":[]}"""));
        Assert.Null(SupplierEligibilityClient.ReadErrorCode("""{"code":"UNKNOWN_SUPPLIER"}"""));
        Assert.Null(SupplierEligibilityClient.ReadErrorCode("not json"));
    }

    [Fact]
    public async Task The_reader_reaches_the_twin_with_the_bearer_the_legal_entity_and_an_escaped_code()
    {
        await using var twin = ProcurementContractTwin.Start();
        var legalEntityId = Guid.NewGuid();
        const string code = "OLD 17 A&B?x=1#y"; // a space, an ampersand, a query and a fragment mark: all escaped
        twin.Eligible(code, "SUP-70000001");
        using var world = World(twin.BaseUrl, bearer: "administrator-token");

        var reading = await world.Client.GetAsync(legalEntityId, code, CancellationToken.None);

        Assert.Equal(SupplierEligibilityOutcome.Found, reading.Outcome);
        Assert.Equal("SUP-70000001", reading.Facts!.SupplierId);
        var request = Assert.Single(twin.Requests);
        Assert.Equal((code, "Bearer administrator-token", legalEntityId.ToString("D")), (request.SupplierCode, request.Authorization, request.LegalEntityId));
        Assert.False(string.IsNullOrWhiteSpace(request.CorrelationId));
    }

    [Fact]
    public async Task Without_a_configured_gateway_address_the_read_is_unavailable()
    {
        using var world = World(gatewayBaseUrl: null, bearer: "administrator-token");

        Assert.Equal(SupplierEligibilityOutcome.Unavailable, (await world.Client.GetAsync(Guid.NewGuid(), "SUP-70000002", CancellationToken.None)).Outcome);
    }

    [Fact]
    public async Task Without_a_bearer_to_forward_the_read_is_unavailable_and_no_call_is_made()
    {
        await using var twin = ProcurementContractTwin.Start();
        twin.Eligible("SUP-70000003", "SUP-70000003");
        using var world = World(twin.BaseUrl, bearer: null);

        Assert.Equal(SupplierEligibilityOutcome.Unavailable, (await world.Client.GetAsync(Guid.NewGuid(), "SUP-70000003", CancellationToken.None)).Outcome);
        Assert.Empty(twin.Requests);
    }

    [Fact]
    public async Task With_nothing_listening_the_read_is_unavailable()
    {
        // Loopback port 9: nothing listens (a refused connection).
        using var world = World("http://127.0.0.1:9", bearer: "administrator-token");

        Assert.Equal(SupplierEligibilityOutcome.Unavailable, (await world.Client.GetAsync(Guid.NewGuid(), "SUP-70000004", CancellationToken.None)).Outcome);
    }

    [Fact]
    public async Task The_callers_own_cancellation_passes_through()
    {
        await using var twin = ProcurementContractTwin.Start();
        twin.Answers("SLOW", ProcurementContractTwin.Ok(ProcurementContractTwin.EligibleBody("SUP-70000005", null)) with { Delay = TimeSpan.FromSeconds(5) });
        using var world = World(twin.BaseUrl, bearer: "administrator-token");
        using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => world.Client.GetAsync(Guid.NewGuid(), "SLOW", cancel.Token));
    }

    [Fact]
    public async Task The_bearer_token_never_reaches_a_log_line_even_at_trace()
    {
        await using var twin = ProcurementContractTwin.Start();
        const string secret = "s3cr3t-administrator-bearer-0360";
        twin.Eligible("SUP-70000006", "SUP-70000006");
        twin.Answers("DOWN", new ProcurementContractTwin.Answer(StatusCodes.Status500InternalServerError, null));
        using var world = World(twin.BaseUrl, bearer: secret, traceLogs: true);

        await world.Client.GetAsync(Guid.NewGuid(), "SUP-70000006", CancellationToken.None);
        await world.Client.GetAsync(Guid.NewGuid(), "DOWN", CancellationToken.None);
        await world.Client.GetAsync(Guid.NewGuid(), "UNKNOWN-TO-THE-TWIN", CancellationToken.None);

        // The HTTP client's request logging ran (so the absence below is a measurement, not silence) …
        Assert.Contains(world.Logs.Entries, entry => entry.Category.StartsWith("System.Net.Http.HttpClient", StringComparison.Ordinal));
        Assert.Contains(world.Logs.Entries, entry => entry.Message.Contains("Authorization", StringComparison.OrdinalIgnoreCase));
        // … and no line of any logger carries the token.
        Assert.DoesNotContain(world.Logs.Entries, entry => entry.Message.Contains(secret, StringComparison.Ordinal));
        // The token did travel: the twin received it.
        Assert.All(twin.Requests, request => Assert.Equal("Bearer " + secret, request.Authorization));
    }

    // The production registration (SupplierEligibilityClient.Register), a request context that carries the bearer.
    private static ClientWorld World(string? gatewayBaseUrl, string? bearer, bool traceLogs = false)
    {
        var settings = new Dictionary<string, string?> { ["SupplierEligibility:TimeoutSeconds"] = "2" };
        if (gatewayBaseUrl is not null) settings["SupplierEligibility:GatewayBaseUrl"] = gatewayBaseUrl;
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();

        var logs = new TraceCapturingLoggerProvider();
        var services = new ServiceCollection();
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddProvider(logs);
            builder.SetMinimumLevel(traceLogs ? LogLevel.Trace : LogLevel.Information);
        });

        var context = new DefaultHttpContext();
        if (bearer is not null) context.Request.Headers.Authorization = "Bearer " + bearer;
        services.AddSingleton<IHttpContextAccessor>(new HttpContextAccessor { HttpContext = context });

        SupplierEligibilityClient.Register(services, configuration);
        var provider = services.BuildServiceProvider();
        return new ClientWorld(provider, provider.GetRequiredService<ISupplierEligibilityClient>(), logs);
    }

    private sealed record ClientWorld(ServiceProvider Provider, ISupplierEligibilityClient Client, TraceCapturingLoggerProvider Logs) : IDisposable
    {
        public void Dispose() => Provider.Dispose();
    }

    /// <summary>Captures every level (the shared CapturingLoggerProvider starts at Information; headers are logged at Trace).</summary>
    private sealed class TraceCapturingLoggerProvider : ILoggerProvider
    {
        private readonly System.Collections.Concurrent.ConcurrentQueue<(LogLevel Level, string Category, string Message)> _entries = new();

        public IReadOnlyList<(LogLevel Level, string Category, string Message)> Entries => _entries.ToArray();

        public ILogger CreateLogger(string categoryName) => new Sink(this, categoryName);

        public void Dispose()
        {
        }

        private sealed class Sink(TraceCapturingLoggerProvider owner, string category) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
                owner._entries.Enqueue((logLevel, category, formatter(state, exception) + (exception is null ? string.Empty : " " + exception)));
        }
    }
}
