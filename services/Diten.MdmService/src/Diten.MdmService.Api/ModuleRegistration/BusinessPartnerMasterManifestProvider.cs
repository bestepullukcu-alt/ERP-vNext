using Diten.BuildingBlocks.ModuleRegistration.Abstractions;

namespace Diten.MdmService.Api.ModuleRegistration;

/// <summary>
/// MOD-0049-FU01 §14 — Business Partner master as its OWN module (<c>business-partner-master</c>): a tenant whose plan
/// includes it gets these keys through the plan entitlement sync (Admin = all, Viewer = read), a tenant without it gets
/// none. Exactly six keys, all <c>mdm.business-partners.*</c>, each the verbatim key a BusinessPartnersController action
/// enforces. There is no <c>assign-role</c> key and no ASSIGN_ROLE action in v1 (C-5), and no delete.
/// </summary>
public sealed class BusinessPartnerMasterManifestProvider : IModuleManifestProvider
{
    public const string ModuleCode = "business-partner-master";

    public const string Read = "mdm.business-partners.read";
    public const string Create = "mdm.business-partners.create";
    public const string Update = "mdm.business-partners.update";
    public const string Deactivate = "mdm.business-partners.deactivate";
    public const string Activate = "mdm.business-partners.activate";
    public const string Export = "mdm.business-partners.export";

    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: ModuleCode,
            ModuleName: "BusinessPartnerMaster",
            DisplayName: "Business Partner Master",
            Domain: "MASTER-DATA-MANAGEMENT",
            Service: "DitenMdmService",
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true,
            // INT-MAIN-SYNC-01 (2026-11-23): 336 is main's Bank Master (MOD-0289, merged first); the pack measures the slot at
            // slice time (after Brand 335), so the business partner takes the next free one.
            SortOrder: 337,
            Pages:
            [
                new ModuleManifestPage(
                    PageCode: "BUSINESSPARTNERS",
                    DisplayName: "Business Partners",
                    RoutePath: "/MasterData/BusinessPartners",
                    RequiredPermission: Read,
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 5,
                    Actions:
                    [
                        new ModuleManifestAction("ADD_NEW", "Add New", Create, "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("EXPORT", "Export", Export, "Toolbar", 15, IsDangerous: false, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("VIEW_DETAILS", "View Details", Read, "RowAction", 20, IsDangerous: false, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("EDIT", "Edit", Update, "RowAction", 30, IsDangerous: false, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("DEACTIVATE", "Deactivate", Deactivate, "RowAction", 40, IsDangerous: true, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("ACTIVATE", "Activate", Activate, "RowAction", 50, IsDangerous: false, IsToolbarAction: false, IsRowAction: true)
                    ])
            ],
            Icon: "bx-group",
            IsBaseline: false);
}
