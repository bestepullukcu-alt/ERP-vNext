namespace Diten.Web.Models.Wizard;

/// <summary>
/// The step list of a stepped form, drawn with the theme's bs-stepper classes by
/// <c>Views/Shared/Components/Wizard/_StepList.cshtml</c>. The part is the header only: the page owns the
/// <c>.bs-stepper</c> around it, the content panes and the stepper script.
/// <para>The part produces NO text of its own: every string arrives already localized by the page.</para>
/// <para>A form that wants its counts on the steps names this list in <c>data-required-tracker-sections="#{Id}"</c> and
/// marks each pane <c>data-required-section="{Key}"</c> (<c>required-fields-tracker.js</c>).</para>
/// </summary>
public sealed class StepListViewModel
{
    /// <summary>The id of the element that holds the tab list and the summaries.</summary>
    public required string Id { get; init; }

    /// <summary>The list's accessible name.</summary>
    public required string AriaLabel { get; init; }

    /// <summary>What a screen reader is told where a tick is shown.</summary>
    public required string CompletedText { get; init; }

    /// <summary>What a screen reader is told where an error mark is shown.</summary>
    public required string ErrorText { get; init; }

    /// <summary>
    /// How the summary below lg says the chosen step: {0} is its number, {1} how many steps there are, {2} its name.
    /// The default holds marks only; a page whose language writes the place with words gives its own.
    /// </summary>
    public string PositionFormat { get; init; } = "{0} / {1} · {2}";

    /// <summary>The steps, in order; the numbers come from this order.</summary>
    public IReadOnlyList<StepListItem> Steps { get; init; } = [];

    /// <summary>The selected step: the one marked active, else the first.</summary>
    public StepListItem? ActiveStep => Steps.FirstOrDefault(step => step.Active) ?? Steps.FirstOrDefault();
}

public sealed class StepListItem
{
    /// <summary>The page's own name for the step; the pane's <c>data-required-section</c> carries the same.</summary>
    public required string Key { get; init; }

    public required string Title { get; init; }

    public string? Description { get; init; }

    /// <summary>The id of the pane the step shows; the button's own id is <c>{TargetId}-trigger</c>.</summary>
    public required string TargetId { get; init; }

    public bool Active { get; init; }

    /// <summary>Shows the tick. The counter decides it for a step with required fields.</summary>
    public bool Completed { get; init; }

    /// <summary>Shows the error mark on the number. The counter decides it for a step it counts.</summary>
    public bool HasError { get; init; }

    /// <summary>A second state of the step, apart from the counter ("a decision is needed"); the counter never writes it.</summary>
    public string? StatusText { get; init; }

    public StepStatusTone StatusTone { get; init; } = StepStatusTone.Secondary;
}

/// <summary>The theme's label colour of a step's second state.</summary>
public enum StepStatusTone
{
    Secondary,
    Info,
    Success,
    Warning,
    Danger
}
