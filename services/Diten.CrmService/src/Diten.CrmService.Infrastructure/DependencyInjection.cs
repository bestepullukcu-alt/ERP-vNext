using MassTransit;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.ReferenceValidation;
using Diten.CrmService.Application.Features.Account;
using Diten.CrmService.Infrastructure.Audit;
using Diten.CrmService.Infrastructure.Authorization;
using Diten.CrmService.Infrastructure.Middleware;
using Diten.CrmService.Infrastructure.ReferenceValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.CrmService.Infrastructure;

/// <summary>
/// CRM infrastructure wiring (MOD-0149-PREREQ scaffold): tenant context (server-side resolve),
/// HttpContext accessor and the generic permission-authorization plumbing so future MOD-0149
/// endpoints can be guarded with <c>[HasPermission("crm.account....")]</c>. NO Account/CRM business
/// adapters, audit clients or permission seed are registered here.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddHttpContextAccessor();
        // MOD-0150 FU07 — provenance actor (CreatedBy/UpdatedBy) resolved from the caller principal, never a payload.
        services.AddScoped<IActorContext, HttpActorContext>();
        // WP-VP-2 (B-1) — caller resource + permission seam for visit ownership (planned visits, sessions, reports).
        services.AddScoped<ICallerScope, HttpCallerScope>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddScoped<Application.Features.Territory.ITerritoryLifecycleAuditPublisher,
            Audit.LoggingTerritoryLifecycleAuditPublisher>();

        // MOD-0021 audit seam. Default is the structured-logging seam; set Crm:Audit:Mode=http to forward
        // Account/Contact/import/export events to the governed audit append contract over the Gateway (fail-soft).
        if (string.Equals(configuration["Crm:Audit:Mode"], "http", StringComparison.OrdinalIgnoreCase))
        {
            services.AddHttpClient<HttpCrmAuditPublisher>();
            services.AddScoped<IAccountAuditPublisher>(sp => sp.GetRequiredService<HttpCrmAuditPublisher>());
            services.AddScoped<Application.Features.Contact.IContactAuditPublisher>(sp => sp.GetRequiredService<HttpCrmAuditPublisher>());
            // SCMM-09 audit bundle — concept graph events forwarded with SourceModule "MOD-0162".
            services.AddScoped<Application.Features.Knowledge.Concept.IKnowledgeConceptAuditPublisher>(
                sp => sp.GetRequiredService<HttpCrmAuditPublisher>());
            // SCMM-12 audit — claim / composition events forwarded with SourceModule "MOD-0363" (formerly CAND-CAP-0011).
            services.AddScoped<Application.Features.ContentComposition.IContentCompositionAuditPublisher>(
                sp => sp.GetRequiredService<HttpCrmAuditPublisher>());
            // WP-VW-W3L — the visit evidence scope writes, forwarded with SourceModule "MOD-0155".
            services.AddScoped<Application.Features.VisitEvidence.IVisitEvidenceAuditPublisher>(
                sp => sp.GetRequiredService<HttpCrmAuditPublisher>());
        }
        else
        {
            services.AddScoped<IAccountAuditPublisher, LoggingAccountAuditPublisher>();
            services.AddScoped<Application.Features.Contact.IContactAuditPublisher, LoggingContactAuditPublisher>();
            // SCMM-09 audit bundle — structured-logging fallback for concept graph events.
            services.AddScoped<Application.Features.Knowledge.Concept.IKnowledgeConceptAuditPublisher,
                LoggingKnowledgeConceptAuditPublisher>();
            // SCMM-12 audit — structured-logging fallback for claim / composition events.
            services.AddScoped<Application.Features.ContentComposition.IContentCompositionAuditPublisher,
                LoggingContentCompositionAuditPublisher>();
            // WP-VW-W3L — structured-logging fallback for the visit evidence scope writes.
            services.AddScoped<Application.Features.VisitEvidence.IVisitEvidenceAuditPublisher, LoggingVisitEvidenceAuditPublisher>();
        }

        // SCMM-11 (MOD-0363, formerly CAND-CAP-0011) — eligibility gate: the in-process port (thin over the resolver query) and the RM4
        // evaluation-log writer (structured-logging default; a durable/audit sink is a follow).
        services.AddScoped<Application.Features.ContentComposition.Eligibility.IEligibilityEvaluationPort,
            Application.Features.ContentComposition.Eligibility.EligibilityEvaluationPort>();
        services.AddScoped<Application.Features.ContentComposition.Eligibility.IEligibilityEvaluationLogWriter,
            ContentComposition.LoggingEligibilityEvaluationLogWriter>();

        // MOD-0150 FU05 — read-only consent/preference seam. Default is the no-op reader (MOD-0164 not built yet);
        // it fabricates no consent state and makes no network call. A config-gated HTTP reader replaces it when MOD-0164 ships.
        services.AddScoped<Application.Features.ConsentPreference.IContactConsentPreferenceReader,
            ConsentPreference.NullContactConsentPreferenceReader>();

        // WP-KP-3 — the knowledge path revision archive PDF (PDFsharp/MigraDoc; stateless). WP-KP-4 retired the content
        // set renderer. The artifact store is a typed Gateway client that forwards the caller's token to the
        // MOD-0262-FU01 document repository (fail-closed: a store failure fails the render). FU01 is consumed as-is.
        services.AddSingleton<
            Application.Features.Knowledge.Path.Release.IKnowledgePathRevisionRenderer,
            ContentComposition.Rendering.PdfSharpKnowledgePathRevisionRenderer>();
        services.AddHttpClient<Application.Common.Artifacts.IContentArtifactStore, Artifacts.HttpContentArtifactStore>();
        // WP-VW-W3 (BE-a, K-W3) — the visit evidence (photo, signature) in the document repository, scope CrmVisitEvidence,
        // as the signed-in user (the Platform's scoped keys decide). Fail-closed store, never-throwing compensation.
        services.AddHttpClient<Application.Common.Artifacts.IVisitEvidenceStore, Artifacts.HttpVisitEvidenceStore>();

        // MOD-0167 FU02 - class-X criterion VALUE proof (MDM global product / product / brand) over the Gateway.
        // Deliberately cacheless, 3s budget, one transient retry; 404 makes the rule un-authorable (400) and an
        // unreachable dependency is a 503 with nothing persisted. It never derives membership.
        services.AddHttpClient<
            Application.Features.Segmentation.Catalog.ISegmentProductReferenceValidator,
            Segmentation.MdmSegmentProductReferenceValidator>();

        // MOD-0167 FU04 - the same fail-closed profile for the StrategyTemplate product/SKU bindings (MDM
        // GlobalProduct + Gsku) over the Gateway. Cacheless, 3s budget, one transient retry; 404 makes the binding
        // un-authorable (400) and an unreachable dependency is a 503 with nothing persisted. No brand path exists here
        // (D-BRAND) and product-to-SKU containment is deliberately NOT checked (D-SKU-LINK).
        services.AddHttpClient<
            Application.Features.StrategyTemplate.Binding.IStrategyTemplateProductReferenceValidator,
            StrategyTemplate.MdmStrategyTemplateReferenceValidator>();

        // WP-VP-4G (F4-4) - product NAMES for read models over the same MDM selector the play editor reads; one bulk read
        // per call, fail-open (no name ⇒ the code is shown; a plan read never fails on it).
        services.AddHttpClient<Application.Common.IProductNameReader, StrategyTemplate.MdmProductNameReader>();
        // WP-VW-W4 (W4-BE-a) — the MDM competitor products (report lookup, proposals, merged survivors) with the caller's token.
        services.AddHttpClient<Application.Features.VisitReport.V2.IMdmCompetitorClient, Mdm.GatewayMdmCompetitorClient>();
        // WP-VW-W6 W6-BE-b — MOD-0156: product-master v1.1 SKU reads and the MDM legal entity (Gateway, caller token, fail
        // closed), the price file parser (xlsx / csv, never stored) and the publication workflow template (W6-CFG creates it).
        services.AddHttpClient<Application.Features.Commercial.Pricing.IPricingSkuDirectory, Commercial.MdmPricingSkuDirectory>();
        services.AddHttpClient<Application.Features.Commercial.Pricing.IPricingLegalEntityDirectory, Commercial.MdmPricingLegalEntityDirectory>();
        services.AddSingleton<Application.Features.Commercial.Pricing.IPriceListFileParser, Commercial.PriceListFileParser>();
        services.AddSingleton<Application.Features.Commercial.Pricing.IPricingApprovalSettings, Commercial.ConfigurationPricingApprovalSettings>();
        // MOD-0156-FU03 — the write gate of the rules' destination country, distributor and cost bearer; closed unless set to true.
        services.AddSingleton<Application.Features.Commercial.Pricing.IPricingScopedRuleSettings, Commercial.ConfigurationPricingScopedRuleSettings>();
        // WP-VW-W6 W6-BE-a — MOD-0168: MDM (seller legal entity, SKUs) and Platform line managers through the Gateway with the
        // caller's token; the e-mail events and the depot transmission stay unwired until W6-BE-c (log line / "deferred").
        // MOD-0168-FU02 — the gate of choosing the distributor's price list; closed unless set to true.
        services.AddSingleton<Application.Features.Commercial.PreOrders.IPreOrderPriceSourceSettings, Commercial.ConfigurationPreOrderPriceSourceSettings>();
        services.AddHttpClient<Application.Features.Commercial.PreOrders.IPreOrderMdmDirectory, Commercial.MdmPreOrderDirectory>();
        services.AddHttpClient<Application.Features.Commercial.PreOrders.IPreOrderLineManagerReader, Commercial.PlatformPreOrderLineManagerReader>();
        // WP-VW-W6 W6-BE-c1 — the seven pre-order e-mails through the Platform's internal dispatch (the W5 client), the links,
        // and the transmission frame (the document producer below, W6-BE-c2, switches it on). The scheduler retries failed
        // transmissions and takes the approved orders that never had an attempt.
        services.AddScoped<Application.Features.Commercial.PreOrders.PlatformPreOrderNotifier>();
        services.AddScoped<Application.Features.Commercial.PreOrders.IPreOrderNotifier>(sp =>
            sp.GetRequiredService<Application.Features.Commercial.PreOrders.PlatformPreOrderNotifier>());
        services.AddScoped<Application.Features.Commercial.PreOrders.IPreOrderTransmissionMailer>(sp =>
            sp.GetRequiredService<Application.Features.Commercial.PreOrders.PlatformPreOrderNotifier>());
        services.AddScoped<Application.Features.Commercial.PreOrders.IPreOrderTransmitter, Application.Features.Commercial.PreOrders.PreOrderTransmitter>();
        // WP-VW-W6 W6-BE-c2 — the depot document: one template (PDF + preview), MOD-0262 through the Platform's internal door
        // (no user token), and the producer — registering it switches the transmission ON.
        services.AddSingleton<Application.Features.Commercial.PreOrders.IPreOrderDocumentRenderer, Commercial.PreOrderDocumentRenderer>();
        services.AddHttpClient<Application.Features.Commercial.PreOrders.IPreOrderDocumentStore, Commercial.PlatformPreOrderDocumentStore>();
        services.AddSingleton<Application.Features.Commercial.PreOrders.IPreOrderDocumentSettings, Commercial.ConfigurationPreOrderDocumentSettings>();
        services.AddScoped<Application.Features.Commercial.PreOrders.IPreOrderDocumentProducer, Application.Features.Commercial.PreOrders.PreOrderDocumentProducer>();
        services.AddSingleton<Application.Features.Commercial.PreOrders.IPreOrderLinks, Commercial.ConfigurationPreOrderLinks>();
        services.AddHostedService<Commercial.PreOrderTransmissionHostedService>();
        // MOD-0162-FU06 — the file of a published content: its bytes from the Platform's internal version endpoint (service
        // identity), and the version an author binds on save from the Platform's user endpoints (the author's own token).
        // Neither follows a redirect: the internal key and the author's token go to the configured address only.
        services.AddHttpClient<Application.Features.Knowledge.Content.IControlledDocumentFileReader, Knowledge.PlatformControlledDocumentFileReader>()
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddHttpClient<Application.Features.Knowledge.Content.IKnowledgeFileVersionResolver, Knowledge.GatewayKnowledgeFileVersionResolver>()
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        // WP-VW-W6 W6-BE-c1 (decision B) — the external recipients' language (W5 mailboxes + W6 depot / pharmacy): ONE resolver.
        services.AddScoped<ILegalEntityCountryReader, Commercial.MdmLegalEntityCountryReader>();
        services.AddScoped<IExternalRecipientLanguageResolver, ExternalRecipientLanguageResolver>();
        services.AddSingleton<Application.Features.Commercial.PreOrders.IPreOrderApprovalSettings, Commercial.ConfigurationPreOrderApprovalSettings>();

        // MOD-0165 FU07 - the CyclePeriod legal-entity scope. Same fail-closed profile as the working calendar's own
        // validator and MOD-0167 FU02's: cacheless, 3s budget, one transient retry, always through the Gateway. It runs
        // BEFORE any insert, so 404 / not-referenceable is a 400 and an unreachable MDM is a 503 with nothing written.
        // A third copy on purpose - the three live in different services, and sharing a library would couple CrmService
        // to Platform.
        services.AddHttpClient<
            Application.Features.CyclePeriod.Services.ICyclePeriodLegalEntityValidator,
            CyclePeriod.MdmCyclePeriodLegalEntityValidator>();

        // The authoring lookup behind the scope selector. Deliberately separate from the validator above: choosing an
        // option never substitutes for proving the reference at save time.
        services.AddHttpClient<
            Application.Features.CyclePeriod.Read.ICyclePeriodLegalEntityCatalog,
            CyclePeriod.MdmCyclePeriodLegalEntityCatalog>();

        // The narrow READ window onto MOD-0151 Territory that the business-unit picker needs. Registering this seam -
        // rather than letting a CyclePeriod handler take ITerritoryModelRepository - is what makes "FU07 never writes
        // to Territory" structural instead of a convention.
        services.AddScoped<
            Application.Features.CyclePeriod.Read.ITerritoryBusinessUnitCatalog,
            CyclePeriod.TerritoryBusinessUnitCatalog>();

        // MOD-0155 FU06 - the READ-ONLY working-day seam onto MOD-0362 (formerly CAND-CAP-0010 / CAND-CAP-0008). Same fail-closed transport profile as
        // the validators above (cacheless, 3s budget, one transient retry, always through the Gateway), but a
        // deliberately different failure MEANING: this is a calculation input rather than a write proof, so an
        // unreachable calendar makes the ESTIMATE unavailable and never blocks authoring a capacity.
        // It targets /api/platform/working-calendars/overrides/resolve, NOT the country-layer /resolve: the latter is
        // an admin path the Gateway 400s on X-Tenant-Id and 403s for tenant tokens (see the class comment).
        services.AddHttpClient<
            Application.Features.CycleCapacity.Read.IWorkingDayCounter,
            CycleCapacity.WorkingCalendarWorkingDayCounter>();

        // WP-VW-W3L (K-L8) - the reps' Platform primary seats (legal entity layer): the same fail-soft transport profile,
        // through the Gateway with the caller's token; every failure = "platform-unavailable", never a blocked start.
        services.AddHttpClient<
            Application.Features.VisitEvidence.IOrganizationSeatReader,
            VisitEvidence.PlatformOrganizationSeatReader>();

        // MOD-0149-FU02 (§3.5) - a read-all holder's company countries: the Platform seat above, then MDM
        // GET api/legal-entities through the Gateway with the caller's token (fail closed: could not ask = 503).
        services.AddHttpClient<
            Application.Features.Account.Visibility.ICompanyCountryReader,
            AccountVisibility.MdmCompanyCountryReader>();

        // WP-VW-W5 (K-N1 / K-N7) - the Platform internal event dispatch (directly to the Platform with the internal API key,
        // no user token: the scheduler sends without a request), the e-mail links, and the CRM notification scheduler
        // (Crm:Notifications:Enabled=false turns it off).
        services.AddHttpClient<
            Application.Features.VisitNotifications.IPlatformNotificationClient,
            VisitNotifications.PlatformNotificationClient>();
        services.AddSingleton<Application.Features.VisitNotifications.IVisitNotificationLinks, VisitNotifications.ConfigurationVisitNotificationLinks>();
        services.AddHostedService<VisitNotifications.VisitNotificationHostedService>();

        // WP-VP-FIX-1 - the same door + transport, per-day op is-working-day: the visit planner's non-working days.
        services.AddHttpClient<
            Application.Features.CycleCapacity.Read.IWorkingDayChecker,
            CycleCapacity.WorkingCalendarWorkingDayCounter>();

        // MOD-0155 FU06 - the configured capacity defaults (8h day, interim FTE average). Singleton: configuration is
        // read once at startup, and the values are then COPIED onto each new capacity so an old estimate stays
        // reproducible after a setting changes.
        services.AddSingleton<
            Application.Features.CycleCapacity.Services.ICycleCapacityDefaultsProvider,
            CycleCapacity.ConfigurationCycleCapacityDefaultsProvider>();

        // MOD-0155 FU03 — the configured route-optimization placeholders (09:00–18:00 field day + lunch, road factor,
        // assumed field speed). Singleton: configuration is read once at startup. NOT derived from CycleCapacity
        // (DailyWorkMinutes has no start/end/lunch structure); HR/MOD-0288 is the additive future source (D-WORKINGHOURS).
        services.AddSingleton<
            Application.Features.RouteOptimization.IRouteOptimizationDefaultsProvider,
            RouteOptimization.ConfigurationRouteOptimizationDefaultsProvider>();

        // WP-CL-BE-1 (claims v2) — the coverage matrix "expiring" window (Crm:Claims:ExpiringWindowDays, default 60).
        services.AddSingleton<
            Application.Features.ContentComposition.Claims.IClaimCoverageSettings,
            ContentComposition.ConfigurationClaimCoverageSettings>();

        // WP-CL-BE-4 — claims approval via MOD-0023: template codes / reconcile window (Crm:Claims:Workflow), the
        // Gateway workflow client (caller's token + tenant forwarded, never a service token), the single outcome
        // applier and reconcile-on-read, and the completion-event consumer (only when Eventing:Transport=RabbitMQ).
        services.AddSingleton<
            Application.Features.ContentComposition.Claims.IClaimWorkflowSettings,
            ContentComposition.ConfigurationClaimWorkflowSettings>();
        services.AddHttpClient<
            Application.Features.ContentComposition.Claims.IClaimWorkflowClient,
            Workflow.GatewayClaimWorkflowClient>(client => client.Timeout = TimeSpan.FromSeconds(15));
        services.AddScoped<Application.Features.ContentComposition.Claims.ClaimReviewOutcomeApplier>();
        // WP-KP-2 — knowledge path MLR review: its template / reconcile configuration (Crm:KnowledgePaths:Workflow) and the
        // decision calls (tasks/mine, approve / reject with comment, history) on the SAME Gateway client (caller's token).
        services.AddSingleton<
            Application.Features.Knowledge.Path.Review.IKnowledgePathReviewSettings,
            Workflow.ConfigurationKnowledgePathReviewSettings>();
        // WP-KP-5a — the Regulatory round of the safety text / country legal profile (Crm:RegulatoryTexts:Workflow).
        services.AddSingleton<
            Application.Features.Knowledge.Regulatory.IRegulatoryTextReviewSettings,
            Workflow.ConfigurationRegulatoryTextReviewSettings>();
        // WP-VW-W3 (W3-BE-c) — the objection answer / evidence exception templates (Crm:ObjectionResponses:Workflow,
        // Crm:VisitEvidenceExceptions:Workflow) on the SAME Gateway workflow client.
        services.AddSingleton<
            Application.Features.Approvals.IAuthoringApprovalSettings,
            Workflow.ConfigurationAuthoringApprovalSettings>();
        // WP-VW-W4 (W4-BE-c) — the Concept Graph type codes of the indication / patient profile nodes (tenant data).
        services.AddSingleton<
            Application.Features.DoctorInsights.IDoctorInsightsSettings,
            Workflow.ConfigurationDoctorInsightsSettings>();
        services.AddScoped<Application.Features.Knowledge.Path.Review.IWorkflowDecisionClient>(sp =>
            (Application.Features.Knowledge.Path.Review.IWorkflowDecisionClient)
            sp.GetRequiredService<Application.Features.ContentComposition.Claims.IClaimWorkflowClient>());
        services.AddScoped<Application.Features.ContentComposition.Claims.ClaimReviewReconciler>();
        AddClaimWorkflowEventing(services, configuration);

        // WP-CL-BE-5 — claim evidence via MOD-0031: the Gateway evidence client (caller's token + tenant, the BE-4
        // pattern) and the read-time evidence reviewer (approved + changed document → review-required).
        services.AddHttpClient<
            Application.Features.ContentComposition.Claims.IClaimEvidenceClient,
            Evidence.GatewayClaimEvidenceClient>(client => client.Timeout = TimeSpan.FromSeconds(15));
        services.AddScoped<Application.Features.ContentComposition.Claims.ClaimEvidenceReviewer>();

        // WP-SEG-DETAILS6 — S2S display-name reader onto AuthService's internal/users/display-names endpoint. It resolves
        // the segment timeline's CreatedBy/ActivatedBy/UpdatedBy provenance ids to display names in ONE bulk call, using
        // the shared internal API key (a direct call: the internal endpoints are NOT behind the Gateway JWT surface).
        // Fail-closed — an unconfigured/unreachable AuthService leaves the names absent and the read still succeeds.
        services.Configure<Auth.AuthServiceOptions>(configuration.GetSection(Auth.AuthServiceOptions.SectionName));
        services.AddHttpClient<
            Application.Common.IUserDisplayNameResolver,
            Auth.AuthUserDisplayNameClient>();

        // WP-BRD-TENANT-CRM-SETS — set codes the Platform does not list as consumable, remembered per process.
        services.AddSingleton<ConsumableReferenceSetRouting>();
        services.AddHttpClient<IReferenceDataValidator, GatewayReferenceDataValidator>();
        // MOD-0150 FU04 — the same Gateway validator also reads per-value attributes (relationship-type metadata).
        services.AddScoped<Application.Common.ReferenceValidation.IReferenceMetadataReader>(
            sp => (Application.Common.ReferenceValidation.IReferenceMetadataReader)sp.GetRequiredService<IReferenceDataValidator>());
        // MOD-0150 Import/Export Task 1 — and the whole published value list, for the workbook ReferenceData helper
        // sheet + in-cell dropdowns. Same Gateway consumer; no CRM local seed.
        services.AddScoped<Application.Common.ReferenceValidation.IReferenceDataCatalogReader>(
            sp => (Application.Common.ReferenceValidation.IReferenceDataCatalogReader)sp.GetRequiredService<IReferenceDataValidator>());

        return services;
    }

    // WP-CL-BE-4 — the AuthService AddEntitlementEventing pattern. Transport=InMemory (default) ⇒ MassTransit is NOT
    // registered at all, so a host without a broker starts exactly as before. RabbitMQ (same broker as Platform) ⇒ the
    // claim-outcome consumer binds to Platform's EventTransportMessage exchange.
    private static void AddClaimWorkflowEventing(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<Eventing.CrmEventingOptions>(configuration.GetSection(Eventing.CrmEventingOptions.SectionName));
        var options = configuration.GetSection(Eventing.CrmEventingOptions.SectionName).Get<Eventing.CrmEventingOptions>()
                      ?? new Eventing.CrmEventingOptions();
        if (!options.UseRabbitMq)
        {
            return;
        }

        services.AddMassTransit(x =>
        {
            x.AddConsumer<Eventing.ClaimWorkflowOutcomeConsumer>();
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(options.Host, options.Port, options.VirtualHost, h =>
                {
                    h.Username(options.Username);
                    h.Password(options.Password);
                    if (options.UseTls)
                    {
                        h.UseSsl(s => s.Protocol = System.Security.Authentication.SslProtocols.Tls12);
                    }
                });

                cfg.UseMessageRetry(r => r.Exponential(
                    options.RetryCount,
                    TimeSpan.FromSeconds(options.InitialRetryDelaySeconds),
                    TimeSpan.FromSeconds(options.MaxRetryDelaySeconds),
                    TimeSpan.FromSeconds(options.InitialRetryDelaySeconds)));
                cfg.ConfigureEndpoints(context);
            });
        });
    }

    public static IApplicationBuilder UseTenantResolution(this IApplicationBuilder app)
    {
        app.UseMiddleware<TenantResolutionMiddleware>();
        return app;
    }
}
