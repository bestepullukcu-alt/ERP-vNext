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

    /// <summary>F-5 (owner, 2026-12-29) — the rep picked three products, so visit n starts with product n: a quick visit
    /// before (1 Sep) or inside (8 Sep) the planned weeks leaves that order as it was; a full unplanned one moves it on.</summary>
    [Theory]
    [InlineData(1, PlannedVisitDepths.Light, true)]
    [InlineData(8, PlannedVisitDepths.Light, true)]
    [InlineData(1, PlannedVisitDepths.Full, false)]
    [InlineData(8, null, false)]
    public async Task FixG_F5_a_quick_visit_does_not_move_the_product_order_on(int day, string? depth, bool sameOrder)
    {
        var picks = new[] { (Guid.NewGuid(), "P1", (string?)null), (Guid.NewGuid(), "P2", null), (Guid.NewGuid(), "P3", null) };

        async Task<List<string>> FirstProducts(bool withUnplanned)
        {
            var env = WeeklyEnv();
            Pick(env, env.DoctorA, picks);
            if (withUnplanned)
            {
                env.PlannedVisits.Seeded.Add(new PlannedVisitEntity
                {
                    Id = Guid.NewGuid(), TenantId = Tenant, VisitCode = "UNP-2", TargetType = PlannedVisitTargetType.Contact,
                    TargetId = env.DoctorA, ContactId = env.DoctorA, AccountId = env.AccountA, PlannedDate = new DateOnly(2026, 9, day),
                    PlanStatus = PlannedVisitStatus.Planned, Source = PlannedVisitSource.Unplanned, VisitDepth = depth,
                    Resource = new PlannedVisitResourceRef { ResourceId = "rep-1", ResourceType = "person" }
                });
            }

            var preview = (await env.Engine.PreviewAsync(env.Session, env.Options(Wed2Sep), default)).Preview!;
            return preview.Scheduled.Where(s => s.ContactId == env.DoctorA).OrderBy(s => s.WeekStart, StringComparer.Ordinal)
                .Select(s => s.ContentItems!.OrderBy(i => i.Order).First().ProductCode!).ToList();
        }

        var before = await FirstProducts(withUnplanned: false);
        var after = await FirstProducts(withUnplanned: true);

        Assert.True(before.Distinct().Count() > 1, "the order must rotate, or the test measures nothing");
        Assert.Equal(sameOrder, before.SequenceEqual(after));
    }
}
