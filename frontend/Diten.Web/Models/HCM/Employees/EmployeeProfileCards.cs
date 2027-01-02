using Diten.Web.Models.PreviewField;

namespace Diten.Web.Models.HCM.Employees;

/// <summary>A card that holds no field: its name, the line under it and one sentence.</summary>
public sealed record PlainCard(string Title, string Description, string Icon, string Text = "");

/// <summary>
/// The read-only cards of the profile and of the request summary: two fields in a row, a last one left alone takes the row.
/// The page writes each value into the element <c>{prefix}{name}</c>; a closed field is drawn faded and is never written.
/// </summary>
public static class EmployeeProfileCards
{
    public static PreviewCardViewModel Working(string prefix, string title, string description, string icon, string emptyText,
        ClosedField? first, params (string Name, string Icon, string Label)[] fields)
    {
        var drawn = new List<(string Id, string Icon, string Label, bool Closed, bool Wide)>();
        if (first is not null)
        {
            drawn.Add((prefix + "x-" + first.Name, first.Icon, first.Label, true, true));
        }

        drawn.AddRange(fields.Select((field, index) =>
            (prefix + field.Name, field.Icon, field.Label, false, IsAlone(index, fields.Length))));
        return Card(title, description, icon, emptyText, drawn);
    }

    public static PreviewCardViewModel Closed(string prefix, ClosedFieldGroup group, string emptyText)
        => Card(group.Title, group.Description, group.Icon, emptyText, group.Fields.Select((field, index) =>
            (prefix + "x-" + field.Name, field.Icon, field.Label, true, IsAlone(index, group.Fields.Count))));

    private static bool IsAlone(int index, int count) => count % 2 == 1 && index == count - 1;

    private static PreviewCardViewModel Card(string title, string description, string icon, string emptyText,
        IEnumerable<(string Id, string Icon, string Label, bool Closed, bool Wide)> fields) => new()
    {
        Title = title,
        Description = description,
        Icon = icon,
        Columns = 2,
        Fields = fields.Select(field => new PreviewFieldViewModel
        {
            Id = field.Id,
            Icon = field.Icon,
            Label = field.Label,
            EmptyText = emptyText,
            IsClosed = field.Closed,
            FullWidth = field.Wide
        }).ToList()
    };
}
