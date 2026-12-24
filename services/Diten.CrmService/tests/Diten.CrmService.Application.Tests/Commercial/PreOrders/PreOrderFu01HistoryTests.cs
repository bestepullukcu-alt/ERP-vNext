using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;
using Diten.CrmService.Persistence.Repositories.Commercial;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>MOD-0168-FU01 DL-2 (K-FC-9, K-PO-7) — the pharmacy history opens to whoever sees the order, with the rows of the
/// caller's own order list: AC-10…AC-14, AC-39. In the world <c>Manager</c> leads Rep's team and approves Rep; <c>Manager2</c>
/// approves Rep and OtherRep and leads nobody.</summary>
public sealed class PreOrderFu01HistoryTests : PreOrderTestBase
{
    private static readonly Guid TeamMate = Guid.Parse("a1000000-0000-4000-8000-000000000009");
    private static readonly Guid Lead = Guid.Parse("b2000000-0000-4000-8000-000000000009");
    private static readonly Guid NobodyElse = Guid.Parse("b2000000-0000-4000-8000-000000000008");

    // ── AC-10: who opens it ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task H1_the_owner_and_the_team_lead_open_it_and_a_rep_outside_the_team_gets_404()
    {
        W.Team.Reps[Lead] = [PreOrderWorld.Rep.ToString("D")];                       // leads Rep, approves nobody
        var looked = await Pending();

        Assert.Equal(200, (await History(looked.Id, PreOrderWorld.Rep)).StatusCode);
        Assert.Equal(200, (await History(looked.Id, Lead)).StatusCode);
        Assert.Equal((404, PreOrderErrors.NotFound), Refusal(await History(looked.Id, PreOrderWorld.OtherRep)));
        Assert.Equal(404, (await History(looked.Id, PreOrderWorld.Stranger)).StatusCode);
    }

    // ── AC-11 / AC-39: which rows ────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task H2_the_rep_sees_own_and_team_rows_only_in_the_rows_and_in_the_months_while_the_approver_sees_all()
    {
        W.Team.Reps[PreOrderWorld.Rep] = [TeamMate.ToString("D")];
        var looked = await Pending();
        var own = Submitted(PreOrderWorld.Rep);
        var mate = Submitted(TeamMate);
        var foreign = Submitted(PreOrderWorld.OtherRep);

        var forRep = Ok(await History(looked.Id, PreOrderWorld.Rep));
        var forApprover = Ok(await History(looked.Id, PreOrderWorld.Manager2));
        var forReadAll = Ok(await History(looked.Id, PreOrderWorld.Ops));

        Assert.Equal(Set(own, mate), Ids(forRep));
        Assert.Equal((2, 20), Total(forRep));                                         // the months are counted from the same rows
        Assert.Equal(Set(own, mate, foreign), Ids(forApprover));
        Assert.Equal((3, 30), Total(forApprover));
        Assert.Equal(Ids(forApprover), Ids(forReadAll));
    }

    [Fact]
    public async Task H3_a_filtered_lead_also_sees_the_orders_of_another_team_they_approve_and_no_other()
    {
        W.Team.Reps[Lead] = [PreOrderWorld.Rep.ToString("D")];
        var looked = await Pending();
        var approved = Submitted(PreOrderWorld.OtherRep, Lead);                       // another team's rep, the lead is its approver
        var notApproved = Submitted(PreOrderWorld.OtherRep, NobodyElse);              // same rep, someone else approves

        var rows = Ids(Ok(await History(looked.Id, Lead)));

        Assert.Equal(Set(approved), rows);
        Assert.DoesNotContain(notApproved, rows);
        // the same rows as the list (without the order under decision)
        var list = Ok(await W.Send(new GetPreOrderListQuery(null, null, null, null, PreOrderWorld.Pharmacy, null, null, null, null, false, null, null, null), Lead));
        Assert.Equal(rows, list.Items.Select(i => i.Id).Where(id => id != looked.Id).OrderBy(id => id));
    }

    // ── AC-12: the filter runs before the 200-row limit ──────────────────────────────────────────────────────────

    [Fact]
    public async Task H4_two_hundred_newer_foreign_orders_do_not_push_the_rep_s_own_row_out()
    {
        var looked = await Pending();
        var own = Submitted(PreOrderWorld.Rep, minutesAgo: 1000);
        for (var i = 0; i < PreOrderLimits.PharmacyHistoryMax; i++)
        {
            Submitted(PreOrderWorld.OtherRep, minutesAgo: i + 1);
        }

        Assert.Equal(Set(own), Ids(Ok(await History(looked.Id, PreOrderWorld.Rep))));
    }

    // ── AC-14: the tenant ────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task H5_another_tenant_s_order_is_404_even_with_read_all_and_its_rows_never_mix_in()
    {
        var looked = await Pending();
        var foreign = Submitted(PreOrderWorld.Rep);
        W.Orders.Store.Single(o => o.Id == foreign).TenantId = PreOrderWorld.OtherTenant;

        Assert.Equal((404, PreOrderErrors.NotFound), Refusal(await History(foreign, PreOrderWorld.Ops)));
        Assert.Empty(Ok(await History(looked.Id, PreOrderWorld.Ops)).Items);
    }

    private Task<Response<PreOrderPharmacyHistoryDto>> History(Guid id, Guid user) => W.Send(new GetPharmacyOrderHistoryQuery(id), user);

    private static (int, string) Refusal<T>(Response<T> r) => (r.StatusCode, Code(r));

    private static List<Guid> Set(params Guid[] ids) => ids.OrderBy(id => id).ToList();

    private static List<Guid> Ids(PreOrderPharmacyHistoryDto history) => history.Items.Select(i => i.Id).OrderBy(id => id).ToList();

    private static (int, int) Total(PreOrderPharmacyHistoryDto history) => (history.Months!.Sum(m => m.Orders), history.Months!.Sum(m => m.Boxes));

    /// <summary>A stored order of the pharmacy that was submitted (10 boxes).</summary>
    private Guid Submitted(Guid rep, Guid? approver = null, int minutesAgo = 10)
    {
        var order = new PreOrder
        {
            TenantId = PreOrderWorld.Tenant, Code = $"MG-ORD-9{W.Orders.Store.Count:00000}", Status = PreOrderStatuses.Transmitted, SubmissionNo = 1,
            CreatedAt = W.Clock.Now.AddMinutes(-minutesAgo), Rep = new PreOrderRep { UserId = rep },
            Pharmacy = new PreOrderParty { AccountId = PreOrderWorld.Pharmacy, Name = "Eczane Şifa" }, Lines = [new PreOrderLine { LineNo = 1, Quantity = 10 }],
            ApprovalRequirement = new PreOrderApprovalRequirement { Required = true, ApproverUserIds = approver is { } a ? [a] : [] }
        };
        W.Orders.Store.Add(order);
        return order.Id;
    }
}

/// <summary>MOD-0168-FU01 AC-14 / AC-29 on the PRODUCTION order queries (a real mongod): the tenant filter of the history and of the
/// withdrawal.</summary>
public sealed class PreOrderFu01TenantMongoTests(PreOrderFu01Mongo mongo)
    : PreOrderTestBase(s => s.AddSingleton<IPreOrderRepository>(new PreOrderRepository(mongo.Database))), IClassFixture<PreOrderFu01Mongo>
{
    [Fact]
    public async Task X1_another_tenant_s_order_is_neither_opened_nor_withdrawn_nor_listed()
    {
        var orders = new PreOrderRepository(mongo.Database);
        var foreign = new PreOrder
        {
            TenantId = PreOrderWorld.OtherTenant, Code = "MG-ORD-900001", Status = PreOrderStatuses.PendingApproval, SubmissionNo = 1, CreatedAt = W.Clock.Now,
            Rep = new PreOrderRep { UserId = PreOrderWorld.Rep }, Pharmacy = new PreOrderParty { AccountId = PreOrderWorld.Pharmacy, Name = "Eczane B" }
        };
        await orders.InsertAsync(foreign, default);
        var looked = await Pending();

        var history = await W.Send(new GetPharmacyOrderHistoryQuery(foreign.Id), PreOrderWorld.Ops);
        var withdrawal = await W.Send(new WithdrawPreOrderCommand(foreign.Id, null), PreOrderWorld.Rep);
        var own = Ok(await W.Send(new GetPharmacyOrderHistoryQuery(looked.Id), PreOrderWorld.Ops));

        Assert.Equal((404, 404), (history.StatusCode, withdrawal.StatusCode));
        Assert.Empty(own.Items);
        Assert.Equal(PreOrderStatuses.PendingApproval, (await orders.GetByIdAsync(PreOrderWorld.OtherTenant, foreign.Id, default))!.Status);
        Assert.Empty(W.Workflow.Cancels);
    }
}
