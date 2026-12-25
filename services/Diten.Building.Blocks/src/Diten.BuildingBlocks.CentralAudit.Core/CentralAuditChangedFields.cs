using System.Text.RegularExpressions;

namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-3 (G-d, AUD-001 §3: names, not values; K-7) — the NAMES of the fields a command changed, never their
/// values. Built from names only (<see cref="IEnumerable{T}"/> of <see cref="string"/>); there is no overload that takes a
/// value. Checked when it is built: at most <see cref="MaxNames"/> names, each at most <see cref="MaxNameLength"/>
/// characters in the field-name format (<c>Name</c>, <c>lines[].Quantity</c>), each once; kept ordinal-sorted. Whether the
/// entity type's catalog (<see cref="ICentralAuditFieldCatalog"/>) lists them is checked where the names are recorded:
/// <c>EnlistAsync(session, entityId, changedFields, ct)</c> before the row is written in the transaction, and
/// <see cref="CentralAuditEnding.Succeeded(Guid?, CentralAuditChangedFields)"/> before the row is written after the command.
/// A refusal is an <see cref="ArgumentException"/> (a programming error) that never echoes a name or a value.
/// </summary>
public sealed partial class CentralAuditChangedFields
{
    /// <summary>The most names one record carries (also after a multi-transaction command's names are merged).</summary>
    public const int MaxNames = 100;

    /// <summary>The longest name.</summary>
    public const int MaxNameLength = 64;

    private readonly string[] _names;

    public CentralAuditChangedFields(IEnumerable<string> names)
    {
        ArgumentNullException.ThrowIfNull(names);
        var list = new List<string>();
        foreach (var name in names)
        {
            if (name is null || name.Length > MaxNameLength || !NameFormat().IsMatch(name))
            {
                throw new ArgumentException(
                    $"CentralAuditChangedFieldRefused: a changed-field name is not a field name (letters and digits, '.' and '[]' only, at most {MaxNameLength} characters); only names are recorded, never values.",
                    nameof(names));
            }

            list.Add(name);
            if (list.Count > MaxNames)
            {
                throw new ArgumentException(
                    $"CentralAuditChangedFieldsTooMany: at most {MaxNames} changed-field names are recorded.",
                    nameof(names));
            }
        }

        list.Sort(StringComparer.Ordinal);
        for (var i = 1; i < list.Count; i++)
        {
            if (string.Equals(list[i - 1], list[i], StringComparison.Ordinal))
            {
                throw new ArgumentException("CentralAuditChangedFieldsDuplicate: a changed-field name is listed twice.", nameof(names));
            }
        }

        _names = [.. list];
    }

    /// <summary>The names, ordinal-sorted, each once.</summary>
    public IReadOnlyList<string> Names => _names;

    /// <summary>A fresh list for one row (the row never shares this instance's array).</summary>
    internal List<string> ToRowList() => [.. _names];

    /// <summary>
    /// The entity type's catalog lists every name. The permitted set is the union of the service's catalogs for that entity
    /// type (none registered = empty = every name refused). The message names the request type only.
    /// </summary>
    internal void EnsureCatalogued(IReadOnlySet<string> permitted, string requestType)
    {
        foreach (var name in _names)
        {
            if (!permitted.Contains(name))
            {
                throw new ArgumentException(
                    $"CentralAuditChangedFieldNotCatalogued: a changed-field name of {requestType} is not in the service's field catalog for its entity type.");
            }
        }
    }

    [GeneratedRegex("^[A-Za-z][A-Za-z0-9]*(\\[\\])?(\\.[A-Za-z][A-Za-z0-9]*(\\[\\])?)*\\z", RegexOptions.CultureInvariant)]
    private static partial Regex NameFormat();
}
