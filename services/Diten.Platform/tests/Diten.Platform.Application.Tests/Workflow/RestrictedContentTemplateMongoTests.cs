using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Diten.Platform.API.Configuration;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Workflow;
using Diten.Platform.Application.Features.Workflow.Commands;
using Diten.Platform.Application.Features.Workflow.Operations;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Entities.Workflow;
using Diten.Platform.Domain.Enums.Workflow;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Diten.Platform.Tests.Shared;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Workflow;

/// <summary>
/// MOD-0023-FU06 DL-2 — the restricted-content template, through the REAL wiring (the operator command's own
/// <see cref="WorkflowTemplatesOperationalMode.BuildServices"/>: AddApplication + AddInfrastructure, the definitions' own
/// commands and pipeline) on the test process's own mongod (DITEN_TEST_MONGOD), one fixed-name database per test.
///
/// <para>"The tenant API" here is what the controller does: build the command from the request body (JSON bound with the web
/// defaults) and send it — no catalog channel. "The catalog" is <c>--ensure-workflow-templates</c> over a catalog file of the
/// test's own (the product catalog is not touched: the hire-onboarding entry is the next work package's).</para>
/// </summary>
[Trait("Category", "Mongo")]
public sealed class RestrictedContentTemplateMongoTests
{
    private const string OperatorEnvironment = "Staging";
    private const string Restricted = "RESTRICTED-TEST-1";
    private const string Plain = "PLAIN-TEST-1";
    private static readonly string[] ReasonCodes = ["WITHDRAWN", "DATA_ENTRY_ERROR"];
    private const string CleanDefinition = """{"stages":[{"code":"s1","name":"S1","steps":[{"code":"a","name":"A","type":"approval"}]}]}""";
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    [Fact(DisplayName = "[MOD-0023-FU06:AC-7] The catalog creates and publishes a restricted template: the flag on the template, the list on the version")]
    public async Task The_catalog_installs_a_restricted_template_with_the_flag_and_the_list()
    {
        await using var world = await World.StartAsync("wf_restricted_install");
        var tenant = await world.ActiveTenantAsync();
        var catalog = world.WriteCatalog(Entry(Restricted, true, ReasonCodes), Entry(Plain, false));

        var (exit, output, error) = await world.RunAsync(catalog, "--tenant", tenant.ToString(), "--apply");

        Assert.True(exit == EnsureWorkflowTemplatesCommandLine.Done, error);
        Assert.Contains($"{Restricted,-28} {EnsureWorkflowTemplatesCommandLine.CreatedAndPublished}", output);
        var (template, versions) = await world.DefinitionAsync(tenant, Restricted);
        Assert.True(template!.RestrictedContent);
        Assert.Equal(WorkflowTemplateStatus.Published, template.Status);
        var version = Assert.Single(versions);
        Assert.Equal(template.ActivePublishedVersionId, version.Id);
        Assert.Equal(ReasonCodes, version.ReasonCodes);

        // As stored: the flag is a field of the template document, the list a field of the version document.
        var rawTemplate = await world.RawAsync(PlatformCollections.WorkflowTemplates, Restricted);
        Assert.True(rawTemplate["RestrictedContent"].AsBoolean);
        var rawVersion = await world.RawVersionAsync(template.Id);
        Assert.Equal(ReasonCodes, rawVersion["ReasonCodes"].AsBsonArray.Select(x => x.AsString));
        Assert.False(rawVersion.Contains("RestrictedContent"));

        // A template that is not restricted: flag false, no list.
        var (plain, plainVersions) = await world.DefinitionAsync(tenant, Plain);
        Assert.False(plain!.RestrictedContent);
        Assert.Empty(Assert.Single(plainVersions).ReasonCodes);
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-7] A second apply writes nothing, and a dry run writes nothing")]
    public async Task Running_the_catalog_again_and_a_dry_run_write_nothing()
    {
        await using var world = await World.StartAsync("wf_restricted_rerun");
        var tenant = await world.ActiveTenantAsync();
        var other = await world.ActiveTenantAsync();
        var catalog = world.WriteCatalog(Entry(Restricted, true, ReasonCodes));

        var (dryExit, dryOutput, dryError) = await world.RunAsync(catalog, "--tenant", other.ToString());
        Assert.True(dryExit == EnsureWorkflowTemplatesCommandLine.Done, dryError);
        Assert.Contains(EnsureWorkflowTemplatesCommandLine.WouldCreateAndPublish, dryOutput);
        Assert.Equal(0, await world.WorkflowDocumentCountAsync());

        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, (await world.RunAsync(catalog, "--tenant", tenant.ToString(), "--apply")).Exit);
        var before = await world.SnapshotAsync();

        var (exit, output, error) = await world.RunAsync(catalog, "--tenant", tenant.ToString(), "--apply");

        Assert.True(exit == EnsureWorkflowTemplatesCommandLine.Done, error);
        Assert.Contains($"{Restricted,-28} {EnsureWorkflowTemplatesCommandLine.AlreadyPublished}", output);
        Assert.Equal(before, await world.SnapshotAsync());
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-7] A definition whose flag or list differs from the entry is left as it is (drift / needs-owner)")]
    public async Task A_stored_definition_that_differs_from_the_entry_in_flag_or_list_is_left_alone()
    {
        await using var world = await World.StartAsync("wf_restricted_drift");
        var tenant = await world.ActiveTenantAsync();
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, (await world.RunAsync(
            world.WriteCatalog(Entry(Restricted, true, ReasonCodes), Entry(Plain, false)), "--tenant", tenant.ToString(), "--apply")).Exit);
        var before = await world.SnapshotAsync();

        // The entry now lists other codes, and the restricted one is made plain / the plain one restricted: nothing is overwritten.
        var (exit, output, _) = await world.RunAsync(
            world.WriteCatalog(Entry(Restricted, true, ["OTHER"]), Entry(Plain, true, ["X"])), "--tenant", tenant.ToString(), "--apply");
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.NeedsAttention, exit);
        Assert.Contains($"{Restricted,-28} {EnsureWorkflowTemplatesCommandLine.Drift}", output);
        Assert.Contains($"{Plain,-28} {EnsureWorkflowTemplatesCommandLine.Drift}", output);

        var (exitPlain, outputPlain, _) = await world.RunAsync(
            world.WriteCatalog(Entry(Restricted, false), Entry(Plain, false)), "--tenant", tenant.ToString(), "--apply");
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.NeedsAttention, exitPlain);
        Assert.Contains($"{Restricted,-28} {EnsureWorkflowTemplatesCommandLine.Drift}", outputPlain);
        Assert.Equal(before, await world.SnapshotAsync());
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-7] An unpublished definition whose flag differs from the entry needs its owner and is not written")]
    public async Task An_unpublished_definition_with_another_flag_needs_the_owner()
    {
        await using var world = await World.StartAsync("wf_restricted_owner");
        var tenant = await world.ActiveTenantAsync();
        await world.SeedDraftAsync(tenant, Restricted); // a plain Draft the tenant made first
        var before = await world.SnapshotAsync();

        var (exit, output, _) = await world.RunAsync(world.WriteCatalog(Entry(Restricted, true, ReasonCodes)), "--tenant", tenant.ToString(), "--apply");

        Assert.Equal(EnsureWorkflowTemplatesCommandLine.NeedsAttention, exit);
        Assert.Contains($"{Restricted,-28} {EnsureWorkflowTemplatesCommandLine.NeedsOwner}", output);
        Assert.Equal(before, await world.SnapshotAsync());
        Assert.False((await world.DefinitionAsync(tenant, Restricted)).Template!.RestrictedContent); // never turned on afterwards
    }

    [Theory(DisplayName = "[MOD-0023-FU06:AC-8] A tenant API create that names the restricted flag or the list is refused with 400 and writes nothing")]
    [InlineData("""{"templateCode":"T-1","name":"N","restrictedContent":true}""", "restrictedContent")]
    [InlineData("""{"templateCode":"T-1","name":"N","restrictedContent":false}""", "restrictedContent")]
    [InlineData("""{"templateCode":"T-1","name":"N","reasonCodes":["A"]}""", "reasonCodes")]
    [InlineData("""{"templateCode":"T-1","name":"N","reasonCodes":[]}""", "reasonCodes")]
    [InlineData("""{"templateCode":"T-1","name":"N","restrictedContent":true,"reasonCodes":["A"]}""", "restrictedContent, reasonCodes")]
    public async Task A_tenant_create_naming_the_restricted_setting_is_refused(string body, string fields)
    {
        await using var world = await World.StartAsync("wf_restricted_create_" + Math.Abs(body.GetHashCode()));
        var tenant = await world.ActiveTenantAsync();

        var response = await world.TenantCreateAsync(tenant, body);

        Assert.False(response.IsSuccessful);
        Assert.Equal(400, response.StatusCode);
        Assert.Equal(WorkflowReasonCodes.WorkflowRestrictedFieldNotAccepted, response.ReasonCode);
        Assert.Contains(fields, Assert.Single(response.Errors));
        Assert.DoesNotContain("\"A\"", string.Join(' ', response.Errors)); // the field name only, never a value
        Assert.Equal(0, await world.WorkflowDocumentCountAsync());
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-8] A tenant API publish that names the restricted flag or the list is refused with 400 and writes nothing")]
    public async Task A_tenant_publish_naming_the_restricted_setting_is_refused()
    {
        await using var world = await World.StartAsync("wf_restricted_publish_fields");
        var tenant = await world.ActiveTenantAsync();
        var created = await world.TenantCreateAsync(tenant, """{"templateCode":"T-2","name":"N"}""");
        Assert.True(created.IsSuccessful);

        foreach (var extra in new[] { "\"restrictedContent\":true", "\"restrictedContent\":false", "\"reasonCodes\":[\"A\"]" })
        {
            var response = await world.TenantPublishAsync(tenant, created.Data!.Id, CleanDefinition, extra);
            Assert.Equal(400, response.StatusCode);
            Assert.Equal(WorkflowReasonCodes.WorkflowRestrictedFieldNotAccepted, response.ReasonCode);
        }

        var (template, versions) = await world.DefinitionAsync(tenant, "T-2");
        Assert.Empty(versions);
        Assert.Equal(WorkflowTemplateStatus.Draft, template!.Status);
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-8] No tenant API path opens the flag on a plain template or closes it on a restricted one")]
    public async Task No_tenant_path_changes_the_flag()
    {
        await using var world = await World.StartAsync("wf_restricted_flag_fixed");
        var tenant = await world.ActiveTenantAsync();

        // A plain template made, published, and given a rule through the tenant API stays plain.
        var created = await world.TenantCreateAsync(tenant, """{"templateCode":"T-3","name":"N"}""");
        Assert.Equal(201, created.StatusCode);
        Assert.Equal(200, (await world.TenantPublishAsync(tenant, created.Data!.Id, CleanDefinition)).StatusCode);
        Assert.Equal(201, (await world.TenantSlaRuleAsync(tenant, created.Data.Id)).StatusCode);
        Assert.False((await world.DefinitionAsync(tenant, "T-3")).Template!.RestrictedContent);

        // A restricted template put in by the catalog stays restricted through every tenant write that reaches it.
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, (await world.RunAsync(
            world.WriteCatalog(Entry(Restricted, true, ReasonCodes)), "--tenant", tenant.ToString(), "--apply")).Exit);
        var restricted = (await world.DefinitionAsync(tenant, Restricted)).Template!;
        var before = await world.RawDefinitionAsync(Restricted);

        Assert.Equal(409, (await world.TenantCreateAsync(tenant, $$"""{"templateCode":"{{Restricted}}","name":"N"}""")).StatusCode);
        Assert.Equal(409, (await world.TenantPublishAsync(tenant, restricted.Id, CleanDefinition)).StatusCode);
        Assert.Equal(409, (await world.TenantSlaRuleAsync(tenant, restricted.Id)).StatusCode);

        Assert.True((await world.DefinitionAsync(tenant, Restricted)).Template!.RestrictedContent);
        Assert.Equal(before, await world.RawDefinitionAsync(Restricted));
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-9] A tenant API publish on a restricted template is refused with 409 and the active version stays")]
    public async Task A_tenant_publish_on_a_restricted_template_is_refused_and_the_active_version_stays()
    {
        await using var world = await World.StartAsync("wf_restricted_publish_409");
        var tenant = await world.ActiveTenantAsync();
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, (await world.RunAsync(
            world.WriteCatalog(Entry(Restricted, true, ReasonCodes)), "--tenant", tenant.ToString(), "--apply")).Exit);
        var (template, versions) = await world.DefinitionAsync(tenant, Restricted);
        var active = template!.ActivePublishedVersionId;
        var before = await world.RawDefinitionAsync(Restricted);

        var response = await world.TenantPublishAsync(tenant, template.Id, CleanDefinition, expectedTemplateVersion: template.Version);

        Assert.Equal(409, response.StatusCode);
        Assert.Equal(WorkflowReasonCodes.WorkflowRestrictedTemplateLocked, response.ReasonCode);
        var (after, afterVersions) = await world.DefinitionAsync(tenant, Restricted);
        Assert.Equal(active, after!.ActivePublishedVersionId);
        Assert.Equal(versions.Count, afterVersions.Count);
        Assert.Equal(before, await world.RawDefinitionAsync(Restricted)); // byte for byte
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-9] A catalog-channel publish of a new version keeps the flag and carries its own list")]
    public async Task A_catalog_publish_of_a_new_version_keeps_the_flag()
    {
        await using var world = await World.StartAsync("wf_restricted_new_version");
        var tenant = await world.ActiveTenantAsync();
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, (await world.RunAsync(
            world.WriteCatalog(Entry(Restricted, true, ReasonCodes)), "--tenant", tenant.ToString(), "--apply")).Exit);
        var (template, _) = await world.DefinitionAsync(tenant, Restricted);
        var newer = new[] { "CORRECTED" };

        var response = await world.CatalogPublishAsync(tenant, template!.Id, CleanDefinition, restricted: true, newer, template.Version);

        Assert.True(response.IsSuccessful, string.Join(';', response.Errors));
        var (after, versions) = await world.DefinitionAsync(tenant, Restricted);
        Assert.True(after!.RestrictedContent); // the flag is kept
        Assert.Equal(2, versions.Count);
        Assert.Equal(response.Data!.TemplateVersionId, after.ActivePublishedVersionId);
        Assert.Equal(newer, versions.Single(v => v.Id == after.ActivePublishedVersionId).ReasonCodes);
        Assert.Equal(ReasonCodes, versions.Single(v => v.VersionNumber == 1).ReasonCodes); // the old version is unchanged
    }

    // The command itself: "a new catalog version" = the loaded catalog's catalogVersion is HIGHER than the one named in the publish
    // reason of the version this command wrote; then the restricted entry (definition or list changed) is published as a new version.
    [Fact(DisplayName = "[MOD-0023-FU06:AC-9] The catalog command publishes a restricted entry's new catalog version as a new version and keeps the flag")]
    public async Task The_catalog_command_publishes_a_new_catalog_version_of_a_restricted_entry()
    {
        await using var world = await World.StartAsync("wf_restricted_catalog_v2");
        var tenant = await world.ActiveTenantAsync();
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, (await world.RunAsync(
            world.WriteCatalog(Entry(Restricted, true, ReasonCodes)), "--tenant", tenant.ToString(), "--apply")).Exit);
        var first = (await world.DefinitionAsync(tenant, Restricted)).Versions.Single();
        var v2 = world.WriteCatalogVersion(2, RestrictedContentDefinitionRulesTests.Entry(Restricted, true, ["CORRECTED", "WITHDRAWN"], """, "description": "second edition" """));
        var beforeDry = await world.SnapshotAsync();

        var (dryExit, dryOutput, _) = await world.RunAsync(v2, "--tenant", tenant.ToString());
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, dryExit);
        Assert.Contains($"{Restricted,-28} {EnsureWorkflowTemplatesCommandLine.WouldPublishNewVersion}", dryOutput);
        Assert.Equal(beforeDry, await world.SnapshotAsync());

        var (exit, output, error) = await world.RunAsync(v2, "--tenant", tenant.ToString(), "--apply");

        Assert.True(exit == EnsureWorkflowTemplatesCommandLine.Done, error);
        Assert.Contains($"{Restricted,-28} {EnsureWorkflowTemplatesCommandLine.Published}", output);
        var (template, versions) = await world.DefinitionAsync(tenant, Restricted);
        Assert.True(template!.RestrictedContent); // the flag is kept
        Assert.Equal(2, versions.Count);
        var active = versions.Single(v => v.Id == template.ActivePublishedVersionId);
        Assert.Equal(2, active.VersionNumber);
        Assert.Equal("WP-PLT-WORKFLOW-TEMPLATES-01 catalog v2", active.PublishReason);
        Assert.Equal(["CORRECTED", "WITHDRAWN"], active.ReasonCodes);
        var old = versions.Single(v => v.Id == first.Id);
        Assert.Equal(ReasonCodes, old.ReasonCodes); // the first version is unchanged
        Assert.Equal(first.DefinitionJson, old.DefinitionJson);

        // And again: nothing left to do.
        var settled = await world.SnapshotAsync();
        var (againExit, againOutput, _) = await world.RunAsync(v2, "--tenant", tenant.ToString(), "--apply");
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, againExit);
        Assert.Contains($"{Restricted,-28} {EnsureWorkflowTemplatesCommandLine.AlreadyPublished}", againOutput);
        Assert.Equal(settled, await world.SnapshotAsync());
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-9] A newer catalog version does not change what a template that is not restricted does (still drift)")]
    public async Task A_newer_catalog_version_leaves_a_plain_template_as_drift()
    {
        await using var world = await World.StartAsync("wf_restricted_plain_v2");
        var tenant = await world.ActiveTenantAsync();
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, (await world.RunAsync(
            world.WriteCatalog(Entry(Plain, false)), "--tenant", tenant.ToString(), "--apply")).Exit);
        var before = await world.SnapshotAsync();

        var (exit, output, _) = await world.RunAsync(
            world.WriteCatalogVersion(2, RestrictedContentDefinitionRulesTests.Entry(Plain, false, null, """, "description": "second edition" """)),
            "--tenant", tenant.ToString(), "--apply");

        Assert.Equal(EnsureWorkflowTemplatesCommandLine.NeedsAttention, exit);
        Assert.Contains($"{Plain,-28} {EnsureWorkflowTemplatesCommandLine.Drift}", output);
        Assert.Equal(before, await world.SnapshotAsync());
    }

    [Theory(DisplayName = "[MOD-0023-FU06:AC-9] A tenant API publish on a restricted template is refused with 409 whatever the body (signature step, text that is not JSON)")]
    [InlineData("""{"stages":[{"code":"s1","steps":[{"code":"a","requirements":{"signatureRequired":true,"signatureMeaning":"approve"}}]}]}""")]
    [InlineData("{ this is not json")]
    public async Task A_tenant_publish_on_a_restricted_template_is_409_before_the_body_is_read(string definition)
    {
        await using var world = await World.StartAsync("wf_restricted_409_first_" + Math.Abs(definition.GetHashCode()));
        var tenant = await world.ActiveTenantAsync();
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, (await world.RunAsync(
            world.WriteCatalog(Entry(Restricted, true, ReasonCodes)), "--tenant", tenant.ToString(), "--apply")).Exit);
        var template = (await world.DefinitionAsync(tenant, Restricted)).Template!;
        var before = await world.RawDefinitionAsync(Restricted);

        var response = await world.TenantPublishAsync(tenant, template.Id, definition);

        Assert.Equal(409, response.StatusCode);
        Assert.Equal(WorkflowReasonCodes.WorkflowRestrictedTemplateLocked, response.ReasonCode);
        Assert.Equal(before, await world.RawDefinitionAsync(Restricted));
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-9] The catalog channel cannot change a stored template's flag by publishing")]
    public async Task The_catalog_channel_cannot_open_or_close_the_flag_by_publishing()
    {
        await using var world = await World.StartAsync("wf_restricted_channel_mismatch");
        var tenant = await world.ActiveTenantAsync();
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, (await world.RunAsync(
            world.WriteCatalog(Entry(Restricted, true, ReasonCodes), Entry(Plain, false)), "--tenant", tenant.ToString(), "--apply")).Exit);
        var restricted = (await world.DefinitionAsync(tenant, Restricted)).Template!;
        var plain = (await world.DefinitionAsync(tenant, Plain)).Template!;
        var before = await world.SnapshotAsync();

        var close = await world.CatalogPublishAsync(tenant, restricted.Id, CleanDefinition, restricted: false, [], restricted.Version);
        var open = await world.CatalogPublishAsync(tenant, plain.Id, CleanDefinition, restricted: true, ["A"], plain.Version);

        Assert.Equal(409, close.StatusCode);
        Assert.Equal(409, open.StatusCode);
        Assert.Equal(before, await world.SnapshotAsync());
    }

    [Theory(DisplayName = "[MOD-0023-FU06:AC-10] A restricted publish whose definition or list is refused writes no version")]
    [InlineData("""{"stages":[{"code":"s1","steps":[{"code":"a","sla":{"dueInMinutes":10}}]}]}""", new[] { "A" })]
    [InlineData("""{"stages":[{"code":"s1","steps":[{"code":"a","assignment":{"candidatePrincipalIds":["role:hr"]}}]}]}""", new[] { "A" })]
    [InlineData("""{"stages":[{"code":"s1","steps":[{"code":"a","requirements":{"signatureRequired":true,"signatureMeaning":"approve"}}]}]}""", new[] { "A" })]
    [InlineData("""{"stages":[{"code":"s1","steps":[{"code":"a","requirements":{"commentRequired":true}}]}]}""", new[] { "A" })]
    [InlineData(CleanDefinition, new string[0])]
    [InlineData(CleanDefinition, new[] { "A", "A" })]
    public async Task A_restricted_publish_with_a_refused_definition_or_list_writes_no_version(string definition, string[] codes)
    {
        await using var world = await World.StartAsync("wf_restricted_def_" + Math.Abs((definition + string.Join(',', codes)).GetHashCode()));
        var tenant = await world.ActiveTenantAsync();
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, (await world.RunAsync(
            world.WriteCatalog(Entry(Restricted, true, ReasonCodes)), "--tenant", tenant.ToString(), "--apply")).Exit);
        var template = (await world.DefinitionAsync(tenant, Restricted)).Template!;
        var before = await world.RawDefinitionAsync(Restricted);

        var response = await world.CatalogPublishAsync(tenant, template.Id, definition, restricted: true, codes, template.Version);

        Assert.Equal(400, response.StatusCode);
        Assert.Equal(WorkflowReasonCodes.WorkflowRestrictedDefinitionInvalid, response.ReasonCode);
        Assert.Equal(before, await world.RawDefinitionAsync(Restricted));
        Assert.Equal(0, await world.SlaRuleCountAsync());
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-11] A tenant API time-limit or escalation rule for a restricted template is refused with 409 and no rule is written")]
    public async Task A_tenant_rule_for_a_restricted_template_is_refused_and_not_written()
    {
        await using var world = await World.StartAsync("wf_restricted_sla");
        var tenant = await world.ActiveTenantAsync();
        Assert.Equal(EnsureWorkflowTemplatesCommandLine.Done, (await world.RunAsync(
            world.WriteCatalog(Entry(Restricted, true, ReasonCodes), Entry(Plain, false)), "--tenant", tenant.ToString(), "--apply")).Exit);
        var restricted = (await world.DefinitionAsync(tenant, Restricted)).Template!;
        var plain = (await world.DefinitionAsync(tenant, Plain)).Template!;

        var refused = await world.TenantSlaRuleAsync(tenant, restricted.Id);

        Assert.Equal(409, refused.StatusCode);
        Assert.Equal(WorkflowReasonCodes.WorkflowRestrictedTemplateLocked, refused.ReasonCode);
        Assert.Equal(0, await world.SlaRuleCountAsync());

        // Non-vacuity: the same request for a template that is not restricted is accepted, so the 409 above is the flag's.
        var accepted = await world.TenantSlaRuleAsync(tenant, plain.Id);
        Assert.Equal(201, accepted.StatusCode);
        Assert.Equal(1, await world.SlaRuleCountAsync());
    }

    private static JsonObject Entry(string code, bool restricted, string[]? reasonCodes = null) =>
        RestrictedContentDefinitionRulesTests.Entry(code, restricted, reasonCodes);

    /// <summary>One test's database and the operator wiring over it (the same wiring the catalog command runs through).</summary>
    private sealed class World : IAsyncDisposable
    {
        private readonly IConfiguration _configuration;
        private readonly ServiceProvider _provider;
        private readonly List<string> _files = [];

        private World(IMongoDatabase database, IConfiguration configuration)
        {
            Database = database;
            _configuration = configuration;
            _provider = Build();
        }

        public IMongoDatabase Database { get; }

        public static async Task<World> StartAsync(string databaseName)
        {
            var connection = await PlatformTestMongo.ConnectionStringAsync();
            var client = new MongoClient(connection);
            await client.DropDatabaseAsync(databaseName);
            static string Throwaway() => Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            var configuration = new ConfigurationBuilder()
                .AddConfiguration(WorkflowOrphanRecoveryOperationalMode.ReadConfiguration(OperatorEnvironment, AppContext.BaseDirectory))
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["MongoDbSettings:ConnectionString"] = connection,
                    ["MongoDbSettings:DatabaseName"] = databaseName,
                    ["JwtSettings:Secret"] = Throwaway(),
                    ["AuthService:InternalApiKey"] = Throwaway(),
                    ["ModuleRegistrationCredentials:Mdm:ActiveSecret"] = Throwaway()
                })
                .Build();
            return new World(client.GetDatabase(databaseName), configuration);
        }

        private ServiceProvider Build() =>
            WorkflowTemplatesOperationalMode.BuildServices(_configuration, OperatorEnvironment, AppContext.BaseDirectory, null);

        /// <summary>A catalog file of the test's own (version 1), deleted when the world is disposed.</summary>
        public string WriteCatalog(params JsonObject[] entries) => WriteCatalogVersion(1, entries);

        public string WriteCatalogVersion(int catalogVersion, params JsonObject[] entries)
        {
            var path = Path.Combine(Path.GetTempPath(), "fu06-catalog-" + Guid.NewGuid().ToString("N") + ".json");
            File.WriteAllText(path, new JsonObject
            {
                ["catalogVersion"] = catalogVersion,
                ["templates"] = new JsonArray(entries.Select(e => (JsonNode)JsonNode.Parse(e.ToJsonString())!).ToArray())
            }.ToJsonString());
            _files.Add(path);
            return path;
        }

        public async Task<(int Exit, string Output, string Error)> RunAsync(string catalogPath, params string[] arguments)
        {
            using var output = new StringWriter();
            using var error = new StringWriter();
            var exit = await EnsureWorkflowTemplatesCommandLine.RunAsync(
                [EnsureWorkflowTemplatesCommandLine.Argument, .. arguments], Build, catalogPath, output, error);
            return (exit, output.ToString(), error.ToString());
        }

        public async Task<Guid> ActiveTenantAsync()
        {
            var tenantId = Guid.NewGuid();
            await using var scope = _provider.CreateAsyncScope();
            var code = "WFR" + tenantId.ToString("N")[..8].ToUpperInvariant();
            await scope.ServiceProvider.GetRequiredService<ITenantRegistryRepository>().CreateAsync(new Tenant
            {
                Id = tenantId, Code = code, Slug = code.ToLowerInvariant(), Name = code, DisplayName = code,
                Domain = code.ToLowerInvariant() + ".test", Status = TenantStatus.Active
            });
            return tenantId;
        }

        private async Task<T> InTenantAsync<T>(Guid tenant, Func<IMediator, Task<T>> send)
        {
            await using var scope = _provider.CreateAsyncScope();
            using var tenantScope = TenantScope.Begin(scope.ServiceProvider.GetRequiredService<ITenantContext>(), tenant);
            return await send(scope.ServiceProvider.GetRequiredService<IMediator>());
        }

        // ── the tenant API: the controller binds the body and sends the command; there is no catalog channel here ──

        public Task<Response<WorkflowDefinitionDetailDto>> TenantCreateAsync(Guid tenant, string body)
        {
            var request = JsonSerializer.Deserialize<CreateWorkflowDefinitionRequest>(body, Web)!;
            return InTenantAsync(tenant, mediator => mediator.Send(new CreateWorkflowDefinitionCommand(request, "corr-create")));
        }

        public Task<Response<PublishWorkflowDefinitionResponse>> TenantPublishAsync(
            Guid tenant, Guid templateId, string definition, string? extraJson = null, int? expectedTemplateVersion = null)
        {
            var body = $$"""{"definitionJson":{{JsonSerializer.Serialize(definition)}},"schemaVersion":"1.0","expressionVersion":"1.0"{{(expectedTemplateVersion is null ? "" : $",\"expectedTemplateVersion\":{expectedTemplateVersion}")}}{{(extraJson is null ? "" : "," + extraJson)}}}""";
            var request = JsonSerializer.Deserialize<PublishWorkflowDefinitionRequest>(body, Web)!;
            return InTenantAsync(tenant, mediator => mediator.Send(new PublishWorkflowDefinitionCommand(templateId, request, "corr-publish")));
        }

        public Task<Response<SlaEscalationRuleDto>> TenantSlaRuleAsync(Guid tenant, Guid templateId) =>
            InTenantAsync(tenant, mediator => mediator.Send(new CreateSlaEscalationRuleCommand(
                new CreateSlaEscalationRuleRequest(templateId, "s1", "a", 30, 60, null, ["user:" + Guid.NewGuid().ToString("D")]), "corr-sla")));

        /// <summary>The catalog channel by itself (what the operator command sends), to reach the handler's paths the command
        /// does not (a new version on a published template, a mismatching flag, a refused list).</summary>
        public Task<Response<PublishWorkflowDefinitionResponse>> CatalogPublishAsync(
            Guid tenant, Guid templateId, string definition, bool restricted, IReadOnlyList<string> codes, int expectedTemplateVersion) =>
            InTenantAsync(tenant, mediator => mediator.Send(new PublishWorkflowDefinitionCommand(
                templateId,
                new PublishWorkflowDefinitionRequest(definition, "1.0", "1.0", expectedTemplateVersion, null, "test catalog"),
                "corr-catalog")
            {
                Catalog = new WorkflowCatalogWrite(restricted, codes)
            }));

        public async Task SeedDraftAsync(Guid tenant, string code)
        {
            Assert.True((await TenantCreateAsync(tenant, $$"""{"templateCode":"{{code}}","name":"Designed by the tenant"}""")).IsSuccessful);
        }

        public async Task<(WorkflowTemplate? Template, IReadOnlyList<WorkflowTemplateVersion> Versions)> DefinitionAsync(Guid tenant, string code)
        {
            await using var scope = _provider.CreateAsyncScope();
            using var tenantScope = TenantScope.Begin(scope.ServiceProvider.GetRequiredService<ITenantContext>(), tenant);
            var template = await scope.ServiceProvider.GetRequiredService<IWorkflowTemplateRepository>().GetByTemplateCodeAsync(code);
            var versions = template is null
                ? []
                : await scope.ServiceProvider.GetRequiredService<IWorkflowTemplateVersionRepository>().ListByTemplateIdAsync(template.Id);
            return (template, versions);
        }

        public async Task<BsonDocument> RawAsync(string collection, string templateCode) =>
            await Database.GetCollection<BsonDocument>(collection).Find(Builders<BsonDocument>.Filter.Eq("TemplateCode", templateCode)).SingleAsync();

        public async Task<BsonDocument> RawVersionAsync(Guid templateId) =>
            await Database.GetCollection<BsonDocument>(PlatformCollections.WorkflowTemplateVersions)
                .Find(Builders<BsonDocument>.Filter.Eq("TemplateId", new BsonBinaryData(templateId, GuidRepresentation.Standard))).SingleAsync();

        /// <summary>The definition and all its versions, as stored (byte-for-byte comparison).</summary>
        public async Task<string> RawDefinitionAsync(string code)
        {
            var template = await RawAsync(PlatformCollections.WorkflowTemplates, code);
            var versions = await Database.GetCollection<BsonDocument>(PlatformCollections.WorkflowTemplateVersions)
                .Find(Builders<BsonDocument>.Filter.Eq("TemplateId", template["_id"])).ToListAsync();
            return template.ToJson() + "\n" + string.Join("\n", versions.Select(v => v.ToJson()));
        }

        public async Task<string> SnapshotAsync()
        {
            var templates = await Database.GetCollection<BsonDocument>(PlatformCollections.WorkflowTemplates)
                .Find(FilterDefinition<BsonDocument>.Empty).Sort(Builders<BsonDocument>.Sort.Ascending("_id")).ToListAsync();
            var versions = await Database.GetCollection<BsonDocument>(PlatformCollections.WorkflowTemplateVersions)
                .Find(FilterDefinition<BsonDocument>.Empty).Sort(Builders<BsonDocument>.Sort.Ascending("_id")).ToListAsync();
            return string.Join("\n", templates.Concat(versions).Select(document => document.ToJson()));
        }

        public async Task<long> WorkflowDocumentCountAsync() =>
            await Database.GetCollection<BsonDocument>(PlatformCollections.WorkflowTemplates).CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty)
            + await Database.GetCollection<BsonDocument>(PlatformCollections.WorkflowTemplateVersions).CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty);

        public async Task<long> SlaRuleCountAsync() =>
            await Database.GetCollection<BsonDocument>(PlatformCollections.WorkflowSlaRules).CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty);

        public async ValueTask DisposeAsync()
        {
            await _provider.DisposeAsync();
            foreach (var file in _files)
            {
                File.Delete(file);
            }
        }
    }
}

/// <summary>
/// MOD-0023-FU06 DL-2 (AC-8) — the channel guard, by reading the product source: the catalog channel
/// (<c>WorkflowCatalogWrite</c>) is built only by the catalog command (the two commands carry it, the two definition handlers read
/// it), and the flag and the list are assigned only by the handlers that own them. So no controller, request field, or other service can write them.
/// </summary>
public sealed class RestrictedContentChannelGuardTests
{
    private static readonly string[] ChannelFiles =
    [
        "Features/Workflow/Commands/WorkflowCatalogWrite.cs",
        "Features/Workflow/Commands/CreateWorkflowDefinitionCommand.cs",
        "Features/Workflow/Commands/PublishWorkflowDefinitionCommand.cs",
        "Features/Workflow/Operations/EnsureWorkflowTemplatesCommandLine.cs"
    ];

    [Fact(DisplayName = "[MOD-0023-FU06:AC-8] Only the catalog command builds the catalog channel")]
    public void Only_the_catalog_command_builds_the_channel()
    {
        var named = SourceFiles().Where(file => File.ReadAllText(file).Contains("WorkflowCatalogWrite", StringComparison.Ordinal))
            .Select(RelativeToApplication).Order(StringComparer.Ordinal).ToArray();

        Assert.Equal(ChannelFiles.Order(StringComparer.Ordinal).ToArray(), named);

        // Setting it on a command: only the catalog command does (the handlers only read it).
        var set = new Regex(@"\bCatalog\s*=\s*new\b", RegexOptions.CultureInvariant);
        Assert.Equal(
            ["Features/Workflow/Operations/EnsureWorkflowTemplatesCommandLine.cs"],
            SourceFiles().Where(file => set.IsMatch(File.ReadAllText(file))).Select(RelativeToApplication).ToArray());

        // The API project (controllers) is not even in a position to name it: the type and the command property are internal.
        var api = Path.Combine(RepoPaths.Services(), "Diten.Platform", "src", "Diten.Platform.API");
        Assert.DoesNotContain(
            Directory.EnumerateFiles(api, "*.cs", SearchOption.AllDirectories).Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")),
            file => File.ReadAllText(file).Contains("WorkflowCatalogWrite", StringComparison.Ordinal));
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-8] The flag is assigned only where a definition is created and the version's list only where a version is published")]
    public void The_flag_and_the_list_are_assigned_only_by_their_own_handlers()
    {
        var flag = new Regex(@"\bRestrictedContent\s*=(?![=>])(?!\s*(?:null|false)\s*[,)])", RegexOptions.CultureInvariant);
        var list = new Regex(@"\bReasonCodes\s*=(?![=>])(?!\s*(?:null|false)\s*[,)])", RegexOptions.CultureInvariant);
        var sources = SourceFiles().Select(file => (Path: RelativeToApplication(file), Text: File.ReadAllText(file))).ToList();

        Assert.Equal(
            ["Features/Workflow/Handlers/CommandHandlers/CreateWorkflowDefinitionHandler.cs"],
            sources.Where(s => flag.IsMatch(s.Text)).Select(s => s.Path).ToArray());
        Assert.Equal(
            ["Features/Workflow/Handlers/CommandHandlers/PublishWorkflowDefinitionHandler.cs"],
            sources.Where(s => list.IsMatch(s.Text)).Select(s => s.Path).ToArray());
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-8] The flag and the list cannot be set after the record is built (init-only), and no request field is the channel")]
    public void The_flag_and_the_list_are_init_only()
    {
        Assert.True(IsInitOnly(typeof(WorkflowTemplate).GetProperty(nameof(WorkflowTemplate.RestrictedContent))!));
        Assert.True(IsInitOnly(typeof(WorkflowTemplateVersion).GetProperty(nameof(WorkflowTemplateVersion.ReasonCodes))!));
        const System.Reflection.BindingFlags publicInstance = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
        Assert.Null(typeof(CreateWorkflowDefinitionCommand).GetProperty("Catalog", publicInstance));
        Assert.Null(typeof(PublishWorkflowDefinitionCommand).GetProperty("Catalog", publicInstance));
        // ...and it exists (non-public), so the two lines above are not vacuous.
        Assert.NotNull(typeof(CreateWorkflowDefinitionCommand).GetProperty("Catalog", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));
        Assert.NotNull(typeof(PublishWorkflowDefinitionCommand).GetProperty("Catalog", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance));
    }

    private static bool IsInitOnly(System.Reflection.PropertyInfo property) =>
        property.SetMethod!.ReturnParameter.GetRequiredCustomModifiers().Any(m => m.FullName == "System.Runtime.CompilerServices.IsExternalInit");

    private static IEnumerable<string> SourceFiles() =>
        Directory.EnumerateFiles(RepoPaths.ApplicationSource(), "*.cs", SearchOption.AllDirectories)
            .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                           && !file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"));

    private static string RelativeToApplication(string file) =>
        Path.GetRelativePath(RepoPaths.ApplicationSource(), file).Replace(Path.DirectorySeparatorChar, '/');
}
