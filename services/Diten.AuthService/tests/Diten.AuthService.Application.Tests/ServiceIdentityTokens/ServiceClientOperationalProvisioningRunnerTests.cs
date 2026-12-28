using System.IO.Pipes;
using System.Text.Json;
using Diten.AuthService.Api.Services.ServiceIdentityTokens;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Operational;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Repositories;
using Diten.AuthService.Infrastructure.Services;
using Microsoft.Extensions.Options;
using Xunit;

namespace Diten.AuthService.Application.Tests.ServiceIdentityTokens;

public sealed class ServiceClientOperationalProvisioningRunnerTests
{
    [Theory]
    [InlineData("--SERVICE-CLIENT-OPERATIONAL-RUN")]
    [InlineData("--service-client-operational-run=true")]
    [InlineData("--service-client-unknown")]
    public async Task Malformed_command_family_never_falls_through_or_calls_service(string command)
    {
        Assert.True(ServiceClientOperationalProvisioningRunner.IsProcessInvocationRequested([command]));
        var harness = new RunnerHarness();
        Assert.Equal(2, await harness.Run(arguments: [command]));
        Assert.Equal(0, harness.Calls);
    }

    [Fact]
    public async Task Duplicate_conflicting_or_extra_arguments_are_rejected_before_input()
    {
        foreach (var arguments in new[] { new[] { ServiceClientOperationalProvisioningRunner.Mode, ServiceClientOperationalProvisioningRunner.Mode },
                     new[] { ServiceClientOperationalProvisioningRunner.Mode, "--other" }, Array.Empty<string>() })
        {
            var harness = new RunnerHarness();
            Assert.Equal(2, await harness.Run(arguments: arguments));
            Assert.Equal(0, harness.Calls);
        }
        Assert.False(ServiceClientOperationalProvisioningRunner.IsProcessInvocationRequested([]));
    }

    [Theory]
    [InlineData("duplicate-root")]
    [InlineData("unknown-root")]
    [InlineData("case-root")]
    [InlineData("duplicate-command")]
    [InlineData("missing-null")]
    [InlineData("negative-version")]
    [InlineData("fraction-version")]
    [InlineData("noncanonical-guid")]
    [InlineData("trailing")]
    [InlineData("oversize")]
    public async Task Strict_json_rejects_ambiguous_input_without_echoing_credentials(string fault)
    {
        var harness = new RunnerHarness();
        var input = Envelope(harness.Request);
        input = fault switch
        {
            "duplicate-root" => input.Insert(1, "\"accessToken\":\"test-token\","),
            "unknown-root" => input.Insert(1, "\"unknown\":true,"),
            "case-root" => input.Replace("\"accessToken\"", "\"AccessToken\""),
            "duplicate-command" => input.Replace("\"commandId\":", "\"commandId\":\"" + Guid.NewGuid() + "\",\"commandId\":"),
            "missing-null" => input.Replace("\"tenantId\":null,", ""),
            "negative-version" => input.Replace("\"expectedOperationalVersion\":0", "\"expectedOperationalVersion\":-1"),
            "fraction-version" => input.Replace("\"expectedOperationalVersion\":0", "\"expectedOperationalVersion\":0.5"),
            "noncanonical-guid" => input.Replace(harness.Request.CommandId.ToString(), harness.Request.CommandId.ToString("N")),
            "trailing" => input + "{}",
            _ => input + new string(' ', 65536)
        };
        Assert.Equal(2, await harness.Run(input));
        Assert.Equal(0, harness.Calls);
        Assert.DoesNotContain("test-token", harness.Output.ToString());
        Assert.DoesNotContain(OperationalTestData.Marker, harness.Output.ToString());
    }

    [Fact]
    public async Task Valid_read_is_sanitized_one_shot_and_options_immutable()
    {
        var harness = new RunnerHarness();
        harness.Options.MaximumInputBytes = 1;
        harness.Options.OperationTimeoutSeconds = 0;
        Assert.Equal(0, await harness.Run());
        Assert.Equal(1, harness.Calls);
        Assert.Equal(0, harness.PipePreflights);
        Assert.Equal(2, await harness.Run());
        Assert.Equal(1, harness.Calls);
        Assert.DoesNotContain("test-token", harness.Output.ToString());
        Assert.DoesNotContain(OperationalTestData.Marker, harness.Output.ToString());
    }

    [Theory]
    [InlineData("authorization", 3)]
    [InlineData("conflict", 4)]
    [InlineData("not-found", 4)]
    [InlineData("manual", 6)]
    [InlineData("pipe", 6)]
    [InlineData("unavailable", 5)]
    public async Task Failures_map_to_sanitized_nonzero_outcomes(string fault, int expected)
    {
        var harness = new RunnerHarness { Failure = fault };
        Assert.Equal(expected, await harness.Run());
        Assert.DoesNotContain("SENSITIVE-MESSAGE", harness.Output.ToString());
    }

    [Fact]
    public async Task Actual_anonymous_pipe_receives_one_secret_only_and_rejects_second_delivery()
    {
        using var pipe = new AnonymousPipeServerStream(PipeDirection.In, HandleInheritability.Inheritable);
        await using var sink = new ServiceClientSecretOutputSink();
        var handle = PipeHandles.ForSink(pipe);
        await sink.PreflightAsync(handle, CancellationToken.None);
        var secret = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        await sink.DeliverOnceAsync(Guid.NewGuid(), "fixture-client", secret, CancellationToken.None);
        using var reader = new StreamReader(pipe);
        var line = await reader.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(5));
        using var payload = JsonDocument.Parse(line!);
        Assert.True(payload.RootElement.GetProperty("Secret").GetString() == secret, "The OS pipe must contain the generated secret.");
        await Assert.ThrowsAnyAsync<Exception>(() => sink.DeliverOnceAsync(Guid.NewGuid(), "fixture-client", secret, CancellationToken.None));
        await Assert.ThrowsAnyAsync<Exception>(() => sink.PreflightAsync(handle, CancellationToken.None));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("1")]
    [InlineData("2")]
    [InlineData("01")]
    [InlineData("C:\\output.txt")]
    [InlineData("-1")]
    [InlineData("not-a-handle")]
    public async Task Non_pipe_output_is_rejected(string handle)
    {
        await using var sink = new ServiceClientSecretOutputSink();
        await Assert.ThrowsAnyAsync<Exception>(() => sink.PreflightAsync(handle, CancellationToken.None));
    }

    [Fact]
    public async Task Closed_pipe_handle_is_rejected_without_opening_a_file()
    {
        // BL570 FIX2: on Unix a just-closed fd NUMBER can be reused at once by a parallel test, so the closed handle is one
        // no process can have open (far above any descriptor limit). Windows keeps its closed pipe handle.
        string handle;
        if (OperatingSystem.IsWindows())
            using (var pipe = new AnonymousPipeServerStream(PipeDirection.In, HandleInheritability.Inheritable)) handle = pipe.GetClientHandleAsString();
        else handle = (int.MaxValue - 7).ToString(System.Globalization.CultureInfo.InvariantCulture);
        await using var sink = new ServiceClientSecretOutputSink();
        // FIX3: exactly the generic "invalid or unavailable" refusal (not a named channel rejection, not any exception).
        var refused = await Assert.ThrowsAsync<InvalidOperationException>(() => sink.PreflightAsync(handle, CancellationToken.None));
        Assert.Equal("The inherited one-shot secret pipe is invalid or unavailable.", refused.Message);
    }

    [Fact]
    public async Task Already_broken_pipe_peer_is_rejected_before_operation_can_mutate()
    {
        using var pipe = new AnonymousPipeServerStream(PipeDirection.In, HandleInheritability.Inheritable);
        var handle = PipeHandles.ForSink(pipe);
        // Close only the reader endpoint: the inherited writer handle remains valid and pipe-typed.
        pipe.SafePipeHandle.Dispose();
        AssertStillAnOpenPipe(handle);
        await using var sink = new ServiceClientSecretOutputSink();
        await Assert.ThrowsAnyAsync<Exception>(() => sink.PreflightAsync(handle, CancellationToken.None));
    }

    // WP-AUTH-BL570-01: the same precondition on both platforms — the writer is still open and pipe-typed.
    private static void AssertStillAnOpenPipe(string handle)
    {
        var number = long.Parse(handle, System.Globalization.CultureInfo.InvariantCulture);
        if (OperatingSystem.IsWindows()) Assert.Equal(3u, GetFileType(new IntPtr(number)));
        else Assert.Equal(UnixPipeHandleInspector.TypeFifo, UnixPipeHandleInspector.Stat((int)number)?.Type);
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    private static extern uint GetFileType(IntPtr handle);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int standardHandle);

    [Fact]
    public async Task Actual_file_and_standard_stream_handles_are_not_secret_channels()
    {
        var path = Path.Combine(Path.GetTempPath(), "diten-pipe-negative-" + Guid.NewGuid().ToString("N"));
        using var file = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, 4096, FileOptions.DeleteOnClose);
        await using var fileSink = new ServiceClientSecretOutputSink();
        await Assert.ThrowsAnyAsync<Exception>(() => fileSink.PreflightAsync(file.SafeFileHandle.DangerousGetHandle().ToInt64().ToString(), CancellationToken.None));
        // Windows: the standard handles by value. Unix: fd 0–2 by number (the duplicates, by identity, are
        // ServiceClientSecretOutputSinkUnixTests).
        foreach (var standard in OperatingSystem.IsWindows()
                     ? new[] { -10, -11, -12 }.Select(stream => GetStdHandle(stream).ToInt64().ToString())
                     : ["0", "1", "2"])
        {
            await using var standardSink = new ServiceClientSecretOutputSink();
            await Assert.ThrowsAnyAsync<Exception>(() => standardSink.PreflightAsync(standard, CancellationToken.None));
        }
    }

    [Fact]
    public async Task Broken_peer_runner_has_zero_service_calls()
    {
        using var pipe = new AnonymousPipeServerStream(PipeDirection.In, HandleInheritability.Inheritable);
        var handle = PipeHandles.ForSink(pipe);
        pipe.SafePipeHandle.Dispose();
        AssertStillAnOpenPipe(handle);
        await using var sink = new ServiceClientSecretOutputSink();
        var harness = new RunnerHarness("rotate-credential", sink, handle);
        Assert.Equal(5, await harness.Run());
        Assert.Equal(0, harness.Calls);
    }

    // WP-AUTH-BL570-01 FIX1 R2(a): the whole fail-closed promise — when this OS cannot verify the pipe, the command
    // answers by name, exit 5, BEFORE the service runs: no credential is created or rotated.
    [Fact]
    public async Task An_unverifiable_secret_channel_platform_is_refused_by_name_before_any_credential_exists()
    {
        var harness = new RunnerHarness("rotate-credential", new UnsupportedPlatformSink(), "7");

        Assert.Equal(5, await harness.Run());
        Assert.Equal(0, harness.Calls);
        Assert.Contains("\"secret-output-unsupported-platform\"", harness.Output.ToString());
    }

    // BL570 FIX2 item 2: a refused secret channel reaches the operator by its fixed reason — exit code unchanged (5).
    [Fact]
    public async Task A_refused_secret_channel_names_its_reason_for_the_operator()
    {
        var harness = new RunnerHarness("rotate-credential", new RejectingSink(ServiceClientSecretOutputSink.Reasons.NotWriteOnly), "7");

        Assert.Equal(5, await harness.Run());
        Assert.Equal(0, harness.Calls);
        Assert.Contains("\"reason\":\"NOT_WRITE_ONLY\"", harness.Output.ToString());
        Assert.Contains("\"configuration-or-storage-unavailable\"", harness.Output.ToString());
    }

    private sealed class RejectingSink(string reason) : IServiceClientSecretOutputSink
    {
        public Task PreflightAsync(string handle, CancellationToken ct) => throw new SecretChannelRejectedException(reason);
        public Task DeliverOnceAsync(Guid id, string code, string secret, CancellationToken ct) =>
            throw new InvalidOperationException("must never be reached");
    }

    private sealed class UnsupportedPlatformSink : IServiceClientSecretOutputSink
    {
        public Task PreflightAsync(string handle, CancellationToken ct) =>
            throw new PlatformNotSupportedException(ServiceClientSecretOutputSink.UnsupportedPlatform);
        public Task DeliverOnceAsync(Guid id, string code, string secret, CancellationToken ct) =>
            throw new InvalidOperationException("must never be reached");
    }

    // ── MOD-0033-FU03 DL-1 AC-9: the REAL operational service (not RunnerHarness) on in-memory repositories ─────────

    private const string MdmReference = "TRUSTED_MDM_REFERENCE_CONSUMER";

    [Theory]
    [InlineData("read-identity", "svc-manufacturing", "Diten.Manufacturing")]
    [InlineData("read-grant", "svc-supplychain", "Diten.SupplyChain")]
    [InlineData("rotate-credential", "svc-goal", "Diten.GOAL")]
    public async Task Operational_service_accepts_a_new_reference_pair(string operation, string clientCode, string serviceName)
    {
        var world = new OperationalWorld(clientCode, serviceName, MdmReference);
        var request = world.Request(operation);

        var result = await world.Service.ExecuteAsync(request, OperationalTestData.Actor, CancellationToken.None);

        Assert.Equal(operation, result.Operation);
        Assert.Equal(world.Identity.Id, result.ServiceClientIdentityId);
        Assert.Equal((clientCode, serviceName, MdmReference), (result.ClientCode, result.ServiceName, result.Audience));
        Assert.Equal(1, world.Operations.StorageChecks);
        if (operation == "read-grant") Assert.True(result.GrantEnabled);
        if (operation == "rotate-credential")
        {
            Assert.Equal(1, world.Identity.OperationalVersion);
            Assert.Equal(1, world.Sink.Deliveries);
            Assert.Equal("sink-written-once", result.SecretDisposition);
        }
        else Assert.Equal(0, world.Sink.Deliveries);
    }

    [Theory]
    [InlineData("read-identity", "Diten.MDM", MdmReference)]
    [InlineData("read-grant", "Diten.MDM", MdmReference)]
    [InlineData("rotate-credential", "Diten.MDM", MdmReference)]
    [InlineData("read-identity", "Diten.Manufacturing", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("read-grant", "Diten.SupplyChain", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("rotate-credential", "Diten.GOAL", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("read-identity", "Diten.Procurement", MdmReference)]
    public async Task Operational_service_refuses_a_pair_outside_the_table_with_the_contract_error(
        string operation, string serviceName, string audience)
    {
        // The persisted identity matches the request exactly, so only the pair check stands between it and success.
        var world = new OperationalWorld("fu03-operational-client", serviceName, audience);
        var request = world.Request(operation);

        var refused = await Assert.ThrowsAsync<ServiceClientOperationalContractException>(
            () => world.Service.ExecuteAsync(request, OperationalTestData.Actor, CancellationToken.None));

        Assert.Equal("Service client purpose is not supported.", refused.Message);
        Assert.Equal(0, world.Operations.StorageChecks);
        Assert.Equal(0, world.Identities.Lookups);
        Assert.Equal(0, world.Sink.Deliveries);
        Assert.Equal(0, world.Identity.OperationalVersion);
    }

    // ── MOD-0033-FU04 DL-1 AC-8: the REAL operational service (not RunnerHarness) and the supplier eligibility pair ──

    private const string SupplierEligibility = "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER";

    [Theory]
    [InlineData("read-identity")]
    [InlineData("read-grant")]
    [InlineData("rotate-credential")]
    public async Task Operational_service_accepts_the_supplier_eligibility_pair(string operation)
    {
        var world = new OperationalWorld("svc-supplychain-supplier-eligibility", "Diten.SupplyChain", SupplierEligibility);
        var request = world.Request(operation);

        var result = await world.Service.ExecuteAsync(request, OperationalTestData.Actor, CancellationToken.None);

        Assert.Equal(operation, result.Operation);
        Assert.Equal(ServiceClientIdentityIds.FromClientCode("svc-supplychain-supplier-eligibility"), result.ServiceClientIdentityId);
        Assert.Equal(("svc-supplychain-supplier-eligibility", "Diten.SupplyChain", SupplierEligibility),
            (result.ClientCode, result.ServiceName, result.Audience));
        Assert.Equal(1, world.Operations.StorageChecks);
        if (operation == "read-grant") Assert.True(result.GrantEnabled);
        if (operation == "rotate-credential")
        {
            Assert.Equal(1, world.Identity.OperationalVersion);
            Assert.Equal(1, world.Sink.Deliveries);
            Assert.Equal("sink-written-once", result.SecretDisposition);
        }
        else Assert.Equal(0, world.Sink.Deliveries);
    }

    [Theory]
    [InlineData("read-identity", "Diten.Procurement", SupplierEligibility)]
    [InlineData("read-grant", "Diten.MDM", SupplierEligibility)]
    [InlineData("rotate-credential", "Diten.Manufacturing", SupplierEligibility)]
    [InlineData("read-identity", "Diten.GOAL", SupplierEligibility)]
    [InlineData("read-grant", "Diten.SupplyChainService", SupplierEligibility)]
    [InlineData("rotate-credential", "Diten.SupplyChain", "TRUSTED_WORKFLOW_CONSUMER")]
    public async Task Operational_service_refuses_a_supplier_eligibility_pair_outside_the_table(
        string operation, string serviceName, string audience)
    {
        // The persisted identity matches the request exactly, so only the pair check stands between it and success.
        var world = new OperationalWorld("fu04-operational-client", serviceName, audience);
        var request = world.Request(operation);

        var refused = await Assert.ThrowsAsync<ServiceClientOperationalContractException>(
            () => world.Service.ExecuteAsync(request, OperationalTestData.Actor, CancellationToken.None));

        Assert.Equal("Service client purpose is not supported.", refused.Message);
        Assert.Equal(0, world.Operations.StorageChecks);
        Assert.Equal(0, world.Identities.Lookups);
        Assert.Equal(0, world.Sink.Deliveries);
        Assert.Equal(0, world.Identity.OperationalVersion);
    }

    // ── MOD-0033-FU05 DL-1 AC-7: the REAL operational service and the Platform pair ─────────────────────────────────

    [Theory]
    [InlineData("read-identity")]
    [InlineData("read-grant")]
    public async Task Operational_service_accepts_the_platform_mdm_reference_pair(string operation)
    {
        var world = new OperationalWorld("svc-platform", "Diten.Platform", "TRUSTED_MDM_REFERENCE_CONSUMER");

        var result = await world.Service.ExecuteAsync(world.Request(operation), OperationalTestData.Actor, CancellationToken.None);

        Assert.Equal(operation, result.Operation);
        Assert.Equal(ServiceClientIdentityIds.FromClientCode("svc-platform"), result.ServiceClientIdentityId);
        Assert.Equal(("svc-platform", "Diten.Platform", "TRUSTED_MDM_REFERENCE_CONSUMER"),
            (result.ClientCode, result.ServiceName, result.Audience));
        if (operation == "read-grant") Assert.True(result.GrantEnabled);
        Assert.Equal(0, world.Sink.Deliveries);
        Assert.Equal(0, world.Identity.OperationalVersion);
    }

    [Theory]
    [InlineData("read-identity", "Diten.Platform", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("read-grant", "Diten.Platform", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("read-identity", "diten.platform", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    public async Task Operational_service_refuses_a_platform_pair_outside_the_table(string operation, string serviceName, string audience)
    {
        // The persisted identity matches the request exactly, so only the pair check stands between it and success.
        var world = new OperationalWorld("svc-platform", serviceName, audience);

        var refused = await Assert.ThrowsAsync<ServiceClientOperationalContractException>(
            () => world.Service.ExecuteAsync(world.Request(operation), OperationalTestData.Actor, CancellationToken.None));

        Assert.Equal("Service client purpose is not supported.", refused.Message);
        Assert.Equal(0, world.Identities.Lookups);
    }

    private sealed class OperationalWorld
    {
        public OperationalWorld(string clientCode, string serviceName, string audience)
        {
            var verifier = new ServiceClientCredentialVerifier();
            Identities = new OperationalIdentities(new ServiceClientIdentity
            {
                Id = ServiceClientIdentityIds.FromClientCode(clientCode),
                ClientCode = clientCode, ServiceName = serviceName, AllowedAudience = audience,
                ActiveCredentialHash = verifier.Hash("operational-active"), ActiveCredentialVersion = "v1"
            });
            Service = new ServiceClientOperationalProvisioningService(Identities, new AlwaysGranted(), Operations, verifier, Sink,
                new FrozenTimeProvider(new DateTimeOffset(2026, 12, 4, 9, 0, 0, TimeSpan.Zero)));
        }

        /// <summary>The stored document; the service only ever receives copies of it, as from a real store.</summary>
        public ServiceClientIdentity Identity => Identities.Stored;
        public OperationalIdentities Identities { get; }
        public InMemoryOperations Operations { get; } = new();
        public CountingSink Sink { get; } = new();
        public ServiceClientOperationalProvisioningService Service { get; }

        public ServiceClientOperationalProvisioningRequest Request(string operation) => new(
            operation, Guid.NewGuid(), 0, Identity.Id, operation == "read-grant" ? Guid.NewGuid() : null,
            Identity.ClientCode, Identity.ServiceName, Identity.AllowedAudience,
            operation == "rotate-credential" ? "7" : null, operation == "rotate-credential" ? "v1" : null);
    }

    private sealed class OperationalIdentities(ServiceClientIdentity stored) : IServiceClientIdentityRepository
    {
        public ServiceClientIdentity Stored { get; } = stored;
        public int Lookups { get; private set; }
        public Task<ServiceClientIdentity?> GetByClientCodeAsync(string clientCode, CancellationToken ct) => throw new NotSupportedException();
        public Task<ServiceClientIdentity?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            Lookups++;
            return Task.FromResult(id == Stored.Id ? Copy(Stored) : null);
        }

        public Task<OperationalMutationResult<ServiceClientIdentity>> RotateCredentialOperationalAsync(
            ServiceClientCredentialRotation mutation, CancellationToken ct)
        {
            if (mutation.Id != Stored.Id || mutation.ExpectedOperationalVersion != Stored.OperationalVersion
                || mutation.ExpectedActiveCredentialHash != Stored.ActiveCredentialHash
                || mutation.ExpectedActiveCredentialVersion != Stored.ActiveCredentialVersion)
                return Task.FromResult(new OperationalMutationResult<ServiceClientIdentity>(OperationalMutationStatus.Conflict, null));
            Stored.PreviousCredentialHash = Stored.ActiveCredentialHash;
            Stored.PreviousCredentialVersion = Stored.ActiveCredentialVersion;
            Stored.PreviousValidUntilUtc = mutation.PreviousValidUntilUtc;
            Stored.ActiveCredentialHash = mutation.CredentialHash;
            Stored.ActiveCredentialVersion = mutation.CredentialVersion;
            Stored.OperationalVersion++;
            Stored.LastOperationalCommandId = mutation.CommandId;
            Stored.LastOperationalCommandFingerprint = mutation.CommandFingerprint;
            return Task.FromResult(new OperationalMutationResult<ServiceClientIdentity>(OperationalMutationStatus.Applied, Copy(Stored)));
        }

        private static ServiceClientIdentity Copy(ServiceClientIdentity source) => new()
        {
            Id = source.Id, ClientCode = source.ClientCode, ServiceName = source.ServiceName,
            AllowedAudience = source.AllowedAudience, ActiveCredentialHash = source.ActiveCredentialHash,
            ActiveCredentialVersion = source.ActiveCredentialVersion, PreviousCredentialHash = source.PreviousCredentialHash,
            PreviousCredentialVersion = source.PreviousCredentialVersion, PreviousValidUntilUtc = source.PreviousValidUntilUtc,
            IsRevoked = source.IsRevoked, OperationalVersion = source.OperationalVersion,
            LastOperationalCommandId = source.LastOperationalCommandId,
            LastOperationalCommandFingerprint = source.LastOperationalCommandFingerprint
        };
    }

    private sealed class AlwaysGranted : IServiceClientTenantGrantRepository
    {
        public Task<bool> HasEnabledGrantAsync(Guid tenantId, Guid serviceClientIdentityId, string audience, CancellationToken ct) =>
            Task.FromResult(true);
    }

    private sealed class InMemoryOperations : IServiceClientOperationalProvisioningOperationRepository
    {
        private readonly Dictionary<Guid, ServiceClientOperationalProvisioningOperation> _operations = [];
        public int StorageChecks { get; private set; }
        public Task VerifyStorageAsync(CancellationToken ct) { StorageChecks++; return Task.CompletedTask; }
        public Task<ServiceClientOperationalProvisioningOperation?> GetByCommandIdAsync(Guid commandId, CancellationToken ct) =>
            Task.FromResult(_operations.GetValueOrDefault(commandId));
        public Task<bool> TryReserveAsync(ServiceClientOperationalProvisioningOperation operation, CancellationToken ct) =>
            Task.FromResult(_operations.TryAdd(operation.CommandId, operation));
        public Task<bool> TryCompleteAsync(Guid commandId, string fingerprint, ServiceClientOperationalRecordedOutcome outcome,
            DateTimeOffset nowUtc, CancellationToken ct)
        {
            if (!_operations.TryGetValue(commandId, out var operation) || operation.RecordedOutcome is not null
                || operation.CommandFingerprint != fingerprint)
                return Task.FromResult(false);
            operation.RecordedOutcome = outcome;
            operation.State = ServiceClientOperationalProvisioningState.Completed;
            operation.Checkpoint = ServiceClientOperationalProvisioningCheckpoint.EvidenceRecorded;
            return Task.FromResult(true);
        }
        public Task<bool> TryMarkRecoveryRequiredAsync(Guid commandId, string fingerprint, CancellationToken ct) => Task.FromResult(true);
    }

    /// <summary>Counts deliveries only; the generated secret is never kept by the test.</summary>
    private sealed class CountingSink : IServiceClientSecretOutputSink
    {
        public int Deliveries { get; private set; }
        public Task PreflightAsync(string handle, CancellationToken ct) => Task.CompletedTask;
        public Task DeliverOnceAsync(Guid id, string code, string secret, CancellationToken ct)
        {
            Deliveries++;
            return Task.CompletedTask;
        }
    }

    internal static string Envelope(ServiceClientOperationalProvisioningRequest request, string token = "test-token", string marker = OperationalTestData.Marker) =>
        JsonSerializer.Serialize(new { accessToken = token, operationalMarker = marker, request }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

    private sealed class RunnerHarness : IServiceClientOperationalActorAuthorizer, IServiceClientSecretOutputSink, IServiceClientOperationalProvisioningService
    {
        public ServiceClientOperationalProvisioningRequest Request { get; }
        public Diten.AuthService.Api.Configuration.ServiceClientOperationalProvisioningOptions Options { get; }
        public StringWriter Output { get; } = new();
        public int Calls { get; private set; }
        public int PipePreflights { get; private set; }
        public string? Failure { get; init; }
        private readonly ServiceClientOperationalProvisioningRunner _runner;
        public RunnerHarness(string operation = "read-identity", IServiceClientSecretOutputSink? sink = null, string? handle = null)
        {
            Request = OperationalTestData.Request(operation);
            if (handle is not null) Request = Request with { InheritedPipeHandle = handle };
            Options = OperationalTestData.Options(Request);
            _runner = new(Microsoft.Extensions.Options.Options.Create(Options), OperationalTestData.Eligibility(Request), this, sink ?? this, this);
        }
        public Task<int> Run(string? json = null, string[]? arguments = null) => _runner.RunAsync(arguments ?? [ServiceClientOperationalProvisioningRunner.Mode],
            new StringReader(json ?? Envelope(Request)), Output, CancellationToken.None);
        public Task<ServiceClientOperationalActor> AuthorizeAsync(string token, string marker, CancellationToken ct) =>
            Failure == "authorization" ? throw new UnauthorizedAccessException("SENSITIVE-MESSAGE") : Task.FromResult(OperationalTestData.Actor);
        public Task PreflightAsync(string handle, CancellationToken ct) { PipePreflights++; return Task.CompletedTask; }
        public Task DeliverOnceAsync(Guid id, string code, string secret, CancellationToken ct) => throw new NotSupportedException();
        public Task<ServiceClientOperationalProvisioningResult> ExecuteAsync(ServiceClientOperationalProvisioningRequest request, ServiceClientOperationalActor actor, CancellationToken ct)
        {
            Calls++;
            switch (Failure)
            {
                case "conflict": throw new ServiceClientOperationalConflictException("SENSITIVE-MESSAGE");
                case "not-found": throw new ServiceClientOperationalNotFoundException("SENSITIVE-MESSAGE");
                case "manual": throw new ServiceClientOperationalRecoveryRequiredException("SENSITIVE-MESSAGE");
                case "pipe": throw new ServiceClientOperationalSecretDeliveryException("SENSITIVE-MESSAGE");
                case "unavailable": throw new InvalidOperationException("SENSITIVE-MESSAGE");
            }
            return Task.FromResult(new ServiceClientOperationalProvisioningResult(request.Operation, request.ServiceClientIdentityId!.Value,
                request.TenantId, request.ClientCode!, request.ServiceName!, request.Audience!, 0, "v1", "fingerprint", false, "not-emitted"));
        }
    }
}
