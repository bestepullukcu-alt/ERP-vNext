using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.Platform.Application.Contracts;

namespace Diten.Platform.Application.Features.HumanCapital.SelfRegistration;

/// <summary>
/// MOD-0251 Employee Master — the DitenHcmService employee-master module self-registration manifest (nav wiring gap #4).
/// <para>A DISTINCT module from <see cref="HumanCapitalManifestProvider"/> (HUMAN-CAPITAL): the employee master is owned
/// by <c>DitenHcmService</c> (port 5060) with its own <c>mod0251.*</c> permission namespace, so it carries its own
/// ModuleCode <c>HCM-EMPLOYEE-MASTER</c> rather than folding into the Human Capital catalog entry. <c>IModuleManifestProvider</c>
/// yields one document per provider, so a separate provider is the only way to register a second ModuleCode.</para>
/// <para>There is one page, the employee list of the Diten.Web <c>Route("HCM/Employees")</c> controller, and it is the only
/// employee link of the sidebar. Its key is <c>read-tenant-wide</c>, which nobody gets automatically: until a person grants
/// it, nobody sees the link. The sidebar looks at this one key; the list itself also asks for <c>search</c>.</para>
/// <para>The keys of the list, the profile and the draft are declared as ACTIONS, so that the entitlement sync still hands
/// them out: a key that leaves the manifest no longer reaches the tenant's Admin role. They are the verbatim ones the
/// DitenHcmService controllers enforce. No page whose address ends in <c>/Create</c> is declared: the menu query would
/// publish it as the module's "add new" address even when it is hidden.</para>
/// </summary>
public sealed class HcmEmployeeMasterManifestProvider : IModuleManifestProvider
{
    // Verbatim key of the AuthService list of explicit-grant-only permissions.
    private const string EmployeeReadTenantWide = "mod0251.employee.read-tenant-wide";
    // Verbatim keys enforced by DitenHcmService (EmployeeDraftsController, EmployeesController).
    private const string EmployeeCreateDraft = "mod0251.employee.create_draft";
    private const string EmployeeView = "mod0251.employee.view";
    private const string EmployeeSearch = "mod0251.employee.search";

    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: "HCM-EMPLOYEE-MASTER",
            ModuleName: "Employee Master",
            DisplayName: "Employee Master",
            Domain: "Human Capital", // SOFT: only seeds on first-register; operator-owned thereafter.
            Service: "DitenHcmService", // SOFT.
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true, // SOFT.
            SortOrder: 75,
            Pages:
            [
                new ModuleManifestPage("EMPLOYEE_MASTER", "Employee Master", "/HCM/Employees", EmployeeReadTenantWide, null, true, "List", 10,
                [
                    new ModuleManifestAction("CREATE_DRAFT", "New Employee Draft", EmployeeCreateDraft, "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("VIEW_PROFILE", "View Employee Profile", EmployeeView, "RowAction", 20, false, false, true),
                    new ModuleManifestAction("SEARCH", "Search Employees", EmployeeSearch, "Toolbar", 30, false, true, false)
                ])
            ],
            Icon: "bx-id-card",
            IsBaseline: false); // HARD: MOD-0251 is a licensed module — tenant entitlement required.
}
