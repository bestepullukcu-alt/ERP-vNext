using System.Net;
using System.Reflection;
using Diten.Platform.API.AgentWorkItems;
using Diten.Platform.API.Controllers;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.AgentWorkItems;

/// <summary>
/// MOD-0024-FU04 §10 — who gets through the door of <c>api/v1/agent-work-items</c>. AC-1, AC-2, AC-3, AC-4, AC-33, AC-35,
/// AC-68. Every refusal is measured on EVERY endpoint of the controller, and with it that nothing was sent to the mediator.
/// </summary>
public sealed class AgentWorkItemsGateTests(ReplicaSetClassFixture fixture) : IClassFixture<ReplicaSetClassFixture>
{
    private const string DatabaseName = "agent_work_items_gate";

    private Task<AgentWorkItemsHost> StartAsync(AgentWorkItemsSettings? settings = null)
        => AgentWorkItemsHost.StartAsync(fixture.Mongo, DatabaseName, settings);

    /// <summary>Every endpoint answers this, and no query leaves the controller.</summary>
    private static async Task RefusedAsync(
        AgentWorkItemsHost host, string? token, HttpStatusCode status, string? reasonCode, params (string, string)[] headers)
    {
        Assert.NotEmpty(AgentWorkItemsEndpoints.Actions);
        foreach (var action in AgentWorkItemsEndpoints.Actions)
        {
            host.Sent.Clear();
            var answer = await host.SendAsync(
                AgentWorkItemsEndpoints.Method(action), AgentWorkItemsEndpoints.Path(action), token, null, headers);

            Assert.True(status == answer.Status, $"{action.Name}: {answer.Status} {answer.Body}");
            Assert.Equal(reasonCode, answer.ReasonCode);
            Assert.Empty(host.Sent.All);
        }
    }

    /// <summary>The way in is open: what makes a refusal beside it mean something.</summary>
    private static async Task OpenAsync(AgentWorkItemsHost host, string? token = null)
    {
        foreach (var action in AgentWorkItemsEndpoints.Actions)
        {
            var answer = await host.GetAsync(AgentWorkItemsEndpoints.Path(action), token ?? AgentWorkItemsHost.CallerToken);
            Assert.True(
                answer.Status == HttpStatusCode.OK || answer.ReasonCode == "TASK_NOT_FOUND", $"{action.Name}: {answer.Status} {answer.Body}");
        }
    }

    private static string TokenWithoutPermission => AgentWorkItemsHost.Token(AgentWorkItemsHost.Caller, [], AgentWorkItemsHost.Tenant);

    // ---- AC-1 ----

    [Theory]
    [InlineData(null)]
    [InlineData("false")]
    [InlineData("belki")]
    public async Task Closed_is_404_with_and_without_the_permission(string? enabled)
    {
        using var host = await StartAsync(new AgentWorkItemsSettings { Enabled = enabled });

        await RefusedAsync(host, AgentWorkItemsHost.CallerToken, HttpStatusCode.NotFound, null);
        await RefusedAsync(host, TokenWithoutPermission, HttpStatusCode.NotFound, null);
    }

    // ---- AC-2 ----

    public static TheoryData<string, string[]> SettingsThatKeepItClosed() => new()
    {
        { "Production", [AgentWorkItemsHost.Tenant.ToString()] },
        { "Staging", [AgentWorkItemsHost.Tenant.ToString()] },
        { "Prod", [AgentWorkItemsHost.Tenant.ToString()] },
        { "Test", [] },
        { "Test", [AgentWorkItemsHost.Tenant.ToString(), ""] },
        { "Test", [AgentWorkItemsHost.Tenant.ToString(), Guid.Empty.ToString()] },
        { "Test", [AgentWorkItemsHost.Tenant.ToString(), "okunamaz"] }
    };

    [Theory]
    [MemberData(nameof(SettingsThatKeepItClosed))]
    public async Task Switched_on_in_the_wrong_place_stays_closed_and_Platform_starts_with_one_warning(string environment, string[] tenants)
    {
        using var host = await StartAsync(new AgentWorkItemsSettings { Environment = environment, AllowedTenantIds = tenants });

        await RefusedAsync(host, AgentWorkItemsHost.CallerToken, HttpStatusCode.NotFound, null);

        var warning = Assert.Single(host.Logs.All, line => line.Contains("AgentWorkItems is enabled", StringComparison.Ordinal));
        Assert.StartsWith("Warning", warning);
        Assert.DoesNotContain(AgentWorkItemsHost.Tenant.ToString(), warning);
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("Test")]
    public async Task Development_and_Test_are_open_and_write_no_warning(string environment)
    {
        using var host = await StartAsync(new AgentWorkItemsSettings { Environment = environment });

        await OpenAsync(host);
        Assert.DoesNotContain(host.Logs.All, line => line.Contains("AgentWorkItems is enabled", StringComparison.Ordinal));
    }

    [Fact]
    public void The_setting_in_the_repository_is_closed_and_Program_registers_the_gate_once()
    {
        var api = SourceFolder("Diten.Platform.API");
        var settings = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(api, "appsettings.json")))!["AgentWorkItems"]!;

        Assert.False((bool)settings["Enabled"]!);
        Assert.Empty(settings["AllowedTenantIds"]!.AsArray());
        var program = File.ReadAllLines(Path.Combine(api, "Program.cs"));
        Assert.Single(program, line => line.Contains("AgentWorkItemsRegistration.AddAgentWorkItems(builder.Services);", StringComparison.Ordinal));
        Assert.Single(program, line => line.Contains("AgentWorkItemsRateLimit.AddAgentWorkItemsRateLimit(builder.Services);", StringComparison.Ordinal));
    }

    private static string SourceFolder(string project)
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            var candidate = Path.Combine(folder.FullName, "src", project);
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException(project);
    }

    // ---- AC-3 ----

    [Theory]
    [InlineData(true, HttpStatusCode.Unauthorized)]
    [InlineData(false, HttpStatusCode.BadRequest)]
    public async Task A_token_that_is_absent_expired_or_badly_signed_never_gets_in(bool defaultTenant, HttpStatusCode status)
    {
        using var host = await StartAsync(new AgentWorkItemsSettings
        {
            Environment = "Development", DefaultTenant = defaultTenant ? AgentWorkItemsHost.Tenant : null
        });

        foreach (var token in new[]
        {
            null,
            AgentWorkItemsHost.Token(AgentWorkItemsHost.Caller, AgentWorkItemsHost.ReadOnlyKeys, AgentWorkItemsHost.Tenant, expired: true),
            AgentWorkItemsHost.Token(AgentWorkItemsHost.Caller, AgentWorkItemsHost.ReadOnlyKeys, AgentWorkItemsHost.Tenant, badlySigned: true)
        })
        {
            await RefusedAsync(host, token, status, null);
        }

        await OpenAsync(host);
    }

    // ---- AC-4 ----

    [Fact]
    public async Task A_tenant_that_is_only_missing_from_the_list_is_403()
    {
        using var host = await StartAsync();
        await RefusedAsync(
            host, AgentWorkItemsHost.Token(AgentWorkItemsHost.Caller, AgentWorkItemsHost.ReadOnlyKeys, AgentWorkItemsHost.UnlistedTenant),
            HttpStatusCode.Forbidden, AgentWorkItemsGateAttribute.TenantNotAllowed);

        // The same record in the list gets in: the list was the only thing missing.
        using var listed = AgentWorkItemsHost.Start(fixture.Mongo, host.Database, new AgentWorkItemsSettings
        {
            AllowedTenantIds = [AgentWorkItemsHost.UnlistedTenant.ToString()]
        });
        await OpenAsync(listed, AgentWorkItemsHost.Token(
            AgentWorkItemsHost.Caller, AgentWorkItemsHost.ReadOnlyKeys, AgentWorkItemsHost.UnlistedTenant));
    }

    /// <summary>The default tenant is a listed one: a gate that asked the resolved context would let this token in.</summary>
    [Theory]
    [InlineData(true, HttpStatusCode.Forbidden, AgentWorkItemsGateAttribute.TenantNotAllowed)]
    [InlineData(false, HttpStatusCode.BadRequest, null)]
    public async Task A_token_without_a_tenant_is_refused_although_a_default_tenant_stands_in(
        bool defaultTenant, HttpStatusCode status, string? reasonCode)
    {
        using var host = await StartAsync(new AgentWorkItemsSettings
        {
            Environment = "Development", DefaultTenant = defaultTenant ? AgentWorkItemsHost.Tenant : null
        });

        await RefusedAsync(host, AgentWorkItemsHost.Token(AgentWorkItemsHost.Caller, AgentWorkItemsHost.ReadOnlyKeys, null), status, reasonCode);
    }

    [Theory]
    [InlineData("platform_admin")]
    [InlineData("partner_admin")]
    [InlineData(null)]
    public async Task Another_actor_with_an_allowed_tenant_in_the_token_is_403(string? actorType)
    {
        using var host = await StartAsync();
        await RefusedAsync(
            host, AgentWorkItemsHost.Token(AgentWorkItemsHost.Caller, AgentWorkItemsHost.ReadOnlyKeys, AgentWorkItemsHost.Tenant, actorType),
            HttpStatusCode.Forbidden, null);
    }

    // ---- AC-33 ----

    [Theory]
    [InlineData("GERCEK0001", TenantStatus.Active, false)]
    [InlineData("MCPDMO001", TenantStatus.Active, false)]
    [InlineData("MCPDMO00011", TenantStatus.Active, false)]
    [InlineData("XMCPDMO0001", TenantStatus.Active, false)]
    [InlineData("mcpdmo0001", TenantStatus.Active, false)]
    [InlineData("MCPDMO0001\n", TenantStatus.Active, false)]
    [InlineData("MCPDMO٠٠٠١", TenantStatus.Active, false)]
    [InlineData("MCPDMO0009", TenantStatus.Suspended, false)]
    [InlineData("MCPDMO0009", TenantStatus.Provisioning, false)]
    [InlineData("MCPDMO0009", TenantStatus.Active, true)]
    [InlineData(null, TenantStatus.Active, false)]
    public async Task A_listed_tenant_that_is_not_an_active_synthetic_one_is_403(string? code, TenantStatus status, bool deleted)
    {
        using var host = await StartAsync();
        await host.Tenants.DeleteOneAsync(tenant => tenant.Id == AgentWorkItemsHost.Tenant);
        if (code is not null)
        {
            await host.Tenants.InsertOneAsync(AgentWorkItemsHost.TenantRecord(AgentWorkItemsHost.Tenant, code, status, deleted));
        }

        await RefusedAsync(host, AgentWorkItemsHost.CallerToken, HttpStatusCode.Forbidden, AgentWorkItemsGateAttribute.TenantNotAllowed);
    }

    [Fact]
    public async Task A_tenant_record_that_cannot_be_read_is_503()
    {
        using var host = await StartAsync(new AgentWorkItemsSettings { TenantRecordsUnreadable = true });

        await RefusedAsync(
            host, AgentWorkItemsHost.CallerToken, HttpStatusCode.ServiceUnavailable, AgentWorkItemsGateAttribute.TenantLookupUnavailable);
        Assert.DoesNotContain(host.Logs.All, line => line.Contains("gizli", StringComparison.Ordinal));
    }

    // ---- AC-35 ----

    [Fact]
    public void Every_endpoint_has_the_gate_a_signed_in_user_and_its_permission()
    {
        var controller = typeof(AgentWorkItemsController);
        Assert.NotNull(controller.GetCustomAttribute<AgentWorkItemsGateAttribute>());
        Assert.NotEmpty(AgentWorkItemsEndpoints.Actions);

        foreach (var action in AgentWorkItemsEndpoints.Actions)
        {
            Assert.True(
                controller.IsDefined(typeof(AuthorizeAttribute), true) || action.IsDefined(typeof(AuthorizeAttribute), true), action.Name);
            Assert.False(action.IsDefined(typeof(AllowAnonymousAttribute), true), action.Name);
            Assert.Equal(!AgentWorkItemsEndpoints.IsAccess(action), action.IsDefined(typeof(HasPermissionAttribute), true));
            Assert.Equal(AgentWorkItemsEndpoints.IsAccess(action), action.IsDefined(typeof(LoginOnlyAttribute), true));
        }
    }

    // ---- AC-68 ----

    [Theory]
    [InlineData("192.0.2.10")]
    [InlineData("::ffff:192.0.2.10")]
    [InlineData("2001:db8::1")]
    [InlineData(null)]
    public async Task An_address_that_is_not_local_or_not_known_is_403(string? address)
    {
        using var host = await StartAsync();
        host.RemoteAddress = address is null ? null : IPAddress.Parse(address);
        await RefusedAsync(host, AgentWorkItemsHost.CallerToken, HttpStatusCode.Forbidden, AgentWorkItemsGateAttribute.LocalOnly);

        // Closed comes before local: from outside nobody learns that these endpoints exist.
        using var closed = AgentWorkItemsHost.Start(fixture.Mongo, host.Database, new AgentWorkItemsSettings { Enabled = "false" });
        closed.RemoteAddress = host.RemoteAddress;
        await RefusedAsync(closed, AgentWorkItemsHost.CallerToken, HttpStatusCode.NotFound, null);
    }

    [Theory]
    [InlineData("Forwarded", "for=127.0.0.1")]
    [InlineData("X-Forwarded-For", "127.0.0.1")]
    [InlineData("X-Forwarded-For", "unknown")]
    public async Task A_proxy_header_is_403_even_from_a_local_address(string header, string value)
    {
        using var host = await StartAsync();
        await RefusedAsync(
            host, AgentWorkItemsHost.CallerToken, HttpStatusCode.Forbidden, AgentWorkItemsGateAttribute.LocalOnly, (header, value));

        using var closed = AgentWorkItemsHost.Start(fixture.Mongo, host.Database, new AgentWorkItemsSettings { Enabled = "false" });
        await RefusedAsync(closed, AgentWorkItemsHost.CallerToken, HttpStatusCode.NotFound, null, (header, value));
    }

    [Theory]
    [InlineData("127.0.0.1")]
    [InlineData("::1")]
    [InlineData("::ffff:127.0.0.1")]
    public async Task The_three_spellings_of_the_local_address_get_in(string address)
    {
        using var host = await StartAsync();
        host.RemoteAddress = IPAddress.Parse(address);
        await OpenAsync(host);
    }
}
