namespace Diten.Web.Models.PageHeader;

/// <summary>
/// MOD-0286-FU04 DL-1 — the one page header: title, description, breadcrumb and the header's buttons.
/// <c>Views/Shared/Components/PageHeader/_PageHeader.cshtml</c> renders it with the Golden Reference markup.
/// <para>The header produces NO text of its own: every text arrives already localized by the page
/// (<c>Localizer[...].Value</c>).</para>
/// </summary>
public sealed class PageHeaderViewModel
{
    /// <summary>The page's name. Empty or blank makes the partial throw at render.</summary>
    public required string Title { get; init; }

    /// <summary>The sentence under the title; empty = no paragraph.</summary>
    public string? Description { get; init; }

    /// <summary>The breadcrumb, in order; the last one is the active item. Empty = no breadcrumb.</summary>
    public IReadOnlyList<PageHeaderCrumb> Breadcrumbs { get; init; } = [];

    /// <summary>The buttons at the inline end of the header, in order. Empty = no button box.</summary>
    public IReadOnlyList<PageHeaderAction> Actions { get; init; } = [];
}

public sealed class PageHeaderCrumb
{
    public required string Text { get; init; }

    /// <summary>Where the item leads. Without it the text is written unlinked; the last item is never linked.</summary>
    public string? Href { get; init; }
}

/// <summary>One header button. Exactly one of <see cref="Href"/> (a link) and <see cref="SubmitFormId"/> (a submit button of
/// that form) is set; both or neither makes the partial throw at render.</summary>
public sealed class PageHeaderAction
{
    public required string Text { get; init; }

    public required string CssClass { get; init; }

    public string? Href { get; init; }

    /// <summary>The id of the form the button submits.</summary>
    public string? SubmitFormId { get; init; }
}
