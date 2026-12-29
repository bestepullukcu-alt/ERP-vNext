using System.Runtime.CompilerServices;
using Diten.BuildingBlocks.CentralAudit;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Features.Knowledge.ContentEngagementJourney;
using Diten.CrmService.Application.Features.PlannedVisit;
using Diten.CrmService.Application.Features.PlannedVisit.Commands;
using Diten.CrmService.Application.Features.PlannedVisit.Contract;
using Diten.CrmService.Application.Features.PlannedVisit.ExtraProducts;
using Diten.CrmService.Application.Features.PlannedVisit.Handlers.CommandHandlers;
using Diten.CrmService.Application.Features.PlannedVisit.Provenance;
using Diten.CrmService.Application.Features.VisitContentSequence;
using Diten.CrmService.Application.Tests.VisitContentSequence;
using Diten.CrmService.Application.Tests.VisitExecution;
using Diten.CrmService.Application.Tests.VisitReport;
using Diten.CrmService.Application.Tests.VisitScope;
using Diten.CrmService.Domain.Entities;
using Xunit;
using PlannedVisitEntity = Diten.CrmService.Domain.Entities.PlannedVisit;
using ExecutionEntity = Diten.CrmService.Domain.Entities.VisitExecution;
using ReportEntity = Diten.CrmService.Domain.Entities.VisitReport;

namespace Diten.CrmService.Application.Tests.PlannedVisit;

/// <summary>
/// WP-VW-W4-FIX-e (Acceptance 1–4) on the PRODUCTION create handler, the production extra-products handler and the
/// production content resolver (in-memory stores only): an unplanned visit opens with its products as EXTRA items
/// (<c>rep-extra</c>, order and roles kept, a product without content never dropped); the product list's refusals; the
/// account-contact-link target derives the institution; the extra-products command's state table (§0.7), plan products
/// locked (§0.3), the in-progress append-only rule, tenant / owner 404, the permission and the audit declaration.
/// </summary>
public sealed partial class VwW4FixEExtraProductsTests
{
    private static readonly Guid TenantA = VisitContentTestKit.Tenant;
    private static readonly Guid TenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    private const string Rep = "rep-1";
    private static string TodayIso => DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd");

    // ═══ 1 · the unplanned create takes products ═════════════════════════════════════════════════════════════════

    [Fact]
    public async Task A1_an_unplanned_visit_opens_with_its_products_as_extra_items_in_order_with_the_given_roles()
    {
        var w = new World();
        var doctor = w.SeedContact();
        var withContent = w.ContentProduct("TUTUKON");
        var withoutContent = Guid.NewGuid(); // no journey tells it

        var r = await w.Create().Handle(Unplanned(doctor, "contact",
            new PlannedVisitProductInput(withoutContent, null),
            new PlannedVisitProductInput(withContent.ProductId, StrategyProductLineRoles.Promo)), default);

        Assert.Equal(201, r.StatusCode);
        var items = Assert.Single(w.Plans.Items).ContentItems;
        Assert.Equal(new[] { withoutContent, withContent.ProductId }, items.Select(i => i.ProductId));
        Assert.All(items, i => Assert.Equal(PlannedVisitContentItemSources.RepExtra, i.Source));
        Assert.Equal(new[] { 1, 2 }, items.Select(i => i.Order));
        Assert.Equal(new[] { StrategyProductLineRoles.Promo, StrategyProductLineRoles.Promo }, items.Select(i => i.Role));
        Assert.Empty(items[0].Steps);                                                 // never dropped: an item without content
        Assert.Contains(VisitContentSequenceReasonCodes.NoApprovedContent, items[0].Warnings);
        Assert.NotEmpty(items[1].Steps);                                              // the content product keeps its steps
        Assert.Equal(withContent.JourneyId, items[1].JourneyId);
        Assert.Equal("TUTUKON NAME", items[1].ProductName);                           // the MDM name snapshot
    }

    [Fact]
    public async Task A1_without_roles_the_first_product_is_promo_and_the_rest_non_promo()
    {
        var w = new World();
        var doctor = w.SeedContact();

        var r = await w.Create().Handle(Unplanned(doctor, "contact",
            new PlannedVisitProductInput(Guid.NewGuid(), null),
            new PlannedVisitProductInput(Guid.NewGuid(), null),
            new PlannedVisitProductInput(Guid.NewGuid(), null)), default);

        Assert.Equal(201, r.StatusCode);
        Assert.Equal(
            new[] { StrategyProductLineRoles.Promo, StrategyProductLineRoles.NonPromo, StrategyProductLineRoles.NonPromo },
            w.Plans.Items.Single().ContentItems.Select(i => i.Role));
    }

    // ═══ 2 · the create's refusals ═══════════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task A2_products_need_an_unplanned_visit_at_most_five_no_duplicate_a_real_id_and_a_known_role()
    {
        var w = new World();
        var doctor = w.SeedContact();
        var p = Guid.NewGuid();

        var notUnplanned = await w.Create().Handle(
            Unplanned(doctor, "contact", new PlannedVisitProductInput(p, null)) with { Unplanned = false, PlanStatus = "draft" }, default);
        AssertCode(notUnplanned, 400, PlannedVisitProductErrorCodes.UnplannedOnly);

        var six = await w.Create().Handle(Unplanned(doctor, "contact",
            Enumerable.Range(0, 6).Select(_ => new PlannedVisitProductInput(Guid.NewGuid(), null)).ToArray()), default);
        AssertCode(six, 400, PlannedVisitProductErrorCodes.TooMany);

        var duplicate = await w.Create().Handle(Unplanned(doctor, "contact",
            new PlannedVisitProductInput(p, null), new PlannedVisitProductInput(p, "non-promo")), default);
        AssertCode(duplicate, 400, PlannedVisitProductErrorCodes.Duplicate);

        var empty = await w.Create().Handle(Unplanned(doctor, "contact", new PlannedVisitProductInput(Guid.Empty, null)), default);
        AssertCode(empty, 400, PlannedVisitProductErrorCodes.Invalid);

        var badRole = await w.Create().Handle(Unplanned(doctor, "contact", new PlannedVisitProductInput(p, "featured")), default);
        AssertCode(badRole, 400, PlannedVisitProductErrorCodes.Invalid);

        Assert.Empty(w.Plans.Items);
    }

    [Fact]
    public async Task A2_an_unplanned_visit_without_products_is_201_with_no_items_as_before()
    {
        var w = new World();
        var doctor = w.SeedContact();

        var r = await w.Create().Handle(Unplanned(doctor, "contact"), default);

        Assert.Equal(201, r.StatusCode);
        var row = Assert.Single(w.Plans.Items);
        Assert.Empty(row.ContentItems);
        Assert.Equal(PlannedVisitSource.Unplanned, row.Source);
    }

    // ═══ 3 · the account-contact-link target ═════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task A3_an_unplanned_visit_on_a_link_takes_the_links_institution_and_another_tenants_link_is_404()
    {
        var w = new World();
        var doctor = w.SeedContact();
        var clinic = w.SeedAccount();
        var link = w.SeedLink(clinic, doctor);

        var r = await w.Create().Handle(Unplanned(link, PlannedVisitTargetType.AccountContactLink), default);

        Assert.Equal(201, r.StatusCode);
        var row = Assert.Single(w.Plans.Items);
        Assert.Equal((clinic, doctor, link), (row.AccountId!.Value, row.ContactId!.Value, row.AccountContactLinkId!.Value));

        // the same link id asked from tenant B: no such link there — 404, nothing written
        var foreign = await w.Create(TenantB).Handle(Unplanned(link, PlannedVisitTargetType.AccountContactLink), default);
        AssertCode(foreign, 404, PlannedVisitErrorCodes.TargetNotFound);
        Assert.Single(w.Plans.Items);
    }

    // ═══ 4 · the extra-products command ══════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task A4_on_an_approved_visit_not_started_extras_are_added_removed_and_re_roled_and_the_plan_items_stay()
    {
        var w = new World();
        var plan = w.ApprovedVisit();
        var planItems = Snapshot(plan);
        var x = w.ContentProduct("X");
        var y = Guid.NewGuid();

        var add = await w.Extra().Handle(Cmd(plan.Id, (x.ProductId, null), (y, "promo")), default);
        Assert.Equal(200, add.StatusCode);
        var stored = w.Plans.Items.Single();
        Assert.Equal(planItems, Snapshot(stored, extras: false));                    // the plan items: as they were
        var extras = stored.ContentItems.Where(i => i.IsExtra()).ToList();
        Assert.Equal(new[] { x.ProductId, y }, extras.Select(i => i.ProductId));
        Assert.Equal(new[] { StrategyProductLineRoles.NonPromo, StrategyProductLineRoles.Promo }, extras.Select(i => i.Role)); // §0.6
        Assert.Equal(new[] { 2, 3 }, extras.Select(i => i.Order));                     // after the plan item
        Assert.Equal(stored.Version, add.Data!.Version);
        var frozenSteps = extras[0].Steps.Select(s => s.StepId).ToList();

        // remove y, give x the promo role — x keeps its frozen content (never resolved again)
        x.Paths[0].Steps.Clear();
        var change = await w.Extra().Handle(Cmd(plan.Id, (x.ProductId, "promo")), default);
        Assert.Equal(200, change.StatusCode);
        var again = w.Plans.Items.Single();
        Assert.Equal(planItems, Snapshot(again, extras: false));
        var only = Assert.Single(again.ContentItems, i => i.IsExtra());
        Assert.Equal((x.ProductId, StrategyProductLineRoles.Promo, 2), (only.ProductId, only.Role, only.Order));
        Assert.Equal(frozenSteps, only.Steps.Select(s => s.StepId));

        // an empty list clears the extras; the plan items stay
        Assert.Equal(200, (await w.Extra().Handle(Cmd(plan.Id), default)).StatusCode);
        Assert.Equal(planItems, Snapshot(w.Plans.Items.Single()));
    }

    [Fact]
    public async Task A4_a_plan_product_cannot_be_an_extra_and_six_extras_are_400()
    {
        var w = new World();
        var plan = w.ApprovedVisit();
        var planProduct = plan.ContentItems[0].ProductId;

        AssertCode(await w.Extra().Handle(Cmd(plan.Id, (planProduct, null)), default), 400, PlannedVisitProductErrorCodes.ExtraInPlan);
        AssertCode(await w.Extra().Handle(Cmd(plan.Id, Enumerable.Range(0, 6).Select(_ => (Guid.NewGuid(), (string?)null)).ToArray()), default),
            400, PlannedVisitProductErrorCodes.ExtraTooMany);
        var p = Guid.NewGuid();
        AssertCode(await w.Extra().Handle(Cmd(plan.Id, (p, null), (p, null)), default), 400, PlannedVisitProductErrorCodes.ExtraDuplicate);
        AssertCode(await w.Extra().Handle(Cmd(plan.Id, (Guid.Empty, null)), default), 400, PlannedVisitProductErrorCodes.ExtraInvalid);
        AssertCode(await w.Extra().Handle(Cmd(plan.Id, (p, "featured")), default), 400, PlannedVisitProductErrorCodes.ExtraInvalid);
        Assert.Single(w.Plans.Items.Single().ContentItems);
    }

    [Fact]
    public async Task A4_in_progress_only_appending_at_the_end_is_accepted_removing_or_re_roling_is_409()
    {
        var w = new World();
        var plan = w.ApprovedVisit();
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var c = Guid.NewGuid();
        Assert.Equal(200, (await w.Extra().Handle(Cmd(plan.Id, (a, "non-promo"), (b, "promo")), default)).StatusCode);
        w.Start(plan);

        AssertCode(await w.Extra().Handle(Cmd(plan.Id, (a, "non-promo")), default), 409, PlannedVisitProductErrorCodes.ExtraLockedInProgress);            // remove
        AssertCode(await w.Extra().Handle(Cmd(plan.Id, (a, "promo"), (b, "promo")), default), 409, PlannedVisitProductErrorCodes.ExtraLockedInProgress); // re-role
        AssertCode(await w.Extra().Handle(Cmd(plan.Id, (b, "promo"), (a, "non-promo")), default), 409, PlannedVisitProductErrorCodes.ExtraLockedInProgress); // re-order
        AssertCode(await w.Extra().Handle(Cmd(plan.Id, (c, null), (a, "non-promo"), (b, "promo")), default), 409, PlannedVisitProductErrorCodes.ExtraLockedInProgress); // insert in front

        var append = await w.Extra().Handle(Cmd(plan.Id, (a, "non-promo"), (b, "promo"), (c, null)), default);
        Assert.Equal(200, append.StatusCode);
        Assert.Equal(new[] { a, b, c }, w.Plans.Items.Single().ContentItems.Where(i => i.IsExtra()).Select(i => i.ProductId));
        Assert.Equal(new[] { 2, 3, 4 }, w.Plans.Items.Single().ContentItems.Where(i => i.IsExtra()).Select(i => i.Order));
    }

    [Fact]
    public async Task A4_a_draft_week_visit_is_409_draft_and_a_finished_reported_cancelled_or_archived_one_409_closed()
    {
        var w = new World();
        var p = Guid.NewGuid();

        var draft = w.ApprovedVisit();
        draft.PlanStatus = PlannedVisitStatus.Draft;
        AssertCode(await w.Extra().Handle(Cmd(draft.Id, (p, null)), default), 409, PlannedVisitProductErrorCodes.ExtraDraft);

        var finished = w.ApprovedVisit();
        w.Start(finished).Status = VisitExecutionStatus.Finished;
        AssertCode(await w.Extra().Handle(Cmd(finished.Id, (p, null)), default), 409, PlannedVisitProductErrorCodes.ExtraClosed);

        var reported = w.ApprovedVisit();
        w.Reports.Items.Add(new ReportEntity
        {
            Id = Guid.NewGuid(), TenantId = TenantA, PlannedVisitId = reported.Id, ReportStatus = VisitReportStatus.Submitted,
            ExecutionOutcome = VisitExecutionOutcome.Completed, CreatedAt = DateTimeOffset.UtcNow
        });
        AssertCode(await w.Extra().Handle(Cmd(reported.Id, (p, null)), default), 409, PlannedVisitProductErrorCodes.ExtraClosed);

        var cancelled = w.ApprovedVisit();
        cancelled.PlanStatus = PlannedVisitStatus.Cancelled;
        AssertCode(await w.Extra().Handle(Cmd(cancelled.Id, (p, null)), default), 409, PlannedVisitProductErrorCodes.ExtraClosed);

        var archived = w.ApprovedVisit();
        archived.PlanStatus = PlannedVisitStatus.Archived;
        AssertCode(await w.Extra().Handle(Cmd(archived.Id, (p, null)), default), 409, PlannedVisitProductErrorCodes.ExtraClosed);

        Assert.All(w.Plans.Items, v => Assert.DoesNotContain(v.ContentItems, i => i.IsExtra()));
    }

    [Fact]
    public async Task A4_another_tenant_or_another_reps_visit_is_404_and_a_stale_version_is_409()
    {
        var w = new World();
        var plan = w.ApprovedVisit();
        var p = Guid.NewGuid();

        Assert.Equal(404, (await w.Extra(TenantB).Handle(Cmd(plan.Id, (p, null)), default)).StatusCode);
        Assert.Equal(404, (await w.Extra(caller: new TestCallerScope("rep-2")).Handle(Cmd(plan.Id, (p, null)), default)).StatusCode);
        AssertCode(await w.Extra().Handle(Cmd(plan.Id, (p, null)) with { ExpectedVersion = plan.Version + 7 }, default),
            409, PlannedVisitErrorCodes.ConcurrencyConflict);
        Assert.DoesNotContain(w.Plans.Items.Single().ContentItems, i => i.IsExtra());
    }

    [Fact]
    public async Task A4_an_unplanned_visit_takes_extras_with_the_first_promo_default_through_the_same_command()
    {
        var w = new World();
        var doctor = w.SeedContact();
        Assert.Equal(201, (await w.Create().Handle(Unplanned(doctor, "contact"), default)).StatusCode);
        var plan = w.Plans.Items.Single();

        var r = await w.Extra().Handle(Cmd(plan.Id, (Guid.NewGuid(), null), (Guid.NewGuid(), null)), default);

        Assert.Equal(200, r.StatusCode);
        Assert.Equal(new[] { StrategyProductLineRoles.Promo, StrategyProductLineRoles.NonPromo }, plan.ContentItems.Select(i => i.Role));
        Assert.Equal(new[] { 1, 2 }, plan.ContentItems.Select(i => i.Order));
    }

    /// <summary>The permission: the CRM endpoint takes <c>crm.planned-visit.manage</c> (403 without it, the attribute's
    /// rule); the command declares its central record (AUD-001, the shared forwarder) on the visit's id.</summary>
    [Fact]
    public void A4_the_endpoint_needs_manage_and_the_command_is_audited_on_the_visit()
    {
        var method = typeof(Diten.CrmService.Api.Controllers.CRM.PlannedVisitsController).GetMethod("UpdateExtraProducts")!;
        var put = Assert.Single(method.GetCustomAttributes(typeof(Microsoft.AspNetCore.Mvc.HttpPutAttribute), false)
            .Cast<Microsoft.AspNetCore.Mvc.HttpPutAttribute>());
        Assert.Equal("api/crm/planned-visits/{plannedVisitId:guid}/extra-products", put.Template);
        var permission = Assert.Single(method.GetCustomAttributes(typeof(Diten.CrmService.Infrastructure.Authorization.HasPermissionAttribute), false)
            .Cast<Diten.CrmService.Infrastructure.Authorization.HasPermissionAttribute>());
        Assert.Equal(PlannedVisitPermissions.Manage, permission.Permission);
        Assert.Equal("crm.planned-visit.manage", PlannedVisitPermissions.Manage);

        var command = new UpdatePlannedVisitExtraProductsCommand(Guid.NewGuid(), null, null);
        Assert.IsAssignableFrom<ICentralAuditDeclaration>(command);
        var metadata = ((ICentralAuditDeclaration)RuntimeHelpers.GetUninitializedObject(typeof(UpdatePlannedVisitExtraProductsCommand))).CentralAudit;
        Assert.Equal((CrmCentralAudit.Category, "Update", "PlannedVisit", CrmCentralAudit.SourceModule),
            (metadata.Category, metadata.Operation, metadata.EntityType, metadata.SourceModule));
        Assert.True(CentralAuditPlatformValues.IsKnown(metadata));
        Assert.Equal(command.PlannedVisitId, command.CentralAuditEntityId(null));
    }

    // ═══ helpers ═════════════════════════════════════════════════════════════════════════════════════════════════

    private static CreatePlannedVisitCommand Unplanned(Guid targetId, string targetType, params PlannedVisitProductInput[] products)
        => new("UNP-" + Guid.NewGuid().ToString("N")[..8], targetType, targetId, TodayIso, null, null, null,
            Rep, "person", null, null, null, "medical-visit", "field-visit", null, null,
            null, null, null, null, null, null, null, null, null, Unplanned: true,
            Products: products.Length == 0 ? null : products);

    private static UpdatePlannedVisitExtraProductsCommand Cmd(Guid planId, params (Guid ProductId, string? Role)[] products)
        => new(planId, products.Select(p => new PlannedVisitProductInput(p.ProductId, p.Role)).ToList(), null);

    private static List<(Guid, string, int, string?, int)> Snapshot(PlannedVisitEntity plan, bool extras = true)
        => plan.ContentItems.Where(i => extras || !i.IsExtra())
            .Select(i => (i.ProductId, i.Role, i.Order, i.Source, i.Steps.Count)).ToList();

    private static void AssertCode<T>(Diten.CrmService.Application.Common.Models.Response<T> r, int status, string code)
    {
        Assert.Equal(status, r.StatusCode);
        Assert.Contains(code, r.Errors!);
    }

    private sealed class World
    {
        public VisitContentTestKit Kit { get; } = new();
        public FakePlannedVisitRepository Plans { get; } = new();
        public FakeAccountRepository Accounts { get; } = new();
        public FakeContactRepository Contacts { get; } = new();
        public FakeLinkRepository Links { get; } = new();
        public FakeVisitExecutionRepository Executions { get; } = new();
        public FakeVisitReportRepository Reports { get; } = new();
        public Names ProductNames { get; } = new();

        private static TenantContext Tenant(Guid id)
        {
            var ctx = new TenantContext();
            ctx.SetTenant(id);
            return ctx;
        }

        private PlannedVisitExtraProductResolver Resolver() => new(Kit.Resolver, ProductNames);

        public CreatePlannedVisitHandler Create(Guid? tenant = null)
        {
            var t = tenant ?? TenantA;
            return new CreatePlannedVisitHandler(Tenant(t), new NullActorContext(), Plans,
                new PlannedVisitWriteGuards(Accounts, Contacts, Links, new FakeCampaignRepository()),
                new PlannedVisitJourneyProbe(new FakeJourneyReader()), new PlannedVisitFrequencyProbe(new FakeFrequencyResolver()),
                new PlannedVisitConsentProbe(new FakeConsentEvaluator()),
                new PlannedVisitAvailabilityProbe(Tenant(t), new FakeAvailabilityRepository()),
                new TestCallerScope(Rep), new NullUserDisplayNameResolver(), new FixedProvenanceDeriver(),
                extraProducts: Resolver());
        }

        public UpdatePlannedVisitExtraProductsHandler Extra(Guid? tenant = null, ICallerScope? caller = null)
            => new(Tenant(tenant ?? TenantA), new NullActorContext(), Plans, Executions, Reports, caller ?? new TestCallerScope(Rep),
                Resolver());

        public Guid SeedContact()
        {
            var id = Guid.NewGuid();
            Contacts.Items.Add(new Contact { Id = id, TenantId = TenantA, DisplayName = "Dr", ContactType = "hcp", Status = "active" });
            return id;
        }

        public Guid SeedAccount()
        {
            var id = Guid.NewGuid();
            Accounts.Items.Add(new Account { Id = id, TenantId = TenantA, AccountName = "Klinik", AccountCode = "K1", AccountType = "clinic", Status = "active" });
            return id;
        }

        public Guid SeedLink(Guid accountId, Guid contactId)
        {
            var id = Guid.NewGuid();
            Links.Items.Add(new AccountContactLink { Id = id, TenantId = TenantA, AccountId = accountId, ContactId = contactId, RoleCode = "primary", Status = "active" });
            return id;
        }

        /// <summary>A product told by exactly one published journey (play-less content, K-7f) — named in MDM.</summary>
        public VisitContentTestKit.Product ContentProduct(string code)
        {
            var product = Kit.AddProduct(code);
            Kit.Lines.RemoveAt(Kit.Lines.Count - 1);
            Kit.Journeys.ProductJourneys[product.ProductId] = new List<ContentEngagementJourneyDto> { Kit.Journeys.Published.Last() };
            ProductNames.Map[product.ProductId] = code + " NAME";
            return product;
        }

        /// <summary>A visit of an approved week, today, not started: one plan item (play).</summary>
        public PlannedVisitEntity ApprovedVisit()
        {
            var doctor = SeedContact();
            var plan = new PlannedVisitEntity
            {
                Id = Guid.NewGuid(), TenantId = TenantA, VisitCode = "PV-" + Guid.NewGuid().ToString("N")[..6],
                TargetType = PlannedVisitTargetType.Contact, TargetId = doctor, ContactId = doctor,
                PlannedDate = DateOnly.FromDateTime(DateTime.UtcNow), PlanStatus = PlannedVisitStatus.Planned,
                Source = PlannedVisitSource.RoutePlan, Resource = new PlannedVisitResourceRef { ResourceId = Rep }, Version = 3,
                ContentItems =
                {
                    new PlannedVisitContentItem
                    {
                        ProductId = Guid.NewGuid(), Role = StrategyProductLineRoles.Promo, Order = 1, Source = PlannedVisitContentItemSources.Play,
                        JourneyId = Guid.NewGuid(), Steps = { new PlannedVisitContentStep { StepId = Guid.NewGuid() } }
                    }
                }
            };
            Plans.Items.Add(plan);
            return plan;
        }

        public ExecutionEntity Start(PlannedVisitEntity plan)
        {
            var execution = new ExecutionEntity
            {
                Id = Guid.NewGuid(), TenantId = TenantA, PlannedVisitId = plan.Id, ResourceId = Rep,
                Status = VisitExecutionStatus.Started, StartedAt = DateTimeOffset.UtcNow
            };
            Executions.Items.Add(execution);
            return execution;
        }
    }

    private sealed class Names : IProductNameReader
    {
        public Dictionary<Guid, string> Map { get; } = new();

        public Task<IReadOnlyDictionary<Guid, string>> ReadNamesAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyDictionary<Guid, string>>(
                productIds.Where(Map.ContainsKey).ToDictionary(id => id, id => Map[id]));
    }
}
