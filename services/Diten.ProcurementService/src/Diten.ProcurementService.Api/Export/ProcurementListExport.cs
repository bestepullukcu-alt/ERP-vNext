using System.Globalization;
using Diten.BuildingBlocks.ListExport;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using Microsoft.AspNetCore.Mvc;

namespace Diten.ProcurementService.Api.Export;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (the packs' DL-5, sahip kararı V-2; BL-452 "dosya = ekran") — the export answer the six
/// Procurement server-mode lists share. The rows come from the list's OWN server-mode query (same handler, same tenant +
/// company + live-record scope, same 400 rules), asked for every matching row up to the cap; the columns are the list's
/// whitelist (<see cref="ListExportColumnSet{T}"/>), in the caller's order; headers and values in the request culture.
/// Refusals: unknown format 400 <c>EXPORT_FORMAT_INVALID</c>, unknown column 400 <c>EXPORT_COLUMNS_INVALID</c>, more than
/// the cap 413 <c>EXPORT_TOO_LARGE</c> (no truncated file). Error body = the Procurement envelope (<c>errors: [code]</c>).
/// </summary>
internal static class ProcurementListExport
{
    /// <summary>
    /// Test seam for the 413 (packs §17: "sınır, yapı bloğunun sabitini test için düşüren ayarla ölçülür"): a configured
    /// value can only LOWER the building block's 50 000, never raise it.
    /// </summary>
    public const string MaxRowsSetting = "ListExport:MaxRows";

    public static long MaxRows(HttpContext context)
    {
        var configured = context.RequestServices.GetService<IConfiguration>()?[MaxRowsSetting];
        return long.TryParse(configured, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value > 0
            ? Math.Min(value, ListExportContract.MaxRows)
            : ListExportContract.MaxRows;
    }

    public static async Task<IActionResult> FileAsync<TItem>(
        ControllerBase controller,
        string? format,
        string[]? columns,
        ListExportColumnSet<TItem> columnSet,
        string screen,
        Func<CultureInfo, string> sheetTitle,
        Func<long, Task<Response<ServerListPage<TItem>>>> readAll)
    {
        if (!ListExportContract.TryParseFormat(format, out var fileFormat))
            return Refuse(controller, StatusCodes.Status400BadRequest, ListExportContract.FormatInvalidCode);
        if (!columnSet.TryResolve(columns, out var exportColumns, out _))
            return Refuse(controller, StatusCodes.Status400BadRequest, ListExportContract.ColumnsInvalidCode);

        var cap = MaxRows(controller.HttpContext);
        var response = await readAll(cap);
        if (!response.IsSuccessful || response.Data is null)
            return controller.StatusCode(response.StatusCode, response);

        var matched = Math.Max(response.Data.FilteredTotal, response.Data.Items.Count);
        if (matched > cap)
            return Refuse(controller, StatusCodes.Status413PayloadTooLarge, ListExportContract.TooLargeCode);

        var culture = ListExportContract.ResolveCulture(controller.Request.Headers.AcceptLanguage.ToString());
        var content = ListExportWriter.Write(fileFormat, exportColumns, response.Data.Items, culture, sheetTitle(culture));
        return controller.File(content, ListExportContract.ContentType(fileFormat),
            ListExportContract.FileName(screen, DateTimeOffset.UtcNow, fileFormat));
    }

    private static IActionResult Refuse(ControllerBase controller, int status, string code) =>
        controller.StatusCode(status, Response<object>.Fail(code, status));
}
