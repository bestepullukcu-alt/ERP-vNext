using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.SupplyChainService.Infrastructure.Features.SupplierPortal;

namespace Diten.SupplyChainService.Api.ModuleRegistration;

/// <summary>
/// MOD-0148 Supplier Portal, step P4 (pack §0.0 "DC-03 consumer rules" P4, §14; WP-0148-P4). A page-less manifest whose
/// only job is to carry the portal's two permission keys into the Auth catalog before MOD-0360-FU01 DL-2 measures them.
/// Exception to module-self-registration-standard §2d, accepted by the module owner (pack §0.0 P4, review F-4): the keys
/// are defined in §14 and enforced from DL-1 on; during P4 no controller enforces them. Auth keeps both keys out of its
/// automatic grant paths first (P1, ExplicitGrantOnlyPermissions). Both keys are scoped Tenant, and that must be right on
/// the first push: once in the catalog Auth never deletes a key and never lowers its scope.
/// The keys are read from <see cref="SupplierPortalPermissions"/> only, so the manifest cannot drift from the constants.
/// </summary>
public sealed class SupplierPortalManifestProvider : IModuleManifestProvider
{
    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: "supplier-portal",
            ModuleName: "SupplierPortal",
            DisplayName: "Supplier Portal",
            Domain: "SupplyChainExecution",
            Service: "DitenSupplyChainService",
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true,
            SortOrder: 460,
            Pages: [],
            Icon: "bx-store",
            IsBaseline: false,
            ApiPermissions:
            [
                new ModuleManifestPermission(SupplierPortalPermissions.Read, "Read supplier portal", Scope: "Tenant"),
                new ModuleManifestPermission(SupplierPortalPermissions.Submit, "Submit on supplier portal", Scope: "Tenant")
            ]);
}
