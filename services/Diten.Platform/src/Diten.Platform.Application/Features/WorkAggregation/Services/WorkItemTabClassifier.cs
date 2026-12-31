namespace Diten.Platform.Application.Features.WorkAggregation.Services;

/// <summary>
/// MOD-0024-FU01 §4.1 / §4.2 — which tab, and inside <c>islerim</c> which segment, a work item belongs in. The Task
/// Center screen has computed this in the browser since BL-016 (<c>mock-data.js</c> <c>tabFor</c>, <c>segmentFor</c>,
/// <c>isTerminal</c>); this is the same rule with the same codes, so a consumer that is not the screen gets the same
/// answer. Both sides read one table of cases (<c>work-item-tab-cases.json</c>), which is what goes red if either moves.
///
/// <para>Pure: the answer depends on the projected item and nothing else. The values are compared exactly, as the
/// browser compares them.</para>
/// </summary>
public static class WorkItemTabClassifier
{
    /// <summary>
    /// Exactly one tab, always. THE ORDER IS THE RULE (BL-016): the first line that holds wins — finished work is
    /// history even for whoever raised it, and work the reader only raised is never offered to them as claimable.
    /// </summary>
    public static string TabFor(WorkItemProjectionDto item)
    {
        if (item.NormalizedStatus is WorkItemContract.StatusDone or WorkItemContract.StatusCancelled
            || item.TaskLifecycle is WorkItemContract.StatusDone or WorkItemContract.StatusCancelled)
        {
            return WorkItemContract.TabHistory;
        }

        if (item.ViewerRelation == WorkItemContract.ViewerRelationInitiator)
        {
            return WorkItemContract.TabInitiated;
        }

        return item.AdmissionState switch
        {
            "pendingClaim" or "pendingOffer" => WorkItemContract.TabPool,
            "pendingAcceptance" => WorkItemContract.TabInbox,
            _ => item.NormalizedStatus == WorkItemContract.StatusPending && IsActedOnDirectly(item.WorkIntent)
                ? WorkItemContract.TabInbox
                : WorkItemContract.TabMine
        };
    }

    /// <summary>The segment inside <c>islerim</c>; null in every other tab, which has no segments.</summary>
    /// <remarks>
    /// The browser rule has one more arm, over <c>personal.plannedDate</c>. No real item reaches it — the projected
    /// personal container carries no such field (<see cref="WorkItemPersonalDto"/>) — so it is not carried here (OQ-5).
    /// </remarks>
    public static string? SegmentFor(WorkItemProjectionDto item)
        => TabFor(item) != WorkItemContract.TabMine ? null
            : item.NormalizedStatus == WorkItemContract.StatusWaiting ? WorkItemContract.SegmentWaiting
            : item.TaskLifecycle == "Planned" ? WorkItemContract.SegmentPlanned
            : WorkItemContract.SegmentActive;

    /// <summary>
    /// The item with the server's answer written on it. Whatever a provider sent in these two fields is REPLACED — a
    /// remote module does not decide which tab its work appears in.
    /// </summary>
    public static WorkItemProjectionDto Classify(WorkItemProjectionDto item)
        => item with { Tab = TabFor(item), Segment = SegmentFor(item) };

    // Decisions waiting on the reader that have no accept step of their own: resolved on the spot, never owned work.
    private static bool IsActedOnDirectly(string? workIntent)
        => workIntent is WorkItemContract.IntentApproval or "review" or "issue" or "exception"
            or WorkItemContract.IntentMeetingInvite or WorkItemContract.IntentInquiry;
}
