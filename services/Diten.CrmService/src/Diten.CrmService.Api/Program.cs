using System.Text;
using Diten.BuildingBlocks.CentralAudit;
using Diten.CrmService.Api.CentralAudit;
using Diten.CrmService.Api.Observability;
using Diten.CrmService.Application;
using Diten.CrmService.Infrastructure;
using Diten.CrmService.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Diten.BuildingBlocks.Security.Secrets;

// NOTE (MOD-0149-PREREQ scaffold): This is the Diten.CrmService runtime skeleton only.
// It intentionally hosts NO Account/CRM business endpoints. Only /health + infrastructure wiring.
var builder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions
{
    Args = args,
    EnvironmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? Environments.Production,
    ContentRootPath = AppContext.BaseDirectory
});

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: false)
    .AddEnvironmentVariables()
    .AddCommandLine(args);

// CreateEmptyBuilder registers no logging provider either: without this line every ILogger line is lost.
builder.AddCrmLogging();

// Dev-fleet bind fix (WP-CRM-PORTFIX): CreateEmptyBuilder does NOT flow ASPNETCORE_URLS into Kestrel the way
// CreateBuilder's default host config does, so dev falls back to :5000 (the Gateway port) and every gateway
// route 404s. Re-apply the env-provided URLs to Kestrel ourselves — but ONLY in non-Production and ONLY when the
// value is present, so the IIS binding path below (where the ANCM module owns the port) is never disturbed.
var devUrls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS");
if (!builder.Environment.IsProduction() && !string.IsNullOrWhiteSpace(devUrls))
    builder.WebHost.UseUrls(devUrls.Split(';', StringSplitOptions.RemoveEmptyEntries));

// CreateEmptyBuilder registers NO server, so wire the same set WebApplication.CreateBuilder does — otherwise
// hosting under IIS fails (in-process: "No service for type 'IServer'"; or a self-bind clash with the module).
// Kestrel serves standalone/dev; UseIIS is the in-process IIS server (IISHttpServer); UseIISIntegration is the
// out-of-process reverse-proxy path. Do NOT hard-code UseUrls("http://localhost:5061"): under IIS the module
// owns the port (in-process it IS the server; out-of-process it assigns one and proxies), and self-binding it
// collides with the module — the app failed to start (500.30 in-process, 502 with SocketException 10013
// out-of-process). Binding is left to the host: ASPNETCORE_URLS in dev (launchSettings), the ANCM binding under IIS.
// Header cap raised to 64 KB (Kestrel default is 32 KB) — a tenant-admin JWT emits one `permission` claim per
// grant, so a broadly-granted admin's token + its chunked access_token cookie can exceed 32 KB and the request
// fails with HTTP 431 (seen on /CRM/Accounts server-side DataTable Ajax). Every other service and the gateway
// already set this; CrmService used a bare UseKestrel() and was the only one still on the 32 KB default.
// 2026-12-18: raised again to 128 KB — a broadly-granted admin's cookies hit 431 on /CRM/Accounts at 64 KB (the same
// request without cookies gets 401). Interim only; the durable fix is a token without one claim per permission.
builder.WebHost.UseKestrel(options => options.Limits.MaxRequestHeadersTotalSize = 128 * 1024);
builder.WebHost.UseIIS();
builder.WebHost.UseIISIntegration();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddPersistence(builder.Configuration);
// WP-VW-W3E (W3E-BE-a) — the visit QR signing keys from the secret store (crm-visit-qr-signing:<keyId>,
// Crm:VisitQr:ActiveKeyId); Development falls back to a deterministic dev key with a warning, elsewhere no key = 503.
builder.Services.AddSecretsProvider(builder.Configuration, builder.Environment, options => options.ServiceName = "CrmService");
builder.Services.AddSingleton<Diten.CrmService.Application.Features.VisitQr.IVisitQrKeyRing, Diten.CrmService.Api.Security.SecretsVisitQrKeyRing>();
// CRM-AUD-KN-01 (BL-501, AUD-001 K4 path b): every marked write command also lands in Platform's central audit log. The
// outbox is in this service's database; RequireEnlistment stays false — CRM's Knowledge writes own no Mongo transaction,
// so the record is written right after the command succeeds (owner decision K-AUD-2: not the §4.4 K2 class). Registered
// after AddApplication, so CentralAuditBehavior is the innermost behavior. PlatformRegistration:BaseUrl / InternalApiKey
// unset → events accumulate, a warning every minute and /health/central-audit Degraded (never silent).
builder.Services.AddCentralAudit<CrmCentralAuditScope>(builder.Configuration, "Diten.CrmService");

var jwtSecret = builder.Configuration["JwtSettings:Secret"];
var jwtIssuer = builder.Configuration["JwtSettings:Issuer"];
var jwtAudience = builder.Configuration["JwtSettings:Audience"];
var jwtPreviousSecrets = builder.Configuration
    .GetSection("JwtSettings:PreviousSecrets")
    .GetChildren()
    .Select(section => section.Value)
    .Where(value => !string.IsNullOrWhiteSpace(value))
    .ToArray();

ValidateRequiredJwtSetting(jwtSecret, "JwtSettings:Secret");
ValidateRequiredJwtSetting(jwtIssuer, "JwtSettings:Issuer");
ValidateRequiredJwtSetting(jwtAudience, "JwtSettings:Audience");
var jwtSigningKeys = BuildJwtSigningKeys(jwtSecret, jwtPreviousSecrets);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKeys = jwtSigningKeys,
            ClockSkew = JwtValidationDefaults.ClockSkew
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddSingleton<Microsoft.AspNetCore.Authorization.IAuthorizationMiddlewareResultHandler, Diten.CrmService.Api.Authorization.CrmPermissionDeniedResultHandler>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Diten CRM Service",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Bearer token."
    });

    c.AddSecurityDefinition("X-Tenant-Id", new OpenApiSecurityScheme
    {
        Name = "X-Tenant-Id",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Tenant GUID."
    });
});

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
app.UseAuthentication();
app.UseTenantResolution();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", service = "Diten.CrmService" })).AllowAnonymous();
app.MapHealthChecks("/health/central-audit").AllowAnonymous(); // CRM-AUD-KN-01: Degraded while audit delivery is unconfigured / stuck
app.MapControllers();
app.LogCrmStarted();

app.Run();

static void ValidateRequiredJwtSetting(string? value, string key)
{
    if (string.IsNullOrWhiteSpace(value))
    {
        throw new InvalidOperationException($"Configuration error: '{key}' is missing or empty.");
    }
}

static IReadOnlyList<SecurityKey> BuildJwtSigningKeys(string? currentSecret, IEnumerable<string?> previousSecrets)
{
    var secrets = new[] { currentSecret }
        .Concat(previousSecrets)
        .Where(secret => !string.IsNullOrWhiteSpace(secret))
        .Distinct(StringComparer.Ordinal)
        .Select(secret => new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret!)))
        .Cast<SecurityKey>()
        .ToArray();

    if (secrets.Length == 0)
    {
        throw new InvalidOperationException("Configuration error: 'JwtSettings:Secret' is missing or empty.");
    }

    return secrets;
}

public partial class Program
{
}
