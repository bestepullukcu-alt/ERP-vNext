using Diten.BuildingBlocks.CentralAudit;
using Diten.SupplyChainService.Api.CentralAudit;
using Diten.SupplyChainService.Api.Features.Loads;
using Diten.SupplyChainService.Application.Features.Loads;
using Diten.SupplyChainService.Persistence.Features.Loads;
using Diten.SupplyChainService.Infrastructure.Features.Loads;
using Diten.SupplyChainService.Api.Features.Carriers;
using Diten.SupplyChainService.Api.Features.Returns;
using Diten.SupplyChainService.Api.Features.Claims;
using Diten.SupplyChainService.Api.Features.CapacityPlans;
using Diten.SupplyChainService.Api.Features.SupplierPerformance;
using Diten.SupplyChainService.Application.Features.SupplierPerformance;
using Diten.SupplyChainService.Persistence.Features.SupplierPerformance;
using Diten.SupplyChainService.Infrastructure.Features.SupplierPerformance;
using Diten.SupplyChainService.Application.Features.Carriers;
using Diten.SupplyChainService.Persistence.Features.Carriers;
// Q271/Q272 (2026-10-03): composing Returns (MOD-0186) and Claims (MOD-0187).
using Diten.SupplyChainService.Application.Features.Returns;
using Diten.SupplyChainService.Persistence.Features.Returns;
using Diten.SupplyChainService.Infrastructure.Features.Returns;
using Diten.SupplyChainService.Application.Features.Claims;
using Diten.SupplyChainService.Persistence.Features.Claims;
using Diten.SupplyChainService.Infrastructure.Features.Claims;
using Diten.SupplyChainService.Infrastructure.Common;
using System.Text;
using Diten.BuildingBlocks.Security.Secrets;
using System.Text.Json.Serialization;
using Diten.SupplyChainService.Api.Middleware;
using Diten.SupplyChainService.Api.Composition;
using Diten.SupplyChainService.Api.Features.SandopPlans;
using Diten.SupplyChainService.Persistence.Features.SandopPlans;
using Diten.SupplyChainService.Persistence.Features.CapacityPlans;
using SandopDomain = Diten.SupplyChainService.Domain.Features.SandopPlans;
using SandopInfra = Diten.SupplyChainService.Infrastructure.Features.SandopPlans;
using CapacityDomain = Diten.SupplyChainService.Domain.Features.CapacityPlans;
using CapacityInfra = Diten.SupplyChainService.Infrastructure.Features.CapacityPlans;
using Diten.SupplyChainService.Api.Logging;
using Diten.SupplyChainService.Api.ModuleRegistration;
using Diten.SupplyChainService.Application;
using Diten.SupplyChainService.Application.Common;
using Diten.SupplyChainService.Persistence;
using Diten.SupplyChainService.Infrastructure.Eventing;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.IdentityModel.Tokens;
using MediatR;
using System.Reflection;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestHeadersTotalSize = 64 * 1024);
// Render only the three trace properties; never {Properties}, which would also print request paths and scope values.
builder.Services.AddHttpContextAccessor();
builder.Host.UseSerilog((context, services, logger) => logger.MinimumLevel.Information().Enrich.FromLogContext()
    .Enrich.With(new CorrelationIdEnricher(services.GetRequiredService<IHttpContextAccessor>()))
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} CorrelationId={CorrelationId} TenantId={TenantId} LegalEntityId={LegalEntityId}{NewLine}{Exception}"));
string Required(string key) => !string.IsNullOrWhiteSpace(builder.Configuration[key]) ? builder.Configuration[key]! : throw new InvalidOperationException(key + " is required.");
var secret = Required("JwtSettings:Secret");
if (Encoding.UTF8.GetByteCount(secret) < 32) throw new InvalidOperationException("JWT signing secret must be at least 32 bytes.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = Required("JwtSettings:Issuer"),
        ValidAudience = Required("JwtSettings:Audience"),
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
        ClockSkew = JwtValidationDefaults.ClockSkew,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
    };
});
builder.Services.AddAuthorization();
// G4 (Wave 6.1): S&OP/Capacity are composed only where a demand source exists — see DemandConsumerComposition.
var demandSeed = DemandConsumerComposition.SeedFor(builder.Configuration, builder.Environment);
builder.Services.AddApplication(includeDemandConsumers: demandSeed is not null);
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddCarrierPersistence();
builder.Services.AddLoadPersistence();
builder.Services.AddHttpClient<ILoadReferenceReader, LoadReferenceReader>(client => client.Timeout = TimeSpan.FromSeconds(5));
// Q271/Q272 (2026-10-03): Returns (MOD-0186) and Claims (MOD-0187) were written, tested and
// unreachable — Program.cs composed only Carriers and Loads, so DependencyInjection.cs had to exclude
// their handlers from MediatR or container validation would fail at builder.Build() and take
// Shipments, Carriers and Loads down with it (Q217, Q232, Q236). Their persistence registrations
// already registered everything except the reference reader, which lives in Infrastructure and so
// cannot be registered from Persistence (Q220). These four lines follow the Loads pattern above.
// MOD-0183 DL-1 (§23): the dispatch issue posts to INVENTORY through the Gateway (Inventory:ReferenceBaseUrl, the existing
// reference-base-URL pattern, no new port) with the caller's token; the lease is the request timeout + 30 s.
var inventoryTimeout = TimeSpan.FromSeconds(int.TryParse(builder.Configuration["Inventory:RequestTimeoutSeconds"], out var inventorySeconds) && inventorySeconds > 0 ? inventorySeconds : 10);
builder.Services.AddSingleton(new Diten.SupplyChainService.Application.Features.Shipments.Dispatch.DispatchOptions(inventoryTimeout));
builder.Services.AddHttpClient<Diten.SupplyChainService.Application.Features.Shipments.Dispatch.IInventoryMovementClient,
    Diten.SupplyChainService.Infrastructure.Features.Shipments.InventoryMovementClient>(client => client.Timeout = inventoryTimeout);
builder.Services.AddReturnPersistence();
builder.Services.AddHttpClient<IReturnReferenceReader, ReturnReferenceReader>(client => client.Timeout = TimeSpan.FromSeconds(5));
builder.Services.AddClaimPersistence();
builder.Services.AddHttpClient<IClaimReferenceReader, ClaimReferenceReader>(client => client.Timeout = TimeSpan.FromSeconds(5));
// MOD-0147 DL-1 (owner decision D2, 2026-10-26: the MVP-6 CT is the single writer of this composition). Supplier evaluations
// read Procurement's eligibility (SUPPLIER 1.3.0) through the Gateway with the caller's token (SupplierPerformance:SupplierBaseUrl,
// the reference-base-URL pattern, no new port). No manifest provider, no catalog permission and no Gateway route here: they ship
// with the enabling change (pack §0.0, F-1); EnforcedPermissionDeclarationGuardTests carries the KnownWithoutProvider entry.
builder.Services.AddSupplierPerformancePersistence();
builder.Services.AddHttpClient<ISupplierEligibilityReader, SupplierEligibilityReader>(client => client.Timeout = TimeSpan.FromSeconds(5));
// R-2 (PR #134): one validator for all five modules. LegalEntityId now arrives on the request, so every
// *ContextMiddleware asks MDM whether it is the token tenant's and Active before the request reaches a handler.
builder.Services.AddHttpClient<ILegalEntityScopeValidator, MdmLegalEntityScopeValidator>(client => client.Timeout = TimeSpan.FromSeconds(5));
// Capacity (MOD-0192) is NOT composed, for the same reason as S&OP below. CT tried it on 2026-10-03
// and K3 caught it: the service failed at builder.Build() with 3 unresolved registrations, because
// CapacityRepository itself depends on IDemandFixtureReader. CT's first reading of the handler
// constructors missed it — the dependency is in the repository, not the handlers.
// S&OP (MOD-0190) is deliberately NOT composed here. Its handlers need IDemandFixtureReader, and the
// only implementation is DemandFixtureReader, whose own comment reads "deliberately a test-only exact
// fixture seam; no DEMAND HTTP endpoint is inferred". It takes IEnumerable<DemandFixture>, so in a
// composed host it would receive an empty set and MatchesAsync would always return false — every S&OP
// create would be rejected as a demand-plan mismatch while the module looked alive. A module that
// silently refuses everything is worse than one that is plainly unreachable (K4), so S&OP stays in the
// MediatR exclusion list until a real demand reader exists. See ledger Q273.
// G4 (Wave 6.1, owner decisions 2026-10-18) keeps that K4 rule and makes composition conditional instead: S&OP and
// Capacity are composed ONLY with a demand source (DemandConsumerComposition.SeedFor). Until DEMAND v2 that is the
// non-production fixture seed (DemandFixtures:*); production carries none, so both stay uncomposed and 404 honestly.
if (demandSeed is not null)
{
    builder.Services.AddSandopPersistence();
    builder.Services.AddCapacityPersistence();
    builder.Services.AddSingleton<SandopDomain.IDemandFixtureReader>(new SandopInfra.DemandFixtureReader(
        [new SandopInfra.DemandFixture(demandSeed.TenantId, demandSeed.LegalEntityId, demandSeed.PlanId, demandSeed.Version, demandSeed.Checksum, true)]));
    builder.Services.AddSingleton(new CapacityInfra.CapacityDemandFixture(
        demandSeed.TenantId, demandSeed.LegalEntityId, demandSeed.PlanId, demandSeed.Version, demandSeed.Checksum));
    builder.Services.AddSingleton<CapacityDomain.IDemandFixtureReader, CapacityInfra.DemandFixtureReader>();
    builder.Services.AddSingleton<CapacityDomain.IConstraintFixtureReader, CapacityInfra.ConstraintFixtureReader>();
    // The approved evaluation runner (mod-0192-executor-exact-decisions-01: lease/fence claim, fixture-literal oracle).
    // Registered nowhere before — the tests drive RunOnceAsync directly — so a composed host would leave every
    // evaluation Accepted forever.
    builder.Services.AddHostedService<CapacityInfra.CapacityEvaluationExecutor>();
}
builder.Services.AddHostedService<ShipmentOutboxWorker>();
// Q339-R2 (2026-10-03): ShipmentTrackingPodManifestProvider and ModuleRegistrationHostedService were
// written and tested, but nothing composed them, so Shipment never reached the Platform module catalog.
// These four lines follow MdmService Program.cs:88-92. They make the hosted service push the one Shipment
// manifest to Platform after startup, best-effort: blank config logs a warning and returns, and a dead
// Platform is retried 5 times and then logged. The API serves either way (measured, Q339-R2 P1-P3).
builder.Services.Configure<PlatformRegistrationOptions>(builder.Configuration.GetSection(PlatformRegistrationOptions.SectionName));
builder.Services.AddHttpClient();
builder.Services.AddSingleton<IModuleManifestProvider, ShipmentTrackingPodManifestProvider>();
// R-2 (2026-10-04): Returns (MOD-0186 §33) ships with its UI in the same change, per the §33 ship rule.
builder.Services.AddSingleton<IModuleManifestProvider, ReverseLogisticsManifestProvider>();
// R-4a (2026-10-04): Carrier (MOD-0184 §31 ship rule) ships with its UI in the same change; until now it was withheld because
// Carrier had no UI. Its tenant UI scope was owner-approved the same day (MOD-0184 §32).
builder.Services.AddSingleton<IModuleManifestProvider, CarrierManagementManifestProvider>();
// R-4b (2026-10-04): Loads (MOD-0185 §29 ship rule) ships with its UI in the same change (MOD-0185 §30, owner-approved the same day).
builder.Services.AddSingleton<IModuleManifestProvider, RoutingLoadPlanningManifestProvider>();
// R-4c (2026-10-04): Claims (MOD-0187 §33 ship rule) ships with its UI in the same change (MOD-0187 §32).
builder.Services.AddSingleton<IModuleManifestProvider, ClaimsManagementManifestProvider>();
// MOD-0148 P4 (WP-0148-P4, K-4): page-less Supplier Portal manifest — only its two Tenant ApiPermissions reach the catalog,
// so the dead-navigation rule below does not apply and it stays outside the demand-seed condition.
builder.Services.AddSingleton<IModuleManifestProvider, SupplierPortalManifestProvider>();
// G6 (2026-10-18, G4 item C): S&OP (MOD-0190 §24) and Capacity (MOD-0192 §24) ship with their UI, and only where composed —
// a catalog page on a host whose routes answer 404 would be dead navigation (the demand-seed rule above).
if (demandSeed is not null)
{
    builder.Services.AddSingleton<IModuleManifestProvider, SopWorkflowSignoffsManifestProvider>();
    builder.Services.AddSingleton<IModuleManifestProvider, CapacityPlanningManifestProvider>(); // MOD-0192 §24, same rule
}
builder.Services.AddHostedService<ModuleRegistrationHostedService>();
// Q381 (2026-10-04, owner decision §4): routes of uncomposed modules answer 404, not 500. The filter below reads
// which modules exist from the registrations above; it keeps no list of its own (K6).
builder.Services.AddControllers()
    .ConfigureApplicationPartManager(m => m.FeatureProviders.Add(new ComposedFeatureControllerFilter(builder.Services)))
    .AddJsonOptions(o =>
{
    o.JsonSerializerOptions.PropertyNameCaseInsensitive = false;
    o.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
});
builder.Services.Configure<ApiBehaviorOptions>(o => o.InvalidModelStateResponseFactory = c =>
{
    if (LoadContextMiddleware.IsLoadPath(c.HttpContext))
        return new BadRequestObjectResult(LoadContractError.Create("INVALID_REQUEST", 400, c.HttpContext.RequestServices.GetRequiredService<LoadRequestContext>().CorrelationId));
    if (SupplierPerformanceContextMiddleware.IsSupplierPerformancePath(c.HttpContext))
        return new BadRequestObjectResult(SupplierPerformanceContractError.Create(SupplierPerformanceErrorCodes.InvalidRequest, 400, c.HttpContext.RequestServices.GetRequiredService<SupplierPerformanceRequestContext>().CorrelationId));
    if (CarrierContextMiddleware.IsCarrierPath(c.HttpContext))
        return new BadRequestObjectResult(CarrierContractError.Create("INVALID_REQUEST", 400, c.HttpContext.RequestServices.GetRequiredService<CarrierRequestContext>().CorrelationId));
    var context = c.HttpContext.RequestServices.GetRequiredService<RequestContext>();
    return new BadRequestObjectResult(ContractError.Create("INVALID_REQUEST", "Request schema validation failed.", context.CorrelationId == Guid.Empty ? Guid.NewGuid() : context.CorrelationId));
});
// BL-501 (WP-A1, E-2): every write command is recorded in Platform's central audit log through the shared forwarder.
// Registered after every MediatR registration above (innermost behavior). RequireEnlistment: each command's write runs in
// a Mongo transaction that enlists the event (CentralAuditDeclarationTests guards it), so an idempotent replay files nothing.
builder.Services.AddCentralAudit<SupplyChainCentralAuditScope>(builder.Configuration, "Diten.SupplyChainService", options => options.RequireEnlistment = true);
var app = builder.Build();
app.UseAuthentication();
app.UseWhen(CarrierContextMiddleware.IsCarrierPath, branch => branch.UseMiddleware<CarrierContextMiddleware>());
app.UseWhen(LoadContextMiddleware.IsLoadPath, branch => branch.UseMiddleware<LoadContextMiddleware>());
// Q271/Q272 (2026-10-03): registering a module's persistence makes it RESOLVABLE, not REACHABLE. Until
// these two branches existed, every /returns and /claims request fell through to ShipmentContextMiddleware
// below, which answered them with Shipment-contract errors and left ReturnRequestContext and
// ClaimRequestContext at their defaults — empty scope, empty correlation. An authenticated request would
// have reached the handlers with no tenant scope at all. Measured by Q272 in four boot variants: with the
// composition lines alone, GET /claims with a valid read token returned 400 "Scope headers are required
// UUIDs." from the Shipment middleware; with this branch wired it returns 200 and the handler runs.
app.UseWhen(ReturnContextMiddleware.IsReturnPath, branch => branch.UseMiddleware<ReturnContextMiddleware>());
app.UseWhen(ClaimContextMiddleware.IsClaimPath, branch => branch.UseMiddleware<ClaimContextMiddleware>());
app.UseWhen(SupplierPerformanceContextMiddleware.IsSupplierPerformancePath, branch => branch.UseMiddleware<SupplierPerformanceContextMiddleware>());
// Q484 (owner decision 2026-10-18, Option 2'): the Capacity context middleware is composed ONLY in the test
// host — gated to the "Testing" environment — never in the production runtime, so the §22 uptake gate (Q292)
// keeps it out of production until the gate opens. A non-Testing host does not compose Capacity; its controller
// is dropped (Q381) and a Capacity path 404s (the catch-all exclusion below keeps the Shipment middleware off
// it). The branch stays at THIS position, not in an outermost test-host IStartupFilter, because
// CapacityContextMiddleware needs routing and authentication to have run first (it reads GetEndpoint() and
// User) — measured 2026-10-18, the filter saw a null endpoint and no-opped. See
// docs/records/decisions/2026-10/mvp6-q484-capacity-middleware-owner-decision-01.md.
// G4: a host composed with a demand source runs the Capacity branch too; otherwise it stays test-host-only (Q484).
if (demandSeed is not null || string.Equals(app.Environment.EnvironmentName, "Testing", StringComparison.OrdinalIgnoreCase))
    app.UseWhen(CapacityContextMiddleware.IsCapacityPath, branch => branch.UseMiddleware<CapacityContextMiddleware>());
app.UseWhen(context => !CarrierContextMiddleware.IsCarrierPath(context) && !LoadContextMiddleware.IsLoadPath(context)
    && !ReturnContextMiddleware.IsReturnPath(context) && !ClaimContextMiddleware.IsClaimPath(context)
    && !CapacityContextMiddleware.IsCapacityPath(context) && !SandopContextMiddleware.IsSandopPath(context)
    && !SupplierPerformanceContextMiddleware.IsSupplierPerformancePath(context),
    branch => branch.UseMiddleware<ShipmentContextMiddleware>());
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { status = "up", module = "MOD-0183", warehouseIntake = "unimplemented", outboxTransport = "integration-owned" })).AllowAnonymous();
// DL-4 (MOD-0190 pack §27.4 r9 HH-3, r9b): /health/central-audit reports the central-audit check alone — the S&OP schema
// check has its own tag and its own endpoint, mapped only where S&OP is composed (same condition as its registration), so a
// host without S&OP has no /health/sandop-schema at all (404) rather than an unchecked 200.
app.MapHealthChecks("/health/central-audit", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Name == Diten.BuildingBlocks.CentralAudit.CentralAuditHealthCheck.Name
}).AllowAnonymous();
if (demandSeed is not null)
{
    app.MapHealthChecks("/health/sandop-schema", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains(SandopSchemaHealthCheck.Tag)
    }).AllowAnonymous();
}
app.MapControllers();
app.Run();
public partial class Program { }

// Q381: drops the controllers of feature modules this composition does not serve, so MapControllers() never maps
// them. A feature controller (namespace *.Features.<Module>) is kept only when MediatR registered a handler for at
// least one request of that module and every Diten.* constructor parameter has a registration. Measured before
// this filter: authenticated Capacity requests failed with 500 in the controller activator (CapacityRequestContext
// unregistered) and S&OP requests with 500 in MediatR (handlers excluded by Application/DependencyInjection.cs).
// Controllers outside Features (Shipments) are always kept.
file sealed class ComposedFeatureControllerFilter(IServiceCollection services) : IApplicationFeatureProvider<ControllerFeature>
{
    public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature)
    {
        foreach (var controller in feature.Controllers.Where(c => !IsComposed(c)).ToArray())
            feature.Controllers.Remove(controller);
    }

    private bool IsComposed(TypeInfo controller)
    {
        var module = ModuleOf(controller.Namespace);
        if (module is null) return true;
        var requests = typeof(RequestContext).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IBaseRequest).IsAssignableFrom(t) && ModuleOf(t.Namespace) == module)
            .ToHashSet();
        var handled = requests.Count == 0 || services.Any(d => d.ServiceType.IsGenericType
            && d.ServiceType.GetGenericTypeDefinition() is var definition
            && (definition == typeof(IRequestHandler<,>) || definition == typeof(IRequestHandler<>))
            && requests.Contains(d.ServiceType.GenericTypeArguments[0]));
        var constructible = controller.GetConstructors().OrderByDescending(c => c.GetParameters().Length).First().GetParameters()
            .Where(p => p.ParameterType.Namespace?.StartsWith("Diten.", StringComparison.Ordinal) == true)
            .All(p => services.Any(d => d.ServiceType == p.ParameterType));
        return handled && constructible;
    }

    private static string? ModuleOf(string? ns)
    {
        const string marker = ".Features.";
        var start = ns?.IndexOf(marker, StringComparison.Ordinal) ?? -1;
        if (start < 0) return null;
        var rest = ns![(start + marker.Length)..];
        var end = rest.IndexOf('.');
        return end < 0 ? rest : rest[..end];
    }
}
