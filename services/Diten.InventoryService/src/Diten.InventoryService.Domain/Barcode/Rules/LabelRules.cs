using Diten.InventoryService.Domain.Barcode.Enums;

namespace Diten.InventoryService.Domain.Barcode.Rules;

/// <summary>A label size: its wire name and the page in millimetres (width × height).</summary>
public sealed record LabelSize(string Name, double WidthMm, double HeightMm);

/// <summary>
/// MOD-0182 label rules (pack §4.6, §8.9, §12; DL-4) — pure. The fixed sizes (Q-17), each kind's allowed human-readable fields, the copy and
/// label limits, the reprint reasons and the Code 128 alphabet of a shelf label. Nothing here reads or writes a store.
/// </summary>
public static class LabelRules
{
    public const int MinNameLength = 2;
    public const int MaxNameLength = 80;
    public const int MaxNoteLength = 500;
    public const int MinFields = 1;
    public const int MaxFields = 8;
    public const int MinCopies = 1;
    public const int MaxCopies = 20;

    /// <summary>At most 500 labels (shelves × copies) in one job — one PDF (pack §4.6 <c>LabelCount ≤ 500</c>; CT F-4: the copies count).</summary>
    public const int MaxLabels = 500;

    /// <summary>At most this many source rows in one request (each may expand to many shelves; the label limit still holds).</summary>
    public const int MaxSources = 500;

    public const int MinReprintNoteLength = 10;
    public const int MaxReprintNoteLength = 500;

    // the human-readable fields (pack §8.9 "izinli küme") — wire names
    public const string FieldBinCode = "BinCode";
    public const string FieldWarehousePath = "WarehousePath";
    public const string FieldRole = "Role";
    public const string FieldProductName = "ProductName";
    public const string FieldSkuCode = "SkuCode";
    public const string FieldGtin = "Gtin";
    public const string FieldLot = "Lot";
    public const string FieldExpiry = "Expiry";
    public const string FieldSscc = "Sscc";
    public const string FieldShipperCompany = "ShipperCompany";
    public const string FieldPackageNumber = "PackageNumber";
    public const string FieldOutboundNumber = "OutboundNumber";
    public const string FieldShipToCity = "ShipToCity";
    public const string FieldShipToDistrict = "ShipToDistrict";
    public const string FieldShipToPostalCode = "ShipToPostalCode";

    /// <summary>The fixed sizes (Q-17, owner decisions 03): 100×150, 100×50 and 50×25 mm.</summary>
    public static readonly IReadOnlyList<LabelSize> Sizes =
    [
        new("100x150", 100, 150),
        new("100x50", 100, 50),
        new("50x25", 50, 25)
    ];

    /// <summary>Each kind's allowed human-readable fields (pack §8.9). No name and no street address of a person is in any set.</summary>
    public static IReadOnlyList<string> AllowedFields(LabelType type) => type switch
    {
        LabelType.Location => [FieldBinCode, FieldWarehousePath, FieldRole],
        LabelType.LotCase => [FieldProductName, FieldSkuCode, FieldGtin, FieldLot, FieldExpiry],
        LabelType.Sscc => [FieldSscc, FieldShipperCompany, FieldPackageNumber, FieldOutboundNumber, FieldShipToCity, FieldShipToDistrict, FieldShipToPostalCode],
        _ => []
    };

    /// <summary>The kinds DL-4 previews and prints (CT F-3): the shelf label. The lot / case and SSCC labels are printed from DL-5 on.</summary>
    public static bool PrintableInThisSlice(LabelType type) => type == LabelType.Location;

    /// <summary>The trimmed name when it is 2..80 characters; null otherwise.</summary>
    public static string? Name(string? value)
    {
        var trimmed = value?.Trim();
        return trimmed is { Length: >= MinNameLength and <= MaxNameLength } ? trimmed : null;
    }

    /// <summary>The uniqueness key of a name: upper-invariant (a name differing only in case is the same name).</summary>
    public static string NormalizeName(string name) => name.Trim().ToUpperInvariant();

    public static LabelSize? Size(string? name) => Sizes.FirstOrDefault(s => string.Equals(s.Name, name, StringComparison.Ordinal));

    /// <summary>A note: absent / blank = none; otherwise trimmed and at most 500. False = too long.</summary>
    public static bool Note(string? value, out string? note)
    {
        note = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        return note is null || note.Length <= MaxNoteLength;
    }

    /// <summary>1..8 distinct fields, each from the kind's allowed set (pack §12). Null = the list is acceptable; otherwise what is wrong.</summary>
    public static string? FieldsProblem(LabelType type, IReadOnlyList<string>? fields)
    {
        if (fields is null || fields.Count is < MinFields or > MaxFields) return $"humanReadableFields must hold {MinFields}-{MaxFields} fields.";
        if (fields.Distinct(StringComparer.Ordinal).Count() != fields.Count) return "humanReadableFields must not repeat a field.";
        var allowed = AllowedFields(type);
        var foreign = fields.FirstOrDefault(f => !allowed.Contains(f, StringComparer.Ordinal));
        return foreign is null ? null : $"'{foreign}' is not a field of a {type} label; allowed: {string.Join(", ", allowed)}.";
    }

    public static bool IsCopies(int copies) => copies is >= MinCopies and <= MaxCopies;

    /// <summary>A shelf label's barcode is Code 128 of the bin code as LOCATION stores it — printable ASCII only (code set B).</summary>
    public static bool IsCode128Text(string? value) => !string.IsNullOrEmpty(value) && value.All(c => c is >= ' ' and <= '~');

    /// <summary>
    /// A reprint's note (pack §8.9): <see cref="LabelReprintReason.Other"/> needs 10..500 characters; another reason takes an optional note of
    /// at most 500. False = not acceptable (400).
    /// </summary>
    public static bool ReprintNote(LabelReprintReason reason, string? value, out string? note)
    {
        note = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (reason == LabelReprintReason.Other) return note is { Length: >= MinReprintNoteLength and <= MaxReprintNoteLength };
        return note is null || note.Length <= MaxReprintNoteLength;
    }

    /// <summary>The labels a job prints: distinct shelves × copies.</summary>
    public static long LabelCount(int shelves, int copies) => (long)shelves * copies;

    /// <summary>The template states (pack §4.6): Active ↔ Inactive and nothing else.</summary>
    public static bool CanActivate(LabelTemplateStatus status) => status == LabelTemplateStatus.Inactive;

    public static bool CanDeactivate(LabelTemplateStatus status) => status == LabelTemplateStatus.Active;
}
