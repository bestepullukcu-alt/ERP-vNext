using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Api.CentralAudit;
using Diten.ProcurementService.Api.ModuleRegistration;
using Diten.ProcurementService.Application;
using Diten.BuildingBlocks.Security.Secrets;
using Diten.ProcurementService.Infrastructure;
using Diten.ProcurementService.Infrastructure.Clients;
using Diten.ProcurementService.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

/*
 * HEADER BUDGET RAISED FROM KESTREL'S 32 KB DEFAULT (mirror: DevEnablement Program.cs). The access token carries one
 * claim per permission, so a tenant-admin JWT can exceed the default header ceiling and every service behind the
 * gateway answers 431. Raising the ceiling here matches the platform-wide symptom fix.
 */
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestHeadersTotalSize = 64 * 1024;
});

// ── Katman DI ──────────────────────────────────────────────────────────────
builder.Services.AddApplication();
builder.Services.AddSecretsProvider(builder.Configuration, builder.Environment, options => options.ServiceName = "Procurement");
builder.Services.ValidateRequiredSecrets(builder.Configuration, builder.Environment, "Procurement", [
    new("JwtSettings:Secret", "Procurement", SecretRequirementKind.JwtCurrent),
    new("JwtSettings:PreviousSecrets", "Procurement", SecretRequirementKind.JwtPreviousCollection, Required: false),
    new("Mongo:ConnectionString", "Procurement", SecretRequirementKind.ConnectionString)
]);
builder.Services.AddInfrastructure();
builder.Services.AddPersistence(builder.Configuration, builder.Environment);

// MOD-0142-FU01 (§8.1): GRN posts to the real INVENTORY / TRACE and checks LOCATION through the Gateway with the caller's
// token. Inventory:Mode = Http (default) | Mock (Testing environment only); a wrong mode, a missing / non-http
// Inventory:ReferenceBaseUrl, a lease shorter than 3 × the request timeout or an attempt limit outside 1–20 stops the start-up.
builder.Services.AddGrnInventoryIntegration(builder.Configuration, builder.Environment);

// BL-501 (AUD-001 K4; MOD-0140 DL-3, §7, §21): every marked write command also lands in Platform's central audit log —
// outbox in this database, written in the command's OWN Mongo transaction (the supplier stores enlist it). RequireEnlistment:
// a marked command that succeeds without enlisting (an idempotent replay) files nothing; the flag is service-wide, so a
// MOD-0141…0145 command marked later must enlist too (notified to their owners, §7). PlatformRegistration:BaseUrl /
// InternalApiKey unset → events accumulate, warning + /health/central-audit. After AddApplication (MediatR first).
builder.Services.AddCentralAudit<ProcurementCentralAuditScope>(builder.Configuration, "Diten.ProcurementService", options => options.RequireEnlistment = true);

// ── Module self-registration: push the MOD-0140…0145 manifests to Platform at startup (best-effort, idempotent; one
// provider per module — ModuleRegistrationHostedService pushes each, one module's failure never blocks the others). ──
builder.Services.Configure<PlatformRegistrationOptions>(builder.Configuration.GetSection(PlatformRegistrationOptions.SectionName));
builder.Services.AddHttpClient();
builder.Services.AddSingleton<IModuleManifestProvider, SupplierOnboardingManifestProvider>();
builder.Services.AddSingleton<IModuleManifestProvider, RequisitionPurchaseOrdersManifestProvider>();
builder.Services.AddSingleton<IModuleManifestProvider, ReceivingGrnManifestProvider>();
builder.Services.AddSingleton<IModuleManifestProvider, InvoiceMatchManifestProvider>();
builder.Services.AddSingleton<IModuleManifestProvider, ContractingManifestProvider>();
builder.Services.AddSingleton<IModuleManifestProvider, SourcingManifestProvider>();
builder.Services.AddHostedService<ModuleRegistrationHostedService>();

// ── JWT ───────────────────────────────────────────────────────────────────
var jwtIssuer = builder.Configuration["JwtSettings:Issuer"];
var jwtAudience = builder.Configuration["JwtSettings:Audience"];
var jwtRotationResolver = new JwtSecretRotationResolver(builder.Configuration);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKeys = jwtRotationResolver.GetValidationKeys(),
            ClockSkew = JwtValidationDefaults.ClockSkew
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        policy => policy
            .SetIsOriginAllowed(origin => true)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

// ── Controllers + ProblemDetails ──────────────────────────────────────────
// Enums serialize as their string names (Active/Draft/Posted/…) to match the OWNED OpenAPI
// contracts (which define string enums) and the frontend status-badge mappings. The converter
// also ACCEPTS numeric input on deserialize, so no consumer breaks. (Runtime E2E found supplier
// status rendering as "Bilinmiyor" because numeric 0 was emitted instead of "Active".)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddProblemDetails();

// ── Swagger ───────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Diten Procurement Service",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Bearer token. Örnek: Bearer <token>"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
    c.AddSecurityDefinition("X-Tenant-Id", new OpenApiSecurityScheme
    {
        Name = "X-Tenant-Id",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Multi-tenant GUID. Örnek: 3fa85f64-5717-4562-b3fc-2c963f66afa6"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "X-Tenant-Id" }
            },
            Array.Empty<string>()
        }
    });
});

// ── Build ─────────────────────────────────────────────────────────────────
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler();
}

app.UseStatusCodePages();

app.UseCors("AllowAllOrigins");

app.UseAuthentication();
app.UseTenantResolution();
app.UseAuthorization();

app.MapControllers();

app.Run();

/// <summary>MOD-0140 DL-3: the real-host tests (WebApplicationFactory) start this program.</summary>
public partial class Program;
