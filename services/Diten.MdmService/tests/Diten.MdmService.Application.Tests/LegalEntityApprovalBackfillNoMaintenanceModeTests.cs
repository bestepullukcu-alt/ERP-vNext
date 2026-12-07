using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.MdmService.Api.Configuration;
using Diten.MdmService.Api.Services.LegalEntities;
using Diten.MdmService.Application.Tests.Audit;
using Diten.MdmService.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Kit = Diten.MdmService.Application.Tests.LegalEntityApprovalBackfillTestKit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T14 (e) (MDM-0220-DL1, rev 2026-12-02b, §22.3.1 G.5) — the Development no-maintenance mode: the real Api,
/// started as a child process with <c>--serve-api-without-startup-maintenance</c> against the fixture's own standalone
/// mongod, transfers nothing; its gate opens only on the read-only check (no candidate tenant without a completion marker).
/// So an unmarked tenant's row 1 is answered 503 PENDING and stays as it was, while a transferred, marked tenant is
/// served. The child runs the Api output of THIS test build's own configuration (read from the test assembly), so a change
/// to the Api that this build compiled is what runs. In process, the same check counts one failed attempt.
/// </summary>
public sealed class LegalEntityApprovalBackfillNoMaintenanceModeTests(AuditIntentTemporalMongoFixture mongo)
    : IClassFixture<AuditIntentTemporalMongoFixture>
{
    private const string Db = "diten_mdm_dl1_ac_t7_no_maintenance";
    private const string CheckDb = "diten_mdm_dl1_ac_t14_check";
    private const string JwtSecret = "test-only-mdm-dl1-no-maintenance-secret-of-thirty-two-bytes";
    private const string JwtIssuer = "mdm-dl1-no-maintenance-test";
    private const string JwtAudience = "mdm-dl1-no-maintenance-test";

    [Fact]
    public async Task Standalone_mongod_answers_ping()
    {
        await PingStandaloneAsync();
    }

    [Fact]
    public async Task No_maintenance_mode_leaves_the_element_absent()
    {
        await PingStandaloneAsync();
        var client = new MongoClient(mongo.StandaloneConnectionString);
        await client.DropDatabaseAsync(Db);
        var id = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var rows = client.GetDatabase(Db).GetCollection<BsonDocument>("mdm_legal_entities");
        await rows.InsertOneAsync(Row1(id, tenant, approval: null)); // AC-T6 row 1 in an unmarked tenant

        var (status, body, output) = await LookupThroughChildAsync(id, tenant);

        try
        {
            Assert.Equal(503, status);
            Assert.Equal("LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING", FirstError(body));
            var persisted = await rows.Find(Builders<BsonDocument>.Filter.Eq("_id",
                new BsonBinaryData(id, GuidRepresentation.Standard))).SingleAsync();
            Assert.False(persisted.Contains("ApprovalStatus"));
            Assert.Equal(0, persisted["Version"].AsInt32);
            Assert.Equal(0, await client.GetDatabase(Db).GetCollection<BsonDocument>(Kit.Receipts)
                .CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty));
            Assert.Equal(0, await client.GetDatabase(Db).GetCollection<BsonDocument>(Kit.Markers)
                .CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty));
            Assert.Contains("without a completion marker", output); // the gate's Warning line for the unmarked tenant
        }
        finally
        {
            await client.DropDatabaseAsync(Db);
        }
    }

    [Fact]
    public async Task No_maintenance_mode_serves_a_transferred_tenant()
    {
        await PingStandaloneAsync();
        var client = new MongoClient(mongo.StandaloneConnectionString);
        await client.DropDatabaseAsync(Db);
        var id = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var database = client.GetDatabase(Db);
        // The same row as after a normal run: ApprovalStatus 3, and its tenant's completion marker.
        await database.GetCollection<BsonDocument>("mdm_legal_entities").InsertOneAsync(Row1(id, tenant, approval: 3));
        await database.GetCollection<BsonDocument>(Kit.Markers).InsertOneAsync(new BsonDocument
        {
            ["_id"] = $"{Kit.MarkerKey}:{tenant:D}",
            ["Key"] = Kit.MarkerKey,
            ["TenantId"] = new BsonBinaryData(tenant, GuidRepresentation.Standard),
            ["CompletedAtUtc"] = new BsonDateTime(DateTime.UtcNow),
            ["TransferredCount"] = 1
        });

        var (status, body, _) = await LookupThroughChildAsync(id, tenant);

        try
        {
            Assert.Equal(200, status);
            using var document = JsonDocument.Parse(body);
            Assert.Equal("APPROVED", document.RootElement.GetProperty("data").GetProperty("approvalStatus").GetString());
        }
        finally
        {
            await client.DropDatabaseAsync(Db);
        }
    }

    [Fact]
    public async Task No_maintenance_check_counts_an_unmarked_tenant_as_a_failed_attempt()
    {
        // In process, the real gate and the real store on a test mongod (MdmTestMongo), maintenance off.
        var failed = new System.Collections.Concurrent.ConcurrentQueue<string?>();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, l) =>
        {
            if (instrument.Meter.Name == LegalEntityApprovalBackfillGate.MeterName
                && instrument.Name == "mdm.legal_entity.approval_backfill_attempt_failed")
                l.EnableMeasurementEvents(instrument);
        };
        listener.SetMeasurementEventCallback<long>((instrument, value, tags, state) =>
        {
            string? error = null;
            foreach (var tag in tags) if (tag.Key == "error") error = tag.Value?.ToString();
            failed.Enqueue(error);
        });
        listener.Start();

        await using var provider = GateProvider(MdmTestMongo.ConnectionString, CheckDb);
        await Kit.ResetAsync(provider, CheckDb);
        var database = Kit.Database(provider, CheckDb);
        var row = new Kit.SeedDocument("R01", Guid.NewGuid(), Guid.NewGuid(), null, 4, false, true);
        await Kit.InsertAsync(database, row, "AC-T14-E-ROW-1");
        var before = await Kit.RawRowAsync(database, row.Id);
        var gate = provider.GetRequiredService<LegalEntityApprovalBackfillGate>();

        await gate.StartAsync(runStartupMaintenance: false, CancellationToken.None);

        Assert.False(gate.IsOpen);
        Assert.Equal(new[] { "UnmarkedCandidateTenant" }, failed.ToArray());
        Assert.Equal(before, await Kit.RawRowAsync(database, row.Id)); // read-only: nothing written
        Assert.Empty(await Kit.ReceiptsAsync(database));
        Assert.Empty(await Kit.MarkersOfAsync(database, row.TenantId));
    }

    // The production composition (AddApplication, AddPersistence, the runner and the gate as Program.cs registers them,
    // both singletons) plus the meter factory the web host adds; Platform's audit endpoint is the test's recorder.
    private static ServiceProvider GateProvider(string connectionString, string db)
    {
        var configuration = new Microsoft.Extensions.Configuration.ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Mongo:ConnectionString"] = connectionString,
                ["Mongo:DatabaseName"] = db
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMetrics();
        services.AddApplication();
        services.AddPersistence(configuration, runStartupMaintenance: false);
        services.AddSingleton(new Diten.MdmService.Persistence.Repositories.BrandProductStoreOptions());
        services.AddSingleton<Diten.MdmService.Application.Contracts.Audit.IPlatformAuditForwarder>(new BackfillRecordingForwarder());
        services.AddSingleton<LegalEntityApprovalStatusBackfillRunner>();
        services.AddSingleton<LegalEntityApprovalBackfillGate>();
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }

    private async Task<(int Status, string Body, string Output)> LookupThroughChildAsync(Guid id, Guid tenant)
    {
        var apiAssembly = ApiAssemblyOfThisBuild();
        Assert.True(File.Exists(apiAssembly), $"MDM API assembly of this build was not found: {apiAssembly}");
        var port = FreeLoopbackPort();
        using var process = ApiProcess(apiAssembly, Path.GetDirectoryName(apiAssembly)!, port);
        var output = new StringBuilder();
        process.OutputDataReceived += (_, e) => { if (!string.IsNullOrWhiteSpace(e.Data)) lock (output) output.AppendLine(e.Data); };
        process.ErrorDataReceived += (_, e) => { if (!string.IsNullOrWhiteSpace(e.Data)) lock (output) output.AppendLine(e.Data); };
        try
        {
            Assert.True(process.Start(), "MDM API child host did not start.");
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            Assert.True(await HealthyAsync(process, port, TimeSpan.FromSeconds(60)),
                $"MDM API child host did not become healthy.{Environment.NewLine}{output}");

            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token(tenant));
            using var response = await http.GetAsync($"http://127.0.0.1:{port}/api/legal-entities/{id}/lookup-validation");
            var body = await response.Content.ReadAsStringAsync();
            string text;
            lock (output) text = output.ToString();
            return ((int)response.StatusCode, body, text);
        }
        finally
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
            }
        }
    }

    private static BsonDocument Row1(Guid id, Guid tenant, int? approval)
    {
        var row = new BsonDocument
        {
            ["_id"] = new BsonBinaryData(id, GuidRepresentation.Standard),
            ["TenantId"] = new BsonBinaryData(tenant, GuidRepresentation.Standard),
            ["Code"] = "AC-T14-ROW-1",
            ["LegalName"] = "No maintenance company",
            ["LegalFormCode"] = "CORPORATION",
            ["OrganizationRoleCode"] = "LEGALENTITY",
            ["CountryCode"] = "TR",
            ["BaseCurrencyCode"] = "TRY",
            ["RegisteredAddressJson"] = string.Empty,
            ["OperationalStatus"] = 4,
            ["IsDeleted"] = false,
            ["Version"] = 0
        };
        if (approval is { } value) row["ApprovalStatus"] = value;
        return row;
    }

    // A tenant user's token signed with the CHILD's own JWT settings (the ones ApiProcess gives it).
    private static string Token(Guid tenant)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString("D")),
            new("actor_type", "tenant_user"),
            new("tenant_id", tenant.ToString("D")),
            new("permission", "mdm.legal-entities.read")
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecret));
        return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(JwtIssuer, JwtAudience, claims,
            DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(30), new SigningCredentials(key, SecurityAlgorithms.HmacSha256)));
    }

    private static string? FirstError(string body)
    {
        using var document = JsonDocument.Parse(body);
        return document.RootElement.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Array
               && errors.GetArrayLength() > 0
            ? errors[0].GetString()
            : null;
    }

    private async Task PingStandaloneAsync()
    {
        try
        {
            var client = new MongoClient(mongo.StandaloneConnectionString);
            await client.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                "OWNED_TEST_MONGO_STANDALONE_UNAVAILABLE: the fixture's own standalone mongod did not answer ping.", exception);
        }
    }

    /// <summary>
    /// The Api project's own output for the configuration THIS test assembly was built in (dotnet test -c X builds the
    /// referenced Api into its bin/X/net8.0) — never a fixed configuration, so the child runs what this build compiled.
    /// </summary>
    private static string ApiAssemblyOfThisBuild()
    {
        var configuration = typeof(LegalEntityApprovalBackfillNoMaintenanceModeTests).Assembly
            .GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration;
        Assert.False(string.IsNullOrWhiteSpace(configuration), "the test assembly carries no build configuration");
        var framework = new DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar)).Name;
        return Path.Combine(RepoRoot(), "services", "Diten.MdmService", "src", "Diten.MdmService.Api", "bin",
            configuration!, framework, "Diten.MdmService.Api.dll");
    }

    private Process ApiProcess(string apiAssembly, string workingDirectory, int port)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add(apiAssembly);
        startInfo.ArgumentList.Add(ApiStartupExecutionMode.ExactArgument);
        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = Environments.Development;
        startInfo.Environment["DOTNET_ENVIRONMENT"] = Environments.Development;
        startInfo.Environment["DevelopmentLocalSettings__Enabled"] = "false";
        startInfo.Environment["ASPNETCORE_URLS"] = $"http://127.0.0.1:{port}";
        startInfo.Environment["Mongo__ConnectionString"] = mongo.StandaloneConnectionString;
        startInfo.Environment["Mongo__DatabaseName"] = Db;
        startInfo.Environment["JwtSettings__Secret"] = JwtSecret;
        startInfo.Environment["JwtSettings__Issuer"] = JwtIssuer;
        startInfo.Environment["JwtSettings__Audience"] = JwtAudience;
        startInfo.Environment["TenantResolution__DevBypassEnabled"] = "false";
        startInfo.Environment["PlatformRegistration__BaseUrl"] = "";
        startInfo.Environment["AuditIntentDeliveryWorker__Enabled"] = "false";
        startInfo.Environment["ProductIdentityWorkflowWorker__Enabled"] = "false";
        startInfo.Environment["GlobalProductCorrectionWorkflowWorker__Enabled"] = "false";
        startInfo.Environment["GlobalProductRetirementRequestWorkflowWorker__Enabled"] = "false";
        startInfo.Environment["FirstGskuIdentityWorkflowWorker__Enabled"] = "false";
        startInfo.Environment["GskuCorrectionWorkflowWorker__Enabled"] = "false";
        startInfo.Environment["GskuRetirementRequestWorkflowWorker__Enabled"] = "false";
        startInfo.Environment["LskuIdentityWorkflowWorker__Enabled"] = "false";
        startInfo.Environment["LskuRetirementRequestWorkflowWorker__Enabled"] = "false";
        return new Process { StartInfo = startInfo };
    }

    private static async Task<bool> HealthyAsync(Process process, int port, TimeSpan timeout)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(1) };
        var deadline = DateTimeOffset.UtcNow + timeout;
        while (DateTimeOffset.UtcNow < deadline)
        {
            if (process.HasExited) return false;
            try
            {
                using var response = await client.GetAsync($"http://127.0.0.1:{port}/health");
                if (response.StatusCode == HttpStatusCode.OK) return true;
            }
            catch (HttpRequestException)
            {
                // the listener is not up yet
            }
            catch (TaskCanceledException)
            {
                // the next bounded attempt may see it
            }

            await Task.Delay(100);
        }

        return false;
    }

    private static int FreeLoopbackPort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        try { return ((IPEndPoint)listener.LocalEndpoint).Port; }
        finally { listener.Stop(); }
    }

    private static string RepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "AGENTS.md"))) return directory.FullName;
            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("REPO_ROOT_NOT_FOUND");
    }
}
