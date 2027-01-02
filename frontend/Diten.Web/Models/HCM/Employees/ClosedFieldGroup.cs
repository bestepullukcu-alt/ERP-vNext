namespace Diten.Web.Models.HCM.Employees;

/// <summary>What kind of box a field that does not work yet is drawn as.</summary>
public enum ClosedFieldKind
{
    Text,
    Choice,
    Date,
    LongText
}

/// <summary>
/// A field that has its place on the form and does not work yet: drawn with its name and closed. It has no value, no list of
/// values and no name the script reads, so nothing of it is asked for, saved or counted.
/// </summary>
/// <param name="Name">The end of the element's id.</param>
/// <param name="Width">Columns of twelve from the medium width up; a phone shows one field in a row.</param>
public sealed record ClosedField(string Name, string Label, ClosedFieldKind Kind, string Icon, int Width = 6);

/// <summary>A card of closed fields, with the closed button that would add one more row where the card is a list.</summary>
public sealed record ClosedFieldGroup(
    string Title,
    string Description,
    string Icon,
    IReadOnlyList<ClosedField> Fields,
    string? AddText = null);
