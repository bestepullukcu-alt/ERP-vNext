using Diten.CrmService.Domain.Entities;
using Xunit;
using PlannedVisitEntity = Diten.CrmService.Domain.Entities.PlannedVisit;
using VisitReportEntity = Diten.CrmService.Domain.Entities.VisitReport;

namespace Diten.CrmService.Application.Tests.VisitPlanning;

/// <summary>WP-VW-W4-FIX-g (AC-8, K-g8) — on the PRODUCTION engine: a reported quick visit does not take one of the
/// doctor's frequency visits; a reported FULL unplanned visit still does.</summary>
public sealed partial class VisitPlanningTests
{
    [Theory]
    [InlineData(PlannedVisitDepths.Light, 5)]
    [InlineData(PlannedVisitDepths.Full, 4)]
    [InlineData(null, 4)]
    public async Task FixG_AC8_a_reported_quick_visit_leaves_the_frequency_open_and_a_full_unplanned_one_counts(string? depth, int stillPlanned)
    {
        var env = WeeklyEnv(); // 5 needed per doctor
        var done = new PlannedVisitEntity
        {
            Id = Guid.NewGuid(), TenantId = Tenant, VisitCode = "UNP-1", TargetType = PlannedVisitTargetType.Contact,
            TargetId = env.DoctorA, ContactId = env.DoctorA, AccountId = env.AccountA, PlannedDate = new DateOnly(2026, 9, 1),
            PlanStatus = PlannedVisitStatus.Planned, Source = PlannedVisitSource.Unplanned, VisitDepth = depth,
            Resource = new PlannedVisitResourceRef { ResourceId = "rep-1", ResourceType = "person" }
        };
        env.PlannedVisits.Seeded.Add(done);
        env.Reports.Items.Add(new VisitReportEntity
        {
            Id = Guid.NewGuid(), TenantId = Tenant, PlannedVisitId = done.Id,
            ExecutionOutcome = VisitExecutionOutcome.Completed, ReportStatus = VisitReportStatus.Submitted
        });

        var preview = (await env.Engine.PreviewAsync(env.Session, env.Options(), default)).Preview!;

        Assert.Equal(stillPlanned, preview.Scheduled.Count(s => s.ContactId == env.DoctorA));
        Assert.Equal(5, preview.Scheduled.Count(s => s.ContactId == env.DoctorB));
    }
}
