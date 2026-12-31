namespace Diten.Web.Models.PreviewField;

/// <summary>
/// A read-only card of fields, drawn by <c>Views/Shared/Components/PreviewField/_PreviewCard.cshtml</c>.
/// <para>Plain (no option given): title, one column, and for each field an icon, a name, the value or the empty text.
/// Everything else is an option.</para>
/// <para>The part produces NO text of its own, carries no permission or action rule, and writes values as text.</para>
/// <para>A card left with no field to draw is not drawn at all.</para>
/// </summary>
public sealed class PreviewCardViewModel
{
    public required string Title { get; init; }

    public IReadOnlyList<PreviewFieldViewModel> Fields { get; init; } = [];

    /// <summary>The card's element id.</summary>
    public string? Id { get; init; }

    /// <summary>The title's boxicons glyph (<c>bx-user</c>).</summary>
    public string? Icon { get; init; }

    /// <summary>The line under the title.</summary>
    public string? Description { get; init; }

    /// <summary>A button or a badge at the inline end of the title.</summary>
    public PreviewCardCorner? Corner { get; init; }

    /// <summary>1 or 2; a phone always shows one column.</summary>
    public int Columns { get; init; } = 1;

    /// <summary>The fields the card draws.</summary>
    public IReadOnlyList<PreviewFieldViewModel> DrawnFields => Fields.Where(field => field.IsDrawn).ToList();
}

public sealed class PreviewFieldViewModel
{
    /// <summary>The fixed id of the value's element. A page that writes the value in the browser finds it by this id,
    /// writes <c>textContent</c>, moves the muted class and does its own hiding.</summary>
    public required string Id { get; init; }

    /// <summary>The boxicons glyph (<c>bx-envelope</c>).</summary>
    public required string Icon { get; init; }

    public required string Label { get; init; }

    public string? Value { get; init; }

    /// <summary>Shown, muted, where there is no value.</summary>
    public required string EmptyText { get; init; }

    /// <summary>A quiet addition beside the value.</summary>
    public string? Suffix { get; init; }

    public bool FullWidth { get; init; }

    /// <summary>The value is a web address. Only an absolute <c>http</c> or <c>https</c> address becomes a link.</summary>
    public bool IsLink { get; init; }

    /// <summary>Line breaks of the value are kept.</summary>
    public bool Multiline { get; init; }

    /// <summary>The field is closed, which is not the same as empty: it is drawn faded (<c>opacity-50</c>) and shows the
    /// same value or empty text.</summary>
    public bool IsClosed { get; init; }

    /// <summary>Do not draw the field where the model has no value. Not for a value the browser writes later.</summary>
    public bool HideWhenEmpty { get; init; }

    public bool HasValue => !string.IsNullOrWhiteSpace(Value);

    public bool IsDrawn => HasValue || !HideWhenEmpty;

    /// <summary>The address the value links to; null where it stays text.</summary>
    public string? LinkHref => IsLink
        && HasValue
        && Uri.TryCreate(Value!.Trim(), UriKind.Absolute, out var address)
        && (address.Scheme == Uri.UriSchemeHttp || address.Scheme == Uri.UriSchemeHttps)
            ? address.AbsoluteUri
            : null;
}

/// <summary>What stands at the inline end of a card's title. A button is only drawn: the page binds it by its id.</summary>
public sealed class PreviewCardCorner
{
    public required string Id { get; init; }

    public required string Text { get; init; }

    /// <summary>The boxicons glyph before the text.</summary>
    public string? Icon { get; init; }

    public bool IsButton { get; init; }

    public PreviewCardTone Tone { get; init; } = PreviewCardTone.Secondary;
}

/// <summary>The theme's label colour of a corner button or badge.</summary>
public enum PreviewCardTone
{
    Secondary,
    Primary,
    Info,
    Success,
    Warning,
    Danger
}
