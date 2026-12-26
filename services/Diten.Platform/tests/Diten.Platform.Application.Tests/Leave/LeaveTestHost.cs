using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.Platform.API.Controllers;
using Diten.Platform.API.Middleware;
using Diten.Platform.API.Observability;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Contracts.Behaviors;
using Diten.Platform.Application.Features.Audit;
using Diten.Platform.Application.Features.Leave;
using Diten.Platform.Application.Features.Leave.Services;
using Diten.Platform.Application.Tests.Audit;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.TimeEntry;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>
/// The REAL wire for MOD-0280-FU02: routing, JWT, tenant resolution from the token, the real <c>[HasPermission]</c>, the
/// real validation and audit behaviours, the real exception handler, the module's own registration, the real transaction
/// executor and the real store. Only the audit sink is a double, and with <c>realAudit</c> only the outbox behind it.
/// The store sits behind <see cref="Hook"/> and the commit behind <see cref="Probe"/>; both pass through until a test
/// gives them a rule.
/// </summary>
public sealed class LeaveHost : IDisposable
{
    private const string Issuer = "diten-auth-leave";
    private const string Audience = "diten-platform-leave";
    private const string Secret = "MOD-0280-FU02 signing key, test only, 0123456789abcdef0123456789";

    private readonly TestServer _server;

    public LeaveHost(IPlatformDbContext db, bool realAudit = false)
    {
        _server = new TestServer(new WebHostBuilder()
            .UseEnvironment("Test")
            .ConfigureServices(services =>
            {
                services.AddRouting();
                services.AddLogging();
                services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(jwt =>
                {
                    jwt.MapInboundClaims = false;
                    jwt.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = Issuer,
                        ValidAudience = Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)),
                        ClockSkew = TimeSpan.Zero
                    };
                });
                services.AddAuthorization();
                services.AddHttpContextAccessor();
                services.AddProblemDetails();
                services.AddExceptionHandler<GlobalExceptionHandler>();

                services.AddScoped<ITenantContext, TenantContext>();
                services.AddScoped<ICurrentUserContext, CurrentUserContext>();
                services.AddScoped<ICorrelationContext>(_ =>
                {
                    var correlation = new CorrelationContext();
                    correlation.SetCorrelationId(Guid.NewGuid().ToString());
                    return correlation;
                });
                services.AddScoped<IActorPermissionContext>(sp =>
                    new ClaimsActorPermissionContext(sp.GetRequiredService<IHttpContextAccessor>()));
                services.AddScoped<ITenantAuthorizationContext>(sp =>
                    new HttpPrincipal(sp.GetRequiredService<IHttpContextAccessor>()));

                services.AddSingleton<AuditBehaviorOptions>();
                if (realAudit)
                {
                    services.AddSingleton(TimeProvider.System);
                    services.AddSingleton<IAuditOutboxWriter>(Outbox);
                    services.AddSingleton<ISensitiveFieldRedactionRegistry, SensitiveFieldRedactionRegistry>();
                    services.AddSingleton<ISensitiveFieldRedactor, SensitiveFieldRedactor>();
                    services.AddSingleton<IAuditIdempotencyKeyBuilder, AuditIdempotencyKeyBuilder>();
                    services.AddSingleton<IAuditRecursionGuard, AuditRecursionGuard>();
                    services.AddScoped<IAuditService, AuditService>();
                }
                else
                {
                    services.AddSingleton<IAuditService>(Audit);
                }

                services.AddSingleton(db);
                services.AddSingleton<IPlatformTransactionFaultProbe>(Probe);
                services.AddScoped<IPlatformTransactionExecutor, PlatformTransactionExecutor>();
                services.AddScoped(sp => Hook.Wrap<ILeaveTypeRepository>(
                    new LeaveTypeRepository(db, sp.GetRequiredService<ITenantContext>())));
                services.AddSingleton<ILeaveWriteConflictDetector, LeaveWriteConflictDetector>();
                services.AddLeaveModule();

                var application = typeof(LeavePermissions).Assembly;
                services.AddMediatR(cfg =>
                {
                    cfg.RegisterServicesFromAssembly(application);
                    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
                    cfg.AddOpenBehavior(typeof(AuditBehavior<,>));
                });
                services.AddValidatorsFromAssembly(application);
                services.AddControllers().AddApplicationPart(typeof(LeaveController).Assembly);
            })
            .Configure(app =>
            {
                app.UseExceptionHandler();
                app.UseRouting();
                app.UseAuthentication();
                app.UseTenantResolution();
                app.UseAuthorization();
                app.UseEndpoints(endpoints => endpoints.MapControllers());
            }));
    }

    public CapturingAuditService Audit { get; } = new();

    internal InMemoryAuditOutbox Outbox { get; } = new();

    public LeaveFaultProbe Probe { get; } = new();

    public CallHook Hook { get; } = new();

    public string Token(Guid user, Guid tenant, params string[] permissions)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.ToString()),
            new(JwtRegisteredClaimNames.Email, $"{user:N}@tenant.example"),
            new("name", "Actor Example"),
            new("tenant_id", tenant.ToString()),
            new("actor_type", "tenant_user")
        };
        claims.AddRange(permissions.Select(key => new Claim("permission", key)));

        return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)), SecurityAlgorithms.HmacSha256)));
    }

    public Task<ApiResult> GetAsync(string path, string bearer) => SendAsync(HttpMethod.Get, path, bearer, null);

    public Task<ApiResult> PostAsync(string path, string bearer, object body)
        => SendAsync(HttpMethod.Post, path, bearer, JsonSerializer.Serialize(body));

    public Task<ApiResult> PutAsync(string path, string bearer, object body)
        => SendAsync(HttpMethod.Put, path, bearer, JsonSerializer.Serialize(body));

    /// <param name="json">The body as it goes out; null sends none.</param>
    public async Task<ApiResult> SendAsync(HttpMethod method, string path, string? bearer, string? json)
    {
        using var request = new HttpRequestMessage(method, path);
        if (json is not null)
        {
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        if (bearer is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
        }

        using var client = _server.CreateClient();
        using var response = await client.SendAsync(request);
        return new ApiResult(response.StatusCode, await response.Content.ReadAsStringAsync());
    }

    public void Dispose() => _server.Dispose();
}
