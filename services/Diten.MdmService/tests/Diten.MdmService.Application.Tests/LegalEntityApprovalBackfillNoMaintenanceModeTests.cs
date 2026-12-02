using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using Diten.MdmService.Api.Configuration;
using Diten.MdmService.Application.Tests.Audit;
using Microsoft.Extensions.Hosting;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T7 (MDM-0220-DL1), the Development no-maintenance mode: the real Api, started as a child process with
/// <c>--serve-api-without-startup-maintenance</c> (as ApiStartupExecutionModeMongoTests does), against the fixture's own
/// standalone mongod, leaves an AC-T6 row-1 document without its ApprovalStatus element — the backfill is start-up
/// maintenance. The child runs the Api output of THIS test build's own configuration (read from the test assembly), so a
/// change to Program.cs that this build compiled is what runs.
/// </summary>
public sealed class LegalEntityApprovalBackfillNoMaintenanceModeTests(AuditIntentTemporalMongoFixture mongo)
    : IClassFixture<AuditIntentTemporalMongoFixture>
{
    private const string Db = "diten_mdm_dl1_ac_t7_no_maintenance";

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
        var rows = client.GetDatabase(Db).GetCollection<BsonDocument>("mdm_legal_entities");
        var id = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        // AC-T6 row 1: Active, the ApprovalStatus element absent.
        await rows.InsertOneAsync(new BsonDocument
        {
            ["_id"] = new BsonBinaryData(id, GuidRepresentation.Standard),
            ["TenantId"] = new BsonBinaryData(tenant, GuidRepresentation.Standard),
            ["Code"] = "AC-T7-ROW-1",
            ["LegalName"] = "No maintenance company",
            ["LegalFormCode"] = "CORPORATION",
            ["OrganizationRoleCode"] = "LEGALENTITY",
            ["CountryCode"] = "TR",
            ["BaseCurrencyCode"] = "TRY",
            ["RegisteredAddressJson"] = string.Empty,
            ["OperationalStatus"] = 4,
            ["IsDeleted"] = false,
            ["Version"] = 0
        });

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

            var persisted = await rows.Find(Builders<BsonDocument>.Filter.Eq("_id",
                new BsonBinaryData(id, GuidRepresentation.Standard))).SingleAsync();
            Assert.False(persisted.Contains("ApprovalStatus"));
            Assert.Equal(0, persisted["Version"].AsInt32);
            Assert.Equal(0, await client.GetDatabase(Db).GetCollection<BsonDocument>(
                "mdm_legal_entity_approval_backfill_receipts").CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty));
            Assert.Equal(0, await client.GetDatabase(Db).GetCollection<BsonDocument>(
                "mdm_maintenance_markers").CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty));
        }
        finally
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
            }

            await client.DropDatabaseAsync(Db);
        }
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
        startInfo.Environment["JwtSettings__Secret"] = "test-only-mdm-dl1-no-maintenance-secret-of-thirty-two-bytes";
        startInfo.Environment["JwtSettings__Issuer"] = "mdm-dl1-no-maintenance-test";
        startInfo.Environment["JwtSettings__Audience"] = "mdm-dl1-no-maintenance-test";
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
