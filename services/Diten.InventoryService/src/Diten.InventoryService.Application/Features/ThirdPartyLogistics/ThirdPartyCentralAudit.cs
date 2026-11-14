using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common;

namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics;

/// <summary>
/// BL-501 — what every MOD-0179 write command tells Platform's central audit log (pack §8.12, §21; path b). Category is the service's
/// <see cref="InventoryCentralAudit.Category"/>; the source module is the manifest's module code. The record names the entity and carries
/// no body — the reason of a suspension / activation / close / open lives on the record itself (<c>StatusReason</c>); no secret, signature,
/// raw content or personal data can reach it.
/// </summary>
public static class ThirdPartyCentralAudit
{
    /// <summary>= <c>ThirdPartyLogisticsManifestProvider.ModuleCode</c> (pack §14).</summary>
    public const string Module = "THIRD-PARTY-LOGISTICS";

    public const string Create = "Create";
    public const string Update = "Update";
    public const string LifecycleTransition = "LifecycleTransition";

    public const string Partner = "ThirdPartyPartner";
    public const string Channel = "ThirdPartyChannel";
    public const string Mapping = "ThirdPartyMapping";

    public static CentralAuditMetadata For(string operation, string entityType) => new(InventoryCentralAudit.Category, operation, entityType, Module);
}
