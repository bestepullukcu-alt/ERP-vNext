using System.Reflection;
using System.Text.RegularExpressions;
using Diten.MdmService.Api.Controllers;
using Diten.MdmService.Application.Features.BusinessPartner;
using Diten.MdmService.Application.Features.BusinessPartner.Commands;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Infrastructure.Authorization;
using Diten.MdmService.Persistence.Configurations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;

namespace Diten.MdmService.Application.Tests.BusinessPartners;

/// <summary>
/// MOD-0049-FU01 — the contract measured against the production DTOs (AC-1) and the shape rules no request can test:
/// no delete, no role endpoint, permission on every action and never on the class, an append-only history store,
/// a list item without personal fields (AC-6, AC-7, AC-10, AC-12).
/// </summary>
public sealed class BusinessPartnerContractAndArchitectureTests
{
    private const string Draft = "docs/analysis/contracts/drafts/business-partner-read-v1.0-proposal.md";
    private const string Frozen = "docs/analysis/contracts/business-partner-read.md";

    // ── AC-1 — BUSINESS-PARTNER-READ: the field tables are the DTOs, closed both ways ─────────────────────────────

    [Theory]
    [InlineData("## 3. BusinessPartnerListItem", typeof(BusinessPartnerListItemDto))]
    [InlineData("## 4. BusinessPartnerDetail", typeof(BusinessPartnerDetailDto))]
    public void AC01_the_contracts_field_table_is_exactly_the_production_dto(string heading, Type dto)
    {
        var contract = ContractFields(heading);
        var produced = dto.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(property => char.ToLowerInvariant(property.Name[0]) + property.Name[1..])
            .Order(StringComparer.Ordinal).ToArray();

        Assert.True(contract.Length >= 12, $"the table under '{heading}' was not read ({contract.Length} fields)");
        Assert.Equal(contract, produced);
    }

    [Fact]
    public void AC01_the_contract_names_both_operations_the_consumer_rules_and_the_seven_fixtures()
    {
        var text = File.ReadAllText(ContractPath());
        Assert.Contains("contract       : BUSINESS-PARTNER-READ", text, StringComparison.Ordinal);
        Assert.Contains("version        : 1.0.0", text, StringComparison.Ordinal);
        Assert.Contains("`GET /api/mdm/business-partners`", text, StringComparison.Ordinal);
        Assert.Contains("`GET /api/mdm/business-partners/{id}`", text, StringComparison.Ordinal);
        Assert.Contains("mdm.business-partners.read", text, StringComparison.Ordinal);
        Assert.Contains("Tüketici kuralları", text, StringComparison.Ordinal);
        for (var fixture = 1; fixture <= 7; fixture++)
            Assert.Contains($"**F-{fixture} ", text, StringComparison.Ordinal);
        // The codes the contract promises are the codes the service has.
        foreach (Match code in Regex.Matches(text, @"`(MDM_BP_[A-Z_]+)`"))
            Assert.True(BusinessPartnerErrorCodes.IsKnown(code.Groups[1].Value), code.Groups[1].Value);
    }

    [Fact]
    public void AC01_the_list_parameters_of_the_contract_are_the_list_querys_properties()
    {
        var parameters = ContractFields("### 2.1 listBusinessPartners");
        var bound = typeof(Features.BusinessPartner.Queries.GetBusinessPartnerListQuery)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(property => char.ToLowerInvariant(property.Name[0]) + property.Name[1..])
            .Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(parameters, bound);
    }

    private static string[] ContractFields(string heading)
    {
        var lines = File.ReadAllLines(ContractPath());
        var start = Array.FindIndex(lines, line => line.StartsWith(heading, StringComparison.Ordinal));
        Assert.True(start >= 0, $"heading '{heading}' not found in the contract");
        return lines.Skip(start + 1)
            .TakeWhile(line => !line.StartsWith("## ", StringComparison.Ordinal) && !line.StartsWith("### ", StringComparison.Ordinal))
            .Select(line => Regex.Match(line, @"^\| `(\w+)` \|"))
            .Where(match => match.Success)
            .Select(match => match.Groups[1].Value)
            .Order(StringComparer.Ordinal).ToArray();
    }

    // The draft until CT freezes it; the frozen file from then on (the draft may be removed at the freeze).
    private static string ContractPath()
    {
        var root = RepoRoot();
        var frozen = Path.Combine(root, Frozen.Replace('/', Path.DirectorySeparatorChar));
        return File.Exists(frozen) ? frozen : Path.Combine(root, Draft.Replace('/', Path.DirectorySeparatorChar));
    }

    private static string RepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "AGENTS.md"))) directory = directory.Parent;
        Assert.NotNull(directory);
        return directory!.FullName;
    }

    // ── AC-12 — the list item cannot carry a personal field ─────────────────────────────────────────────────────

    [Fact]
    public void AC12_the_list_item_has_no_contact_address_line_postal_code_or_clear_tax_number()
    {
        var names = typeof(BusinessPartnerListItemDto).GetProperties().Select(x => x.Name).ToArray();
        Assert.Equal(
            ["City", "Code", "CountryCode", "DisplayName", "Id", "LegalName", "Roles", "ShortName", "Status", "TaxNumberMasked",
                "UpdatedAt", "Version"],
            names.Order(StringComparer.Ordinal));
        foreach (var forbidden in new[] { "TaxNumber", "Contacts", "Address", "AddressLine", "PostalCode", "District" })
            Assert.DoesNotContain(forbidden, names);
    }

    // ── AC-10 — permission on every action, with its exact key; none on the class ───────────────────────────────

    private static readonly (string Method, string Template, string Permission)[] Endpoints =
    [
        ("GET", "", "mdm.business-partners.read"),
        ("GET", "{id:guid}", "mdm.business-partners.read"),
        ("GET", "{id:guid}/history", "mdm.business-partners.read"),
        ("GET", "export", "mdm.business-partners.export"),
        ("POST", "", "mdm.business-partners.create"),
        ("PUT", "{id:guid}", "mdm.business-partners.update"),
        ("POST", "{id:guid}/deactivate", "mdm.business-partners.deactivate"),
        ("POST", "{id:guid}/activate", "mdm.business-partners.activate")
    ];

    private static IEnumerable<MethodInfo> Actions =>
        typeof(BusinessPartnersController).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.GetCustomAttributes<HttpMethodAttribute>().Any());

    [Fact]
    public void AC10_the_controller_has_exactly_the_eight_endpoints_each_with_its_own_permission_key()
    {
        var actual = Actions
            .Select(method =>
            {
                var http = Assert.Single(method.GetCustomAttributes<HttpMethodAttribute>());
                var permission = Assert.Single(method.GetCustomAttributes<HasPermissionAttribute>());
                return (Method: Assert.Single(http.HttpMethods), Template: http.Template ?? "", Permission: permission.Policy!["Permission:".Length..]);
            })
            .OrderBy(x => x.Method).ThenBy(x => x.Template).ToArray();

        Assert.Equal(Endpoints.OrderBy(x => x.Method).ThenBy(x => x.Template).ToArray(), actual);
    }

    [Fact]
    public void AC10_the_class_carries_authorize_and_its_route_but_no_permission()
    {
        var controller = typeof(BusinessPartnersController);
        Assert.Empty(controller.GetCustomAttributes<HasPermissionAttribute>());
        // [Authorize] on the class is the plain one: no policy that could stand in for a per-action permission.
        var authorize = Assert.Single(controller.GetCustomAttributes<AuthorizeAttribute>());
        Assert.Null(authorize.Policy);
        Assert.Equal("api/mdm/business-partners", Assert.Single(controller.GetCustomAttributes<RouteAttribute>()).Template);
        Assert.NotNull(controller.GetCustomAttribute<ApiControllerAttribute>());
        Assert.All(Actions, action => Assert.Empty(action.GetCustomAttributes<AllowAnonymousAttribute>()));
    }

    // ── AC-6 / AC-7 — no delete and no role endpoint or command, anywhere ───────────────────────────────────────

    [Fact]
    public void AC06_there_is_no_delete_action_command_or_store_member()
    {
        Assert.DoesNotContain(Actions, action => action.GetCustomAttributes<HttpDeleteAttribute>().Any());
        Assert.DoesNotContain(Actions, action => action.Name.Contains("Delete", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(FeatureTypes(), type => type.Name.StartsWith("Delete", StringComparison.Ordinal)
                                                      || type.Name.StartsWith("BulkDelete", StringComparison.Ordinal));
        Assert.DoesNotContain(typeof(IBusinessPartnerRepository).GetMethods(), IsMutationOfTheForbiddenKind);
        // The store is not the generic repository either (that one has DeleteAsync and a whole-document UpdateAsync).
        Assert.DoesNotContain(typeof(IBusinessPartnerRepository).GetInterfaces(), type => type.IsGenericType);
    }

    [Fact]
    public void AC07_there_is_no_role_endpoint_and_no_assign_or_remove_role_command()
    {
        Assert.DoesNotContain(Actions, action =>
            (action.GetCustomAttributes<HttpMethodAttribute>().Single().Template ?? "").Contains("role", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(FeatureTypes(), type => Regex.IsMatch(type.Name, "^(Assign|Remove).*Role"));
        // The update shape has no Roles; only the create shape does (F-7).
        Assert.Null(typeof(BusinessPartnerWriteRequest).GetProperty("Roles", BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly));
        Assert.NotNull(typeof(CreateBusinessPartnerRequest).GetProperty("Roles"));
        Assert.Equal(typeof(BusinessPartnerWriteRequest), typeof(UpdateBusinessPartnerCommand).GetProperty("Request")!.PropertyType);
        foreach (var forbidden in new[] { "TenantId", "Code", "Status", "Version" })
        {
            Assert.Null(typeof(BusinessPartnerWriteRequest).GetProperty(forbidden));
            Assert.Null(typeof(CreateBusinessPartnerRequest).GetProperty(forbidden));
        }
    }

    [Fact]
    public void AC06_the_feature_has_exactly_four_commands_and_four_queries()
    {
        var requests = FeatureTypes().Where(type => type.GetInterfaces().Any(x =>
            x.IsGenericType && x.GetGenericTypeDefinition() == typeof(MediatR.IRequest<>))).Select(type => type.Name).Order().ToArray();
        Assert.Equal(
        [
            "ActivateBusinessPartnerCommand", "CreateBusinessPartnerCommand", "DeactivateBusinessPartnerCommand",
            "GetBusinessPartnerByIdQuery", "GetBusinessPartnerExportQuery", "GetBusinessPartnerHistoryQuery",
            "GetBusinessPartnerListQuery", "UpdateBusinessPartnerCommand"
        ], requests);
    }

    [Fact]
    public void The_history_store_can_only_append_and_read()
    {
        var members = typeof(IBusinessPartnerHistoryRepository).GetMethods().Select(x => x.Name).Order().ToArray();
        Assert.Equal(["AppendAsync", "GetByBusinessPartnerAsync"], members);
        Assert.Empty(typeof(IBusinessPartnerHistoryRepository).GetInterfaces());
        // The production implementation adds nothing that changes or removes an entry.
        var implementation = typeof(Persistence.Repositories.BusinessPartnerHistoryRepository)
            .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
        Assert.DoesNotContain(implementation, IsMutationOfTheForbiddenKind);
    }

    [Fact]
    public void The_partner_documents_are_on_the_rollback_safe_class_map_registry()
    {
        var covered = MdmDocumentClassMaps.CoveredTypes.Select(type => type.Name).ToHashSet();
        foreach (var type in new[]
                 {
                     "BusinessPartner", "BusinessPartnerAddress", "BusinessPartnerContact", "BusinessPartnerRoleAssignment",
                     "BusinessPartnerHistoryEntry"
                 })
            Assert.Contains(type, covered);
    }

    private static bool IsMutationOfTheForbiddenKind(MethodInfo method)
        => Regex.IsMatch(method.Name, "^(Update|Delete|Remove|Replace|Clear|Purge|Set)") && method.DeclaringType != typeof(IBusinessPartnerRepository)
           || Regex.IsMatch(method.Name, "^(Delete|Remove|Replace|Purge)");

    private static Type[] FeatureTypes() => typeof(BusinessPartnerErrorCodes).Assembly.GetTypes()
        .Where(type => type.Namespace is { } ns && ns.StartsWith("Diten.MdmService.Application.Features.BusinessPartner", StringComparison.Ordinal))
        .ToArray();
}
