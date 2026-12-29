using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.CrmService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        // F8-b (WP-CRM-SYNC-S0B): the central audit record of a marked command (ICentralAuditDeclaration) is written by the
        // shared CentralAuditBehavior, registered by the host AFTER this call (Program.cs: AddCentralAudit — innermost).
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Behaviors.ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Behaviors.LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Behaviors.ExceptionHandlingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Behaviors.PerformanceBehavior<,>));
        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<Features.Account.IAccountCodeGenerator, Features.Account.AccountCodeGenerator>();

        // MOD-0151 FU01 — Territory reference validator composes the existing MOD-0048 consumer seams
        // (single-value validate, per-value attributes, whole-set catalog). No CRM-local seed / hardcoded fallback.
        services.AddScoped<Features.Territory.ITerritoryReferenceValidator, Features.Territory.TerritoryReferenceValidator>();

        // MOD-0151 FU08 — import engine (parse → validate → apply → record). Registered explicitly because the
        // handler is a thin forwarder and the engine is what the tests exercise directly.
        services.AddScoped<Features.Territory.ImportExport.TerritoryImportEngine>();

        // MOD-0165 FU03 — the single read-only frequency resolve seam (repo + deterministic engine). Both the FU03
        // HTTP endpoint and the MOD-0151 FU09B route-candidate reader consume THIS; no consumer copies the engine.
        // WP-FREQ-DET-P: the resolver also takes ISegmentRepository + ISegmentMembershipReader (auto-injected here) to
        // derive a contact target's active segment memberships; both are optional ctor params so in-process callers that
        // construct the resolver with (tenant, repo) keep single-segment context behaviour unchanged.
        services.AddScoped<Features.VisitFrequencyPolicy.Resolve.IVisitFrequencyPolicyResolver,
            Features.VisitFrequencyPolicy.Resolve.VisitFrequencyPolicyResolver>();

        // WP-FREQ-DET-A — read-only detail-analysis impact counter. Reuses the segment membership resolver, territory
        // coverage resolver and campaign-target repository to count a policy target's reach; no new matching engine.
        services.AddScoped<Features.VisitFrequencyPolicy.Analysis.IVisitFrequencyTargetImpactCounter,
            Features.VisitFrequencyPolicy.Analysis.VisitFrequencyTargetImpactCounter>();

        // MOD-0164 FU02 — the single read-only consent/preference evaluation seam (repos + deterministic engine).
        // The FU02 HTTP endpoint and every future consumer (MOD-0155, MOD-0165 FU04, MOD-0167 consent filter) consume
        // THIS; no consumer copies the engine and none of them needs raw consent read access.
        services.AddScoped<Features.ConsentPreference.Evaluation.IConsentPreferenceEvaluator,
            Features.ConsentPreference.Evaluation.ConsentPreferenceEvaluator>();

        // MOD-0162 FU05 — the ONLY place a journey stage reaches the FU04 KnowledgePath, and it is READ-only: the
        // binding guard and the pinned / latest-published resolution both go through here, so the shipped
        // IKnowledgePathReader seam is never widened and no FU04 aggregate is ever mutated.
        services.AddScoped<Features.Knowledge.ContentEngagementJourney.ContentEngagementJourneyPathResolver>();

        // WP-KP-1 — the single chain context resolver (product + audience a chain template derives) of the knowledge
        // path studio model.
        services.AddScoped<Features.Knowledge.Chain.IChainContextResolver, Features.Knowledge.Chain.ChainContextResolver>();

        // WP-KP-1 — the studio part of a knowledge path detail read (chain, derived context, claims, conformance).
        services.AddScoped<Features.Knowledge.Path.KnowledgePathStudioReader>();
        // WP-KP-2 — the path review: the single outcome applier (event consumer, reconcile, withdraw) + reconcile-on-read.
        services.AddScoped<Features.Knowledge.Path.Review.KnowledgePathRevisionOutcomeApplier>();
        services.AddScoped<Features.Knowledge.Path.Review.KnowledgePathReviewReconciler>();
        // WP-KP-5a — the regulatory texts (safety text, country legal profile): the single outcome applier (event
        // consumer, reconcile, withdraw) + reconcile-on-read.
        services.AddScoped<Features.Knowledge.Regulatory.RegulatoryTextOutcomeApplier>();
        services.AddScoped<Features.Knowledge.Regulatory.RegulatoryTextReviewReconciler>();

        // MOD-0155 FU01 — the four read-only PlannedVisit provenance probes. Each is a thin in-process wrapper over an
        // already-registered seam (frequency resolver, consent evaluator, journey reader, contact-availability repo):
        // it never re-implements an engine and never makes an HTTP self-call (§19.3/5). Scoped like every write-path
        // component the create/update/confirm handlers compose.
        services.AddScoped<Features.PlannedVisit.Provenance.PlannedVisitFrequencyProbe>();
        services.AddScoped<Features.PlannedVisit.Provenance.PlannedVisitConsentProbe>();
        services.AddScoped<Features.PlannedVisit.Provenance.PlannedVisitJourneyProbe>();
        // WP-VP-2 — server-side play / campaign derivation (B-3) + read-time target names (B-8).
        services.AddScoped<Features.PlannedVisit.Provenance.IVisitProvenanceDeriver, Features.PlannedVisit.Provenance.VisitProvenanceDeriver>();
        services.AddScoped<Features.PlannedVisit.VisitTargetNameReader>();
        services.AddScoped<Features.PlannedVisit.Provenance.PlannedVisitAvailabilityProbe>();
        services.AddScoped<Features.PlannedVisit.Handlers.CommandHandlers.PlannedVisitWriteGuards>();

        // MOD-0155 FU03 — the in-process route + time-window scheduler seam, mirroring the resolver seams. The FU05
        // packing engine (in-process) and the FU03 dry-run preview endpoint's handler both consume THIS; no consumer
        // re-implements the greedy heuristic and there is no HTTP self-call. It performs no writes, holds no repository,
        // and its only dependency is the config defaults provider (registered in Infrastructure). The pure
        // TimeWindowInsertionEngine + HaversineTravelModel it delegates to need no registration — they are constructed,
        // not injected — which is what keeps them pure and swappable (F-SOLVER: a real solver implements THIS interface).
        services.AddScoped<Features.RouteOptimization.IRouteOptimizer,
            Features.RouteOptimization.GreedyTimeWindowRouteOptimizer>();

        // MOD-0155 FU04 — the in-process Visit Content Sequence resolver seam. The read-only preview endpoint's handler
        // and the FU05 packing engine (in-process) both consume THIS; there is exactly one logic path (AC-EP-2). It
        // persists nothing and only READS the already-registered strategy / journey / segment / content-linkage seams
        // plus the CycleCapacity repo, then delegates the arithmetic to the pure FU06B ActivityTimeBudgetCalculator.
        services.AddScoped<Features.VisitContentSequence.VisitContentSequenceResolver>();
        // WP-VW-W4-FIX-e — a visit's EXTRA products (unplanned create + the extra-products command) through that resolver.
        services.AddScoped<Features.PlannedVisit.ExtraProducts.PlannedVisitExtraProductResolver>();
        // WP-SB-3b — the resolver v2's extra READ seam: journey progress, knowledge paths, contact specialty, audience.
        services.AddScoped<Features.VisitContentSequence.IVisitContentSourceReader,
            Features.VisitContentSequence.VisitContentSourceReader>();

        // MOD-0155 FU05 — the MicroTarget Visit Planning Engine + its read-only selection helpers. The engine is a
        // sealed coordinator: it CONSUMES FU03 (IRouteOptimizer), FU04 (VisitContentSequenceResolver), FU06B
        // (CycleCapacityEstimator), MOD-0165 (frequency resolver via FrequencyExtendPlanner), MOD-0164 (consent),
        // MOD-0150 (availability) and MOD-0149/0151 (accounts / territory) IN-PROCESS via DI — no HTTP self-call, no
        // re-implemented algorithm (D8). It writes FU01 atoms only through the atomic IPlanningSessionApplyUnitOfWork
        // (registered in Persistence). Every helper is scoped like the write-path components it composes.
        services.AddScoped<Features.VisitPlanning.EligibleContactSelector>();
        services.AddScoped<Features.VisitPlanning.PharmacyExpander>();
        services.AddScoped<Features.VisitPlanning.TerritoryGate>();
        services.AddScoped<Features.VisitPlanning.FrequencyExtendPlanner>();
        // WP-VP-FIX-1 — the run's non-working days (platform working calendar via IWorkingDayChecker, Sat/Sun fallback).
        services.AddScoped<Features.VisitPlanning.PlanningWorkingCalendar>();
        // WP-VP-3B (4b) — the tenant-keyed, short-lived memory of the calendar's resolved per-day answers (singleton).
        services.AddSingleton(_ => new Features.VisitPlanning.PlanningCalendarDayCache());
        services.AddScoped<Features.VisitPlanning.VisitPlanningEngine>();
        // WP-VW-W2 — the visit workspace: the reason check against the visit-outcome-reason reference set, and the rep's
        // day kinds / budget / load (calendar days, reschedule options and the reschedule date rule share it).
        services.AddScoped<Features.VisitWorkspace.VisitReasonValidator>();
        services.AddScoped<Features.VisitWorkspace.VisitWorkspaceDays>();
        // WP-VW-W3 (W3-BE-b) — the objection library's content rules (category set, MDM product, approved claims).
        services.AddScoped<Features.Knowledge.ObjectionResponses.ObjectionResponseRules>();
        // WP-VW-W3 (W3-BE-c) — approvals via MOD-0023 + the Work Center for the objection answer and the time-boxed
        // evidence exception: the ONE outcome applier (event consumer, reconcile, withdraw), reconcile-on-read, the shared
        // submit / withdraw / decide flow; the library reader; the path's product (K-A4); the evidence resolver (tenant ⊕
        // active approved exception — the visit start and the contract read it), the rep roster, the exception service.
        services.AddScoped<Features.Approvals.WorkflowApprovalOutcomeApplier>();
        services.AddScoped<Features.Approvals.WorkflowApprovalReconciler>();
        services.AddScoped<Features.Approvals.WorkflowApprovalFlow>();
        services.AddScoped<Features.Knowledge.ObjectionResponses.ObjectionResponseReader>();
        services.AddScoped<Features.Knowledge.Path.IKnowledgePathProductResolver, Features.Knowledge.Path.ChainKnowledgePathProductResolver>();
        services.AddScoped<Features.VisitEvidence.IVisitEvidencePolicyResolver, Features.VisitEvidence.VisitEvidencePolicyResolver>();
        services.AddScoped<Features.VisitEvidence.IVisitEvidenceRepRoster, Features.VisitEvidence.VisitEvidenceRepRoster>();
        // WP-VW-W3L (W3-BE-d) — the business unit of a rep (K-L4) and the rep's scope chain (+ the Platform seat, K-L3)
        services.AddScoped<Features.VisitEvidence.IEvidenceBusinessUnitReader, Features.VisitEvidence.EvidenceBusinessUnitReader>();
        services.AddScoped<Features.VisitEvidence.IEvidenceScopeChainResolver, Features.VisitEvidence.EvidenceScopeChainResolver>();
        services.AddScoped<Features.VisitEvidence.VisitEvidenceExceptionService>();
        // WP-VW-W5 (W5-BE) — the visit notifications: the sender (once per subject), the report notifier (both submit
        // paths), the scheduler's tick (the hosted service is Infrastructure's)
        services.AddScoped<Features.VisitNotifications.VisitNotificationSender>();
        services.AddScoped<Features.VisitNotifications.IVisitReportNotifier, Features.VisitNotifications.VisitReportNotifier>();
        services.AddScoped<Features.VisitNotifications.VisitNotificationWorker>();
        // WP-VW-W4 (W4-BE-c) — doctor insights: the team scope (subtree assignments), the visibility (own / team /
        // read-all, 404 outside), the Concept Graph indication × profile reader, the ONE writer (manual edit + the report's
        // recorder seam for BE-a) and the shared read plumbing.
        services.AddScoped<Features.DoctorInsights.TeamScopeResolver>();
        services.AddScoped<Features.VisitEvidenceFlags.VisitEvidenceFlagScopeResolver>(); // WP-VW-W3E (BE-b)
        services.AddScoped<Features.DoctorInsights.DoctorInsightsVisibility>();
        services.AddScoped<Features.Account.Visibility.IAccountVisibility, Features.Account.Visibility.AccountVisibility>(); // MOD-0149-FU02
        services.AddScoped<Features.DoctorInsights.ProductIndicationProfileReader>();
        services.AddScoped<Features.DoctorInsights.DoctorInsightsRecorder>();
        services.AddScoped<Features.DoctorInsights.IDoctorInsightsRecorder>(sp => sp.GetRequiredService<Features.DoctorInsights.DoctorInsightsRecorder>());
        services.AddScoped<Features.DoctorInsights.DoctorInsightsReader>();
        // WP-VW-W3E (W3E-BE-a) — the institution QR codes: the shared handler plumbing and the ONE start-time verifier (the
        // signing key ring is the host's: Api registers IVisitQrKeyRing on ISecretsProvider).
        services.AddScoped<Features.VisitQr.VisitQrService>();
        services.AddScoped<Features.VisitQr.IVisitQrVerifier, Features.VisitQr.VisitQrVerifier>();
        // WP-VW-W4 (W4-BE-a) — the report v2 (pre-fill, draft, submit, amend, competitor usage).
        services.AddScoped<Features.VisitReport.V2.VisitReportV2Service>();
        // W2-BE-c (C1) — the engine preview behind a tenant-keyed, bounded cache (session version + today + the rep's
        // written visits / reports stamp in the key); the calendar and the reschedule options share it.
        services.AddSingleton<Features.VisitWorkspace.WorkspacePreviewCache>();
        services.AddScoped<Features.VisitWorkspace.EngineWorkspacePlanPreviewSource>();
        services.AddScoped<Features.VisitWorkspace.IWorkspacePlanPreviewSource>(sp => new Features.VisitWorkspace.CachedWorkspacePlanPreviewSource(
            sp.GetRequiredService<Features.VisitWorkspace.EngineWorkspacePlanPreviewSource>(),
            sp.GetRequiredService<Features.VisitWorkspace.WorkspacePreviewCache>(),
            sp.GetRequiredService<Common.ITenantContext>(),
            sp.GetRequiredService<Domain.Repositories.IPlannedVisitRepository>(),
            sp.GetRequiredService<Domain.Repositories.IVisitReportRepository>()));
        // The workspace calendar reuses the W1 execution calendar read as-is (same work status / names / content).
        services.AddScoped<Features.VisitReport.Handlers.QueryHandlers.GetVisitCalendarHandler>();
        // WP-VP-3D — the shared per-doctor period-status reader (bulk reads only) + its batched segment seam.
        services.AddScoped<Features.Segmentation.Resolution.IContactSegmentSetReader,
            Features.Segmentation.Resolution.ContactSegmentSetReader>();
        services.AddScoped<Features.VisitPlanning.TargetStatus.ContactPeriodStatusReader>();

        // WP-VW-W6 W6-BE-b — MOD-0156 Price Lists & Discount Guardrails (Features/Commercial/Pricing): the in-process
        // contracts MOD-0168 consumes (IPriceResolver, IPricingEvaluator, IFxRateReader — pure reads, the arithmetic in
        // Evaluation/ only), the change-log writer, the shared handler contexts, the four-eyes outcome applier + reconciler.
        services.AddScoped<Features.Commercial.Pricing.Evaluation.PriceResolver>();
        services.AddScoped<Features.Commercial.Pricing.Contracts.IPriceResolver>(sp =>
            sp.GetRequiredService<Features.Commercial.Pricing.Evaluation.PriceResolver>());
        services.AddScoped<Features.Commercial.Pricing.Contracts.IPricingEvaluator, Features.Commercial.Pricing.Evaluation.PricingEvaluator>();
        services.AddScoped<Features.Commercial.Pricing.Contracts.IFxRateReader, Features.Commercial.Pricing.Evaluation.FxRateReader>();
        services.AddScoped<Features.Commercial.Pricing.PricingChangeLogWriter>();
        services.AddScoped<Features.Commercial.Sellers.SellerResolver>(); // MOD-0156-FU04 §4.1.1 — shared by the commercial modules
        services.AddScoped<Features.Commercial.Pricing.PriceLists.PriceListCurrencyDefault>();
        services.AddScoped<Features.Commercial.Pricing.PriceLists.PriceListItemWriter>();
        services.AddScoped<Features.Commercial.Pricing.PriceLists.Handlers.CommandHandlers.PriceListCommandContext>();
        services.AddScoped<Features.Commercial.Pricing.PricingRules.Handlers.PricingRuleContext>();
        services.AddScoped<Features.Commercial.Pricing.PricingApprovalOutcomeApplier>();
        services.AddScoped<Features.Commercial.Pricing.PricingApprovalReconciler>();

        // WP-VW-W6 W6-BE-a — MOD-0168 Order Capture (pharmacy pre-order): the shared handler context, the parts reader, the
        // MOD-0156 bridge (its three §4.6 interfaces only), the approval and transmission services, the team scope (the
        // existing territory-subtree resolver, consumed as is).
        services.AddScoped<Features.Commercial.PreOrders.PreOrderContext>();
        services.AddScoped<Features.Commercial.PreOrders.Handlers.CommandHandlers.PreOrderParts>();
        services.AddScoped<Features.Commercial.PreOrders.PreOrderPricing>();
        services.AddScoped<Features.Commercial.PreOrders.PreOrderApprovalService>();
        services.AddScoped<Features.Commercial.PreOrders.PreOrderTransmissionService>();
        services.AddScoped<Features.Commercial.PreOrders.IPreOrderTeamScope, Features.Commercial.PreOrders.TerritoryPreOrderTeamScope>();

        return services;
    }
}
