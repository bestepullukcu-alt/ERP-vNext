using System.Reflection;
using Diten.MdmService.Api.Controllers;
using Diten.MdmService.Api.ModuleRegistration;
using Diten.MdmService.Infrastructure.Authorization;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;

namespace Diten.MdmService.Application.Tests.ModuleRegistration;

/// <summary>
/// MOD-0049-FU01 §14 / AC-10 — Business Partner master as its own self-registered module: exactly six keys, all
/// <c>mdm.business-partners.*</c>, each one a key a controller action enforces; no <c>assign-role</c> (C-5), no delete.
/// </summary>
public sealed class BusinessPartnerMasterManifestProviderTests
{
    private static readonly Diten.BuildingBlocks.ModuleRegistration.Abstractions.ModuleManifestDocument Manifest =
        new BusinessPartnerMasterManifestProvider().GetManifest();

    private static readonly string[] SixKeys =
    [
        "mdm.business-partners.activate", "mdm.business-partners.create", "mdm.business-partners.deactivate",
        "mdm.business-partners.export", "mdm.business-partners.read", "mdm.business-partners.update"
    ];

    [Fact]
    public void Declares_its_own_tenant_assignable_module_with_the_business_partners_page_in_navigation()
    {
        Assert.Equal("business-partner-master", Manifest.ModuleCode);
        Assert.Equal("BusinessPartnerMaster", Manifest.ModuleName);
        Assert.Equal("MASTER-DATA-MANAGEMENT", Manifest.Domain);
        Assert.Equal("DitenMdmService", Manifest.Service);
        Assert.True(Manifest.IsTenantAssignable);
        Assert.False(Manifest.IsBaseline);

        var page = Assert.Single(Manifest.Pages);
        Assert.Equal("BUSINESSPARTNERS", page.PageCode);
        Assert.Equal("/MasterData/BusinessPartners", page.RoutePath);
        Assert.Equal("mdm.business-partners.read", page.RequiredPermission);
        Assert.True(page.IsNavigationVisible);
        Assert.Equal("List", page.PageType);
        Assert.Null(page.PermissionOwnerModuleCode);
    }

    [Fact]
    public void AC10_declares_exactly_the_six_keys_and_every_one_is_a_key_an_action_enforces()
    {
        const string prefix = "Permission:";
        var declared = Manifest.Pages
            .SelectMany(page => page.Actions.Select(action => action.PermissionKey).Append(page.RequiredPermission))
            .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var enforced = typeof(BusinessPartnersController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.GetCustomAttributes<HttpMethodAttribute>().Any())
            .SelectMany(method => method.GetCustomAttributes<HasPermissionAttribute>())
            .Select(attribute => attribute.Policy![prefix.Length..])
            .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();

        Assert.Equal(SixKeys, declared);
        Assert.Equal(SixKeys, enforced);
        Assert.All(declared, key => Assert.StartsWith("mdm.business-partners.", key, StringComparison.Ordinal));
        Assert.DoesNotContain("mdm.business-partners.assign-role", declared);
        Assert.DoesNotContain(declared, key => key.EndsWith(".delete", StringComparison.Ordinal));
        // The constants are the declared keys.
        Assert.Equal(SixKeys, new[]
        {
            BusinessPartnerMasterManifestProvider.Activate, BusinessPartnerMasterManifestProvider.Create,
            BusinessPartnerMasterManifestProvider.Deactivate, BusinessPartnerMasterManifestProvider.Export,
            BusinessPartnerMasterManifestProvider.Read, BusinessPartnerMasterManifestProvider.Update
        });
    }

    [Fact]
    public void Declares_the_six_actions_of_the_pack_and_no_role_or_delete_action()
    {
        var actions = Assert.Single(Manifest.Pages).Actions.ToDictionary(action => action.ActionCode);
        Assert.Equal(["ACTIVATE", "ADD_NEW", "DEACTIVATE", "EDIT", "EXPORT", "VIEW_DETAILS"], actions.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("mdm.business-partners.create", actions["ADD_NEW"].PermissionKey);
        Assert.Equal("mdm.business-partners.export", actions["EXPORT"].PermissionKey);
        Assert.Equal("mdm.business-partners.read", actions["VIEW_DETAILS"].PermissionKey);
        Assert.Equal("mdm.business-partners.update", actions["EDIT"].PermissionKey);
        Assert.Equal("mdm.business-partners.deactivate", actions["DEACTIVATE"].PermissionKey);
        Assert.Equal("mdm.business-partners.activate", actions["ACTIVATE"].PermissionKey);
        Assert.True(actions["DEACTIVATE"].IsDangerous);
        Assert.True(actions["ADD_NEW"].IsToolbarAction);
        Assert.True(actions["EDIT"].IsRowAction);
    }

    [Fact]
    public void No_other_mdm_manifest_declares_a_business_partner_key_and_the_sort_order_is_free()
    {
        var others = typeof(BusinessPartnerMasterManifestProvider).Assembly.GetTypes()
            .Where(type => typeof(IModuleManifestProvider).IsAssignableFrom(type) && type is { IsClass: true, IsAbstract: false }
                           && type != typeof(BusinessPartnerMasterManifestProvider))
            .Select(type => ((IModuleManifestProvider)Activator.CreateInstance(type)!).GetManifest())
            .ToList();
        Assert.True(others.Count >= 3, "the scan found no other manifest — it is blind");
        Assert.All(others, manifest =>
        {
            Assert.NotEqual(Manifest.ModuleCode, manifest.ModuleCode);
            Assert.NotEqual(Manifest.SortOrder, manifest.SortOrder);
            Assert.DoesNotContain(
                manifest.Pages.SelectMany(page => page.Actions.Select(action => action.PermissionKey).Append(page.RequiredPermission)),
                key => key.StartsWith("mdm.business-partners.", StringComparison.Ordinal));
        });
    }
}
