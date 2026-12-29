namespace Diten.Web.Models.HCM.Employees;

/// <summary>One step of the hiring form. Its name and line are resource keys of the form.</summary>
/// <param name="HasFields">Whether the step has a field to draw. A step without one is not part of the form.</param>
public sealed record EmployeeFormStep(string Key, string TitleKey, string DescriptionKey, bool HasFields);

/// <summary>
/// The steps of the hiring form, in order. The list, the panes and the numbers all follow this one list: what is left out here
/// leaves no empty step and no gap in the numbering.
/// </summary>
public static class EmployeeFormSteps
{
    public const string Person = "person";
    public const string Job = "job";
    public const string Contact = "contact";
    public const string Personal = "personal";
    public const string Background = "background";
    public const string Documents = "documents";

    /// <summary>The last step reads what was written; it has no field of its own and is always there.</summary>
    public const string Review = "review";

    public static IReadOnlyList<EmployeeFormStep> For(bool showPendingFields) => new EmployeeFormStep[]
    {
        new(Person, "StepIdentity", "StepIdentityText", true),
        new(Job, "StepPlacement", "StepPlacementText", true),
        // The line under a step's name never speaks of a field that is not drawn.
        showPendingFields
            ? new(Contact, "StepContactAddress", "StepContactAddressText", true)
            : new(Contact, "StepContact", "StepContactText", true),
        new(Personal, "StepPersonal", "StepPersonalText", showPendingFields),
        new(Background, "StepBackground", "StepBackgroundText", showPendingFields),
        new(Documents, "StepDocuments", "StepDocumentsText", showPendingFields),
        new(Review, "StepReview", "StepReviewText", false)
    }.Where(step => step.HasFields || step.Key == Review).ToList();
}
