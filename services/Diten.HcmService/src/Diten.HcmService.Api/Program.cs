using System.Text;
using Diten.BuildingBlocks.CentralAudit;
using Diten.BuildingBlocks.Security.Secrets;
using Diten.HcmService.Api.BackgroundJobs;
using Diten.HcmService.Api.CentralAudit;
using Diten.HcmService.Api.Security;
using Diten.HcmService.Application;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Common.Serialization;
using Diten.HcmService.Infrastructure;
using Diten.HcmService.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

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

// The builder is empty, so without this line nothing is logged at all, not even why the service does not start.
builder.Logging.AddConsole();
// These two write the address of every request with its query at Information, and the registry searches people by name there.
builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
builder.Logging.AddFilter("System.Net.Http", LogLevel.Warning);

builder.WebHost.UseKestrel(options =>
{
    /*
     * ⚠ 32 KB Kestrel default raised (2026-09-04): the access token carries one claim per
     * permission and the tenant admin holds 408, so the JWT is ~21.5 KB and the gateway
     * forwards it here. Symptom fix; see AuthService TokenService.cs:50-52 for the cause.
     */
    options.Limits.MaxRequestHeadersTotalSize = 64 * 1024;
});
builder.WebHost.UseUrls(
    builder.Configuration["urls"]
    ?? builder.Configuration["ASPNETCORE_URLS"]
    ?? "http://localhost:5060");

builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddSecretsProvider(
    builder.Configuration,
    builder.Environment,
    options => options.ServiceName = "Diten.HcmService");
builder.Services.AddSingleton<IEmployeeProtectionKeyRing, SecretsEmployeeProtectionKeyRing>();
builder.Services.AddSingleton<ProtectionRenewalStatus>();
// Hosted services start in the order they are registered; this one has to be the first.
builder.Services.AddHostedService<HcmStartupService>();
// After AddApplication, so that a request in the wrong form is refused before it reaches the audit.
builder.Services.AddSingleton<ICentralAuditEventCatalog, HcmAuditCatalog>();
builder.Services.AddScoped<HcmSystemScope>();
builder.Services.AddCentralAudit<HcmCentralAuditScope>(
    builder.Configuration,
    "Diten.HcmService",
    options => options.RequireEnlistment = true);
// After the audit: its outbox has to exist before the first batch.
builder.Services.AddHostedService<EmployeeProtectionRenewalService>();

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
builder.Services
    .AddControllers(options => options.Filters.Add<TenantWideAccessFilter>())
    .ConfigureApiBehaviorOptions(options =>
        // A body that cannot be read never reaches a validator. The framework's own answer repeats the parser's text.
        options.InvalidModelStateResponseFactory = _ => new BadRequestObjectResult(
            Response<object>.Fail("The request cannot be read, or a required field is missing.")));
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Diten HCM Service",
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

    // A field of a partial change is sent as its plain value.
    c.MapType<PatchField<string>>(() => new OpenApiSchema { Type = "string", Nullable = true });
    c.MapType<PatchField<Guid?>>(() => new OpenApiSchema { Type = "string", Format = "uuid", Nullable = true });
    c.MapType<PatchField<DateOnly?>>(() => new OpenApiSchema { Type = "string", Format = "date", Nullable = true });
});

var app = builder.Build();

app.UseHcmErrorMapping();
app.UseSwagger();
app.UseSwaggerUI();

app.UseStatusCodePages();
app.UseAuthentication();
app.UseTenantResolution();
app.UseAuthorization();

// Unhealthy only when the database of this service does not answer; another service that is down does not count.
app.MapGet("/health", async (HcmDatabaseProbe database, CancellationToken cancellationToken) =>
        await database.AnswersAsync(cancellationToken)
            ? Results.Ok(new { status = "Healthy" })
            : Results.Json(new { status = "Unhealthy" }, statusCode: StatusCodes.Status503ServiceUnavailable))
    .AllowAnonymous();
// Degraded while the records cannot be delivered; they wait in the outbox.
app.MapHealthChecks("/health/central-audit").AllowAnonymous();
app.MapControllers();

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
