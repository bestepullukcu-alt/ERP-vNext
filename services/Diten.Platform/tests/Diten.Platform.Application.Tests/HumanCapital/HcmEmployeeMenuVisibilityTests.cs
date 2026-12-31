using Diten.Platform.Application.Features.HumanCapital.SelfRegistration;
using Diten.Platform.Application.Features.ModuleCatalog;
using Diten.Platform.Application.Features.ModulePages;
using Diten.Platform.Application.Features.Navigation.Handlers;
using Diten.Platform.Application.Features.Navigation.Queries;
using Diten.Platform.Application.Services;
using Diten.Platform.Common.Catalog;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;
using Moq;
using Xunit;

namespace Diten.Platform.Application.Tests.HumanCapital;

/// <summary>
/// AC-100 — what the real menu query answers for the real registration of the employee module. The query does not look at the
/// permissions of a person, so who sees the link is not measured here: the sidebar's own view decides that.
/// </summary>
public sealed class HcmEmployeeMenuVisibilityTests
{
    private const string SecondModule = "SECOND-MODULE";

    [Fact]
    public async Task T5a_An_entitled_tenant_gets_one_employee_item_with_the_tenant_wide_key_and_no_create_address()
    {
        var tenantId = Guid.NewGuid();
        var manifest = new HcmEmployeeMasterManifestProvider().GetManifest();
        var code = ModuleCatalogCodeNormalizer.Normalize(manifest.ModuleCode);

        var catalog = new Mock<IPlatformCatalogContract>();
        catalog.Setup(x => x.GetAssignableModulesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<AssignableModuleInfo>
        {
            Module(code, manifest.DisplayName, manifest.Domain, manifest.SortOrder),
            Module(SecondModule, "Second Module", "Second Domain", 80)
        });
        // Only this tenant is entitled; any other question is answered with no.
        var access = new Mock<ITenantModuleAccessService>();
        access.Setup(x => x.HasAccessAsync(tenantId, It.IsIn(code, SecondModule), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var pages = new Mock<IModulePageDescriptorRepository>();
        pages.Setup(x => x.GetByModuleAsync(code, It.IsAny<CancellationToken>())).ReturnsAsync(manifest.Pages
            .Select(page => Page(code, page.PageCode, page.RoutePath, page.RequiredPermission, page.IsNavigationVisible, page.SortOrder))
            .ToList());
        pages.Setup(x => x.GetByModuleAsync(SecondModule, It.IsAny<CancellationToken>())).ReturnsAsync(new List<ModulePageDescriptor>
        {
            Page(SecondModule, "SECOND_PAGE", "/SecondModule", "second.page.read", true, 10)
        });

        var domains = new Mock<IModuleDomainRepository>();
        domains.Setup(x => x.GetActiveAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<ModuleDomain>());
        var preferences = new Mock<ITenantNavPreferenceRepository>();
        preferences.Setup(x => x.GetByTenantAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<TenantNavPreference>());
        var domainPreferences = new Mock<ITenantNavDomainPreferenceRepository>();
        domainPreferences.Setup(x => x.GetByTenantAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<TenantNavDomainPreference>());

        var handler = new GetTenantNavigationMenuQueryHandler(
            catalog.Object, access.Object, pages.Object, domains.Object, preferences.Object, domainPreferences.Object, new Mock<ITenantContext>().Object);

        var response = await handler.Handle(new GetTenantNavigationMenuQuery(tenantId), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        var employees = Assert.Single(response.Data!, group => group.ModuleCode == code);
        var item = Assert.Single(employees.Items);
        Assert.Equal(("EMPLOYEE_MASTER", "/HCM/Employees", "mod0251.employee.read-tenant-wide"), (item.PageCode, item.RoutePath, item.RequiredPermission));
        Assert.Null(employees.CreateRoute);
        Assert.Null(employees.CreatePermission);
        // The menu was built at all.
        var second = Assert.Single(response.Data!, group => group.ModuleCode == SecondModule);
        Assert.Equal("/SecondModule", Assert.Single(second.Items).RoutePath);
    }

    private static AssignableModuleInfo Module(string code, string display, string domain, int sort)
        => new(Guid.NewGuid(), code, display, display, "Artificial", domain, "S", "Active", "1.0", false, true, sort, DateTimeOffset.UtcNow, null);

    /// <summary>A page as the registration stores it: under the platform scope, active, with the key normalized.</summary>
    private static ModulePageDescriptor Page(string module, string code, string route, string? permission, bool visible, int sort)
        => new()
        {
            TenantId = Guid.Empty,
            ModuleCode = module,
            PageCode = code,
            DisplayName = code,
            RoutePath = route,
            RequiredPermission = ModulePageDescriptorNormalizer.NormalizeOptionalPermission(permission),
            IsNavigationVisible = visible,
            Status = ModulePageStatus.Active,
            SortOrder = sort
        };
}
