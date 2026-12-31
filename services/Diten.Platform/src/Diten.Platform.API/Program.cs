using Diten.Platform.Application;
using Diten.Platform.Application.Authorization;
using Diten.Platform.API.Services.BusinessReferenceData;
using Diten.Platform.Infrastructure;
using Diten.Platform.Infrastructure.BackgroundJobs;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Common.Observability;
using Diten.Platform.API.Configuration;
using Diten.Platform.API.Security;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;
using Prometheus;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;

// BL-540 (1) · WP-WF-ENGINE-RECOVERY-01 FIX1 — the operator's one-shot orphan recovery: decided before anything else, and
// the whole run (configuration, services, work) inside its own failure net. See WorkflowOrphanRecoveryOperationalMode.
if (WorkflowOrphanRecoveryOperationalMode.IsRequested(args))
{
    Environment.ExitCode = await WorkflowOrphanRecoveryOperationalMode.RunAsync(args);
    return;
}

// WP-PLT-WORKFLOW-TEMPLATES-01 — the operator's one-shot approval-template install (dry run unless --apply): decided before
// anything else, like the orphan recovery; never run by a normal start. See WorkflowTemplatesOperationalMode.
if (WorkflowTemplatesOperationalMode.IsRequested(args))
{
    Environment.ExitCode = await WorkflowTemplatesOperationalMode.RunAsync(args);
    return;
}

var apiStartupExecutionMode = ApiStartupExecutionMode.Resolve(args);

if (await VerifiedMarketOperationalMode.TryRunAsync(args))
{
    return;
}

var builder = WebApplication.CreateBuilder(args);

// MOD-0033-FU02 §F.3 — Development-only, git-ignored local settings (disposable keys, service-client secret); it
// outranks appsettings.Development.json (and what that file outranks) and nothing the host adds after it — user
// secrets, environment variables and the command line still win. See Configuration/DevelopmentLocalSettings.cs.
Diten.Platform.API.Configuration.DevelopmentLocalSettings.AddDevelopmentLocalSettings(builder.Configuration, builder.Environment);
apiStartupExecutionMode.ValidateResolvedEnvironment(builder.Environment.EnvironmentName);

/*
 * ⚠ HEADER BUDGET RAISED FROM KESTREL'S 32 KB DEFAULT (2026-09-04). The access token carries
 * one claim per permission (AuthService TokenService.cs:50-52) and the tenant admin holds 408,
 * so the JWT is ~21.5 KB. The gateway forwards the caller's headers, so raising the ceiling at
 * the edge alone was NOT enough -- measured: gateway answered 200 while every service behind it
 * still answered 431. Symptom fix; the real repair is to stop shipping permissions as claims.
 */
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestHeadersTotalSize = 64 * 1024;
});


/*
 * ⚠ THE CONTAINER IS CHECKED WHEN THE APP BOOTS, NOT WHEN A USER HITS THE ENDPOINT.
 *
 * Without ValidateOnBuild, an unregistered dependency is discovered the first time somebody resolves the
 * thing that needs it — which for a MediatR handler means the first request to that one endpoint, in
 * whatever environment it happens to reach first. Measured 2026-08-26: the TaskDocumentReferenceFreezer seam
 * was OPTIONAL precisely so this would not happen, and the price was that forgetting the registration
 * silently discarded every document citation the author had entered. The fix was to make the argument
 * required; this line is the other half, and without it "required" only moves the failure from silence to
 * the first request.
 *
 * ValidateScopes is the companion rule: a singleton that captures a scoped service is a bug that shows up as
 * stale tenant data under load, and nowhere earlier.
 */
builder.Host.UseDefaultServiceProvider((context, options) =>
{
    options.ValidateOnBuild = true;
    options.ValidateScopes = true;
});

var observabilityOptions = builder.Configuration
    .GetSection(ObservabilityOptions.SectionName)
    .Get<ObservabilityOptions>() ?? new ObservabilityOptions();
observabilityOptions.Environment = string.IsNullOrWhiteSpace(observabilityOptions.Environment)
    ? builder.Environment.EnvironmentName
    : observabilityOptions.Environment;

if (observabilityOptions.Seq.Enabled
    && string.IsNullOrWhiteSpace(observabilityOptions.Seq.Url)
    && !observabilityOptions.Seq.SafeDisableWhenUrlMissing)
{
    throw new InvalidOperationException("Observability:Seq:Url is required when Observability:Seq:Enabled=true.");
}

builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.With<SensitiveDataLogEventEnricher>()
        .Enrich.WithProperty("ServiceName", observabilityOptions.ServiceName)
        .Enrich.WithProperty("Environment", observabilityOptions.Environment)
        .WriteTo.Console(new JsonFormatter(renderMessage: true));

    if (observabilityOptions.Seq.Enabled && !string.IsNullOrWhiteSpace(observabilityOptions.Seq.Url))
    {
        loggerConfiguration.WriteTo.Seq(
            observabilityOptions.Seq.Url,
            apiKey: string.IsNullOrWhiteSpace(observabilityOptions.Seq.ApiKey)
                ? null
                : observabilityOptions.Seq.ApiKey);
    }
});

builder.Services.AddApplication();
if (apiStartupExecutionMode.RunStartupMaintenance)
{
    builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
}
else
{
    builder.Services.AddInfrastructure(
        builder.Configuration,
        builder.Environment,
        runStartupMaintenance: false);
}
builder.Services.AddTrustedServiceTokenValidation(builder.Configuration);

/*
 * BL-024 Phase 2 — "does the caller hold permission P", answered from the request's claims.
 *
 * Registered HERE and not in Infrastructure because the implementation calls PermissionClaimEvaluator, which
 * lives in this project and owns the canonical + legacy-alias matching the [HasPermission] filter uses.
 * Answering the question anywhere else would mean a second, slightly-different matcher, and field authorization
 * would then disagree with the endpoint guarding the same controller.
 */
builder.Services.AddPeopleSearchRateLimit(); // BL-512 — one named limiter policy, used only by the people search
Diten.Platform.API.AgentWorkItems.AgentWorkItemsRegistration.AddAgentWorkItems(builder.Services); // MOD-0024-FU04 — closed unless switched on, in Development or Test
Diten.Platform.API.AgentWorkItems.AgentWorkItemsRateLimit.AddAgentWorkItemsRateLimit(builder.Services); // MOD-0024-FU04 — 60 calls a minute per tenant and user
builder.Services.AddScoped<Diten.Platform.Application.Contracts.IActorPermissionContext,
    Diten.Platform.API.Security.ClaimsActorPermissionContext>();
// BL-521 — which tenants this request's platform actor may touch, and whether its record confirms a platform
// administrator (read once per request from its administrator record). One registration method, called by the test
// hosts too (FIX1 F8-7): a guard test pins that this line stays here.
Diten.Platform.API.Security.PlatformActorTenantScopeRegistration.AddPlatformActorTenantScope(builder.Services);
builder.Services.AddDitenObservability(
    builder.Configuration,
    builder.Environment,
    healthChecks =>
    {
        healthChecks.AddCheck<MongoDbReadinessHealthCheck>("mongodb", tags: new[] { "ready" });
        healthChecks.AddCheck<Diten.Platform.API.Observability.BusinessReferenceDataProviderReadinessHealthCheck>(
            "business_reference_data_provider",
            tags: new[] { "ready" });
        // MOD-0022 CT-D4 — Degraded (never Unhealthy) when the evidence storage root is unset outside Development.
        healthChecks.AddCheck<Diten.Platform.API.Observability.ESignatureContentStorageHealthCheck>(
            "esign_content_storage",
            tags: new[] { "ready" });
        if (string.Equals(
                builder.Configuration["Eventing:Transport"],
                "RabbitMQ",
                StringComparison.OrdinalIgnoreCase))
        {
            healthChecks.AddCheck<Diten.Platform.API.Observability.RabbitMqReadinessHealthCheck>("rabbitmq", tags: new[] { "ready" });
        }

        var backgroundJobs = builder.Configuration.GetSection("BackgroundJobs");
        if (backgroundJobs.GetValue<bool>("Enabled") || backgroundJobs.GetValue<bool>("DashboardEnabled"))
        {
            healthChecks.AddCheck<Diten.Platform.API.Observability.HangfireStorageReadinessHealthCheck>("hangfire_storage", tags: new[] { "ready" });
        }
    });
Diten.Platform.API.Observability.EventingObservabilityServiceCollectionExtensions.AddEventingObservabilityMetrics(builder.Services);
Diten.Platform.API.Observability.BackgroundJobObservabilityServiceCollectionExtensions.AddBackgroundJobObservabilityMetrics(builder.Services);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        cors => cors
            .SetIsOriginAllowed(_ => true)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

builder.Services.AddControllers();
builder.Services.Configure<ModuleRegistrationCredentialOptions>(
    builder.Configuration.GetSection(ModuleRegistrationCredentialOptions.SectionName));
builder.Services.Configure<VerifiedGskuResolverCredentialOptions>(
    builder.Configuration.GetSection(VerifiedGskuResolverCredentialOptions.SectionName));
builder.Services.Configure<TrustedLegalEntityScopeCredentialOptions>(
    builder.Configuration.GetSection(TrustedLegalEntityScopeCredentialOptions.SectionName));
builder.Services.Configure<VerifiedGskuOperationalProvisioningOptions>(
    builder.Configuration.GetSection(VerifiedGskuOperationalProvisioningOptions.SectionName));
builder.Services.Configure<VerifiedMarketOperationalProvisioningOptions>(
    builder.Configuration.GetSection(VerifiedMarketOperationalProvisioningOptions.SectionName));
builder.Services.Configure<AuditOutboxTemporalStorageMigrationOptions>(
    builder.Configuration.GetSection(AuditOutboxTemporalStorageMigrationOptions.SectionName));
builder.Services.AddOptions<TrustedWorkflowStartAuthorizationOptions>()
    .Bind(builder.Configuration.GetSection(TrustedWorkflowStartAuthorizationOptions.SectionName))
    .ValidateOnStart();
builder.Services.AddScoped<
    Diten.Platform.Application.Features.BusinessReferenceData.Services.IBusinessReferenceDataVerifiedGskuOperationalEligibility,
    DevelopmentBusinessReferenceDataVerifiedGskuOperationalEligibility>();
builder.Services.AddScoped<Diten.Platform.Application.Features.BusinessReferenceData.Services.IBusinessReferenceDataVerifiedMarketOperationalEligibility,
    DevelopmentBusinessReferenceDataVerifiedMarketOperationalEligibility>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IModuleRegistrationCredentialAuthenticator, ModuleRegistrationCredentialAuthenticator>();
builder.Services.AddSingleton<IVerifiedGskuResolverCredentialAuthenticator, VerifiedGskuResolverCredentialAuthenticator>();
builder.Services.AddScoped<IVerifiedGskuResolverJwtTenantContext, VerifiedGskuResolverJwtTenantContext>();
builder.Services.AddScoped<IVerifiedReferenceDataServiceTenantContext, VerifiedReferenceDataServiceTenantContext>();
builder.Services.AddSingleton<ITrustedLegalEntityScopeCredentialAuthenticator, TrustedLegalEntityScopeCredentialAuthenticator>();
builder.Services.AddScoped<ITrustedLegalEntityScopeJwtContext, TrustedLegalEntityScopeJwtContext>();
builder.Services.AddScoped<ITrustedLegalEntityScopeRequestExecutor, TrustedLegalEntityScopeRequestExecutor>();
// MOD-0040-FU02 — the record-code allocate endpoint's gate (consumer credential + forwarded user token).
builder.Services.Configure<TrustedRecordCodeCredentialOptions>(
    builder.Configuration.GetSection(TrustedRecordCodeCredentialOptions.SectionName));
builder.Services.AddSingleton<ITrustedRecordCodeCredentialAuthenticator, TrustedRecordCodeCredentialAuthenticator>();
builder.Services.AddScoped<ITrustedRecordCodeJwtContext, TrustedRecordCodeJwtContext>();
builder.Services.AddScoped<ITrustedRecordCodeRequestExecutor, TrustedRecordCodeRequestExecutor>();
builder.Services.AddSingleton<RecordCodeAllocateRateLimiter>();
builder.Services.AddSingleton<IOrgDataScopeCandidateAvailabilityClassifier, MongoOrgDataScopeCandidateAvailabilityClassifier>();
builder.Services.AddScoped<ITrustedSourceAuditIntentServiceIdentity, TrustedSourceAuditIntentServiceIdentity>();
builder.Services.AddSingleton<Diten.Platform.API.Models.Audit.TrustedSourceAuditIntentRequestParser>();
builder.Services.AddScoped<ITrustedSourceAuditIntentRequestExecutor, TrustedSourceAuditIntentRequestExecutor>();
builder.Services.AddSingleton<Diten.Platform.API.Models.Workflow.TrustedWorkflowConsumerRequestParser>();
builder.Services.AddScoped<ITrustedWorkflowConsumerRequestExecutor, TrustedWorkflowConsumerRequestExecutor>();
builder.Services.AddSingleton<ConfiguredTrustedWorkflowStartAuthorizationPolicy>();
builder.Services.AddSingleton<Microsoft.Extensions.Options.IValidateOptions<TrustedWorkflowStartAuthorizationOptions>,
    TrustedWorkflowStartAuthorizationOptionsValidator>();
builder.Services.AddSingleton<
    Diten.Platform.Application.Features.Workflow.Services.ITrustedWorkflowStartAuthorizationPolicy>(
    services => services.GetRequiredService<ConfiguredTrustedWorkflowStartAuthorizationPolicy>());
// MOD-0262-FU01 DL-2 — trusted document repository consumer (closed list validated at start-up, executor, refusal records).
builder.Services.AddTrustedDocumentRepositoryConsumer(builder.Configuration);

// AG-STEP-011 / MOD-0018-FU14 Group B — self-explain observer (API-layer; reuses the API-layer PermissionClaimEvaluator).
builder.Services.AddScoped<Diten.Platform.API.Observability.ICorrelationContext, Diten.Platform.API.Observability.CorrelationContext>();
builder.Services.AddScoped<Diten.Platform.API.Authorization.Explain.ISelfAccessExplainService, Diten.Platform.API.Authorization.Explain.SelfAccessExplainService>();
// The Development API-serving profile omits only startup maintenance/provisioning workers. Request-time
// authentication, tenant isolation, authorization, BRD readiness, audit/outbox and eventing remain registered.
// Main sync 2026-10-13: main's MOD-0022 E5W2 signable-action registration worker is a provisioning worker — it joined
// that list (ApiStartupExecutionMode); its CT-D4 storage warning only logs, so it stays here for every profile.
apiStartupExecutionMode.AddApiStartupMaintenanceServices(builder.Services);
// MOD-0022 CT-D4 — one startup warning when the e-signature evidence storage root is unset outside Development.
builder.Services.AddHostedService<Diten.Platform.API.Observability.ESignatureContentStorageStartupWarning>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<Diten.Platform.API.Middleware.GlobalExceptionHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Diten Platform",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Bearer token. Example: Bearer <token>"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
    c.AddSecurityDefinition("X-Tenant-Id", new OpenApiSecurityScheme
    {
        Name = "X-Tenant-Id",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Multi-tenant GUID."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "X-Tenant-Id"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

if (args.Any(argument => string.Equals(
        argument,
        "--run-audit-outbox-temporal-storage-migration",
        StringComparison.Ordinal)))
{
    var options = builder.Configuration
        .GetSection(AuditOutboxTemporalStorageMigrationOptions.SectionName)
        .Get<AuditOutboxTemporalStorageMigrationOptions>()
        ?? new AuditOutboxTemporalStorageMigrationOptions();
    options.Validate(builder.Environment.EnvironmentName);

    await using var migrationScope = app.Services.CreateAsyncScope();
    await migrationScope.ServiceProvider
        .GetRequiredService<Diten.Platform.Infrastructure.Persistence.Migrations.AuditOutboxTemporalStorageMigrationRunner>()
        .RunAsync(
            options.MigrationId,
            options.TargetVersion,
            options.BatchSize,
            TimeSpan.FromSeconds(options.LeaseDurationSeconds),
            options.LeaseOwner,
            options.ActivateScalarClaims,
            options.SelectedIndexName);
    return;
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors("AllowAllOrigins");
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    options.GetLevel = (httpContext, elapsed, ex) => ex is not null
        ? LogEventLevel.Error
        : httpContext.Response.StatusCode >= StatusCodes.Status500InternalServerError
            ? LogEventLevel.Error
            : LogEventLevel.Information;
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("ServiceName", observabilityOptions.ServiceName);
        diagnosticContext.Set("Environment", observabilityOptions.Environment);
        diagnosticContext.Set("CorrelationId", httpContext.TraceIdentifier);
        diagnosticContext.Set("RequestPath", httpContext.Request.Path.Value ?? string.Empty);
        diagnosticContext.Set("StatusCode", httpContext.Response.StatusCode);
        diagnosticContext.Set("TraceId", System.Diagnostics.Activity.Current?.TraceId.ToString());
    };
});

if (observabilityOptions.Metrics.Enabled)
{
    app.UseHttpMetrics();
}

app.UsePlatformAccessPipeline(); // BL-512 FIX1 — authentication → tenant → authorization → rate limiter, in that order (Security/PlatformAccessPipeline.cs)
app.UsePlatformHangfireDashboard(app.Configuration);

app.MapHealthChecks(observabilityOptions.Health.LivePath, new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = registration => registration.Tags.Contains("live"),
    ResponseWriter = HealthCheckResponseWriter.WriteSanitizedAsync
}).AllowAnonymous();

app.MapHealthChecks(observabilityOptions.Health.ReadyPath, new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = registration => registration.Tags.Contains("ready"),
    ResponseWriter = HealthCheckResponseWriter.WriteSanitizedAsync
}).AllowAnonymous();

app.MapHealthChecks(observabilityOptions.Health.Path, new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = HealthCheckResponseWriter.WriteSanitizedAsync
}).AllowAnonymous();

if (observabilityOptions.Metrics.Enabled)
{
    app.MapMetrics(observabilityOptions.Metrics.Path).AllowAnonymous();
}

app.MapControllers();

app.Run();

public partial class Program
{
}
