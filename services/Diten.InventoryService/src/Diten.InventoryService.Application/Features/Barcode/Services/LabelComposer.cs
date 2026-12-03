using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Application.Features.LabelPrints;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using Diten.InventoryService.Domain.Warehouse.Enums;

namespace Diten.InventoryService.Application.Features.Barcode.Services;

/// <summary>A print request resolved: the template as read, the sources as expanded and the shelves to label (by code), and the label count.</summary>
public sealed record ComposedLabels(LabelTemplate Template, IReadOnlyList<LabelPrintSource> Sources, IReadOnlyList<LabelShelf> Shelves, int LabelCount);

/// <summary>
/// What the preview and the print share (pack §8.9; CT F-3, F-5): the template (ACTIVE, of the requested kind), the kind printable in this slice
/// (the shelf label only — <c>LotCase</c> / <c>Sscc</c> are DL-5), the sources expanded to the company's labelable shelves (one by one or
/// every shelf below a node; ≤ 500 labels with the copies) and the label faces: the barcode is the bin code exactly as LOCATION stores it
/// (what a scan finds), the lines are the template's fields in its order, the role in the label's language. Read only — nothing is written.
/// Every refusal is 422 <c>LABEL_SOURCE_INVALID</c> with <c>details.reason</c>.
/// </summary>
public sealed class LabelComposer
{
    public const string ReasonTypeNotInThisSlice = "TypeNotInThisSlice";
    public const string ReasonTemplateNotFound = "TemplateNotFound";
    public const string ReasonTemplateInactive = "TemplateInactive";
    public const string ReasonTemplateTypeMismatch = "TemplateTypeMismatch";
    public const string ReasonLocationNotFound = "LocationNotFound";
    public const string ReasonNotALabelableBin = "NotALabelableBin";
    public const string ReasonNoBinsBelow = "NoBinsBelow";
    public const string ReasonTooManyLabels = "TooManyLabels";
    public const string ReasonNotCode128 = "NotCode128";
    public const string ReasonReprintOfNotFound = "ReprintOfNotFound";
    public const string ReasonReprintOfOtherType = "ReprintOfOtherType";

    private readonly IBarcodeRepository _repository;
    private readonly ILabelSourceReader _sources;
    private readonly BarcodeSupport _support;

    public LabelComposer(IBarcodeRepository repository, ILabelSourceReader sources, BarcodeSupport support)
    {
        _repository = repository;
        _sources = sources;
        _support = support;
    }

    /// <summary>422 <c>LABEL_SOURCE_INVALID</c> with the reason (and what it is about).</summary>
    public Response<T> Refuse<T>(string reason, Guid? about = null)
    {
        var details = new Dictionary<string, object?> { ["reason"] = reason };
        if (about is { } id) details["id"] = id.ToString("D");
        return _support.Fail<T>(BarcodeErrorCodes.LabelSourceInvalid, 422, details);
    }

    public async Task<(ComposedLabels? Labels, Response<T>? Refusal)> ComposeAsync<T>(LabelType type, Guid templateId, IReadOnlyList<LabelSourceInput> sources,
        int copies, CancellationToken ct)
    {
        if (!LabelRules.PrintableInThisSlice(type)) return (null, Refuse<T>(ReasonTypeNotInThisSlice));

        var template = await _repository.FindLabelTemplateAsync(templateId, ct);
        if (template is null) return (null, Refuse<T>(ReasonTemplateNotFound, templateId));
        if (template.Status != LabelTemplateStatus.Active) return (null, Refuse<T>(ReasonTemplateInactive, templateId));
        if (template.LabelType != type) return (null, Refuse<T>(ReasonTemplateTypeMismatch, templateId));

        // the shelves, in the order of the sources, each once; the limit is checked as the set grows (one more than allowed is enough to refuse)
        var limit = LabelRules.MaxLabels / copies;
        var shelfIds = new List<Guid>();
        var seen = new HashSet<Guid>();
        var resolved = new List<LabelPrintSource>();
        foreach (var source in sources)
        {
            var scope = source.Scope is null ? LabelSourceScope.Single : Enum.Parse<LabelSourceScope>(source.Scope);
            var node = await _sources.NodeAsync(source.LocationId!.Value, ct);
            if (node is null) return (null, Refuse<T>(ReasonLocationNotFound, source.LocationId));

            List<Guid> found;
            if (scope == LabelSourceScope.Single)
            {
                if (!node.Labelable) return (null, Refuse<T>(ReasonNotALabelableBin, node.Id));
                found = [node.Id];
            }
            else
            {
                found = (await _sources.LabelableBelowAsync(node.Id, limit + 1, ct)).ToList();
                if (node.Labelable) found.Insert(0, node.Id);
                if (found.Count == 0) return (null, Refuse<T>(ReasonNoBinsBelow, node.Id));
            }

            foreach (var id in found.Where(seen.Add)) shelfIds.Add(id);
            if (shelfIds.Count > limit) return (null, Refuse<T>(ReasonTooManyLabels));
            resolved.Add(new LabelPrintSource { LocationId = node.Id, LocationCode = node.Code, Scope = scope, BinCount = found.Count });
        }

        var shelves = await _sources.ShelvesAsync(shelfIds, ct);
        var missing = shelfIds.FirstOrDefault(id => shelves.All(s => s.Id != id));
        if (missing != Guid.Empty) return (null, Refuse<T>(ReasonLocationNotFound, missing)); // changed between the two reads
        var unprintable = shelves.FirstOrDefault(s => !LabelRules.IsCode128Text(s.Code));
        if (unprintable is not null) return (null, Refuse<T>(ReasonNotCode128, unprintable.Id));

        return (new ComposedLabels(template, resolved, shelves, (int)LabelRules.LabelCount(shelves.Count, copies)), null);
    }

    /// <summary>The faces of the shelves in <paramref name="language"/>: the bin code as the barcode, the template's fields as the lines.</summary>
    public static IReadOnlyList<LabelFace> Faces(LabelTemplate template, IReadOnlyList<LabelShelf> shelves, string language)
        => shelves.Select(shelf => new LabelFace(shelf.Code, Lines(template, shelf, language).Select(l => new LabelLine(l.Field, l.Value)).ToList())).ToList();

    /// <summary>One shelf's lines with their captions; a field with no value (a shelf without a role) is not printed.</summary>
    public static IReadOnlyList<LabelPreviewFieldDto> Lines(LabelTemplate template, LabelShelf shelf, string language)
        => template.HumanReadableFields.Select(field => new LabelPreviewFieldDto(field, BarcodeText.Of(language, "Label.Field." + field), Value(field, shelf, language)))
            .Where(l => l.Value.Length > 0).ToList();

    private static string Value(string field, LabelShelf shelf, string language) => field switch
    {
        LabelRules.FieldBinCode => shelf.Code,
        LabelRules.FieldWarehousePath => shelf.WarehousePath,
        LabelRules.FieldRole => string.Join(", ", shelf.Roles.Select(role => RoleName(role, language))),
        _ => string.Empty
    };

    private static string RoleName(WarehouseRole role, string language) => BarcodeText.Of(language, "Label.Role." + role);
}
