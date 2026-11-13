using Diten.MdmService.Domain.Repositories;

namespace Diten.MdmService.Application.Features.BusinessPartner.Queries;

/// <summary>
/// The list's sort whitelist (Golden Compact list-sort pattern): the only keys <c>orderBy</c> accepts and the stored
/// field each one means. A key outside it is refused (400) — a caller never sorts by a field that was not offered.
/// </summary>
public static class BusinessPartnerListSort
{
    public const string Ascending = "asc";
    public const string Descending = "desc";

    private static readonly IReadOnlyDictionary<string, BusinessPartnerSortField> Map =
        new Dictionary<string, BusinessPartnerSortField>(StringComparer.Ordinal)
        {
            ["code"] = BusinessPartnerSortField.Code,
            ["shortName"] = BusinessPartnerSortField.ShortName,
            ["legalName"] = BusinessPartnerSortField.LegalName,
            ["status"] = BusinessPartnerSortField.Status,
            ["updatedAt"] = BusinessPartnerSortField.UpdatedAt
        };

    public static IReadOnlyCollection<string> Fields => (IReadOnlyCollection<string>)Map.Keys;

    /// <summary>Absent = the default (short name). False for a key that is not on the whitelist.</summary>
    public static bool TryResolve(string? orderBy, out BusinessPartnerSortField field)
    {
        field = BusinessPartnerSortField.ShortName;
        return string.IsNullOrEmpty(orderBy) || Map.TryGetValue(orderBy, out field);
    }

    public static bool IsDirection(string? orderDir) => string.IsNullOrEmpty(orderDir) || orderDir is Ascending or Descending;
}
