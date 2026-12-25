using System.Globalization;
using System.Resources;
using Diten.BuildingBlocks.ListExport;
using Diten.ProcurementService.Application.Features.Contract;

namespace Diten.ProcurementService.Api.Export;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0144 DL-5, AC-C5) — the contract list export's columns, in the screen's order: <c>contractId</c>, <c>supplierId</c>, <c>title</c>, <c>status</c>, <c>effectiveFrom</c>. No clause texts, deviations or evidence references. Headers and statuses are the screen's words, in
/// the request culture (Resources/ContractExport.*.resx, seven tenant languages).
/// </summary>
internal static class ContractExportColumns
{
    public const string Screen = "contracts";

    private static readonly ResourceManager Text = new("Diten.ProcurementService.Api.Resources.ContractExport", typeof(ContractExportColumns).Assembly);

    public static string Label(string key, CultureInfo culture) => Text.GetString(key, culture) ?? key;

    public static readonly ListExportColumnSet<ContractDto> Set = new(
    [
        new("contractId", c => Label("ContractId", c), (x, _) => x.ContractId),
        new("supplierId", c => Label("SupplierId", c), (x, _) => x.SupplierId),
        new("title", c => Label("ContractTitle", c), (x, _) => x.Title),
        new("status", c => Label("Status", c), (x, c) => Text.GetString("Status" + x.Status, c) ?? x.Status.ToString()),
        new("effectiveFrom", c => Label("EffectiveFrom", c), (x, _) => x.EffectiveFrom)
    ]);
}
