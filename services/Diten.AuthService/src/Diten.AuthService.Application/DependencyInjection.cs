using Diten.AuthService.Application.Common.Behaviors;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Common.Services;
using Diten.AuthService.Application.Common.Authorization;
using Diten.AuthService.Application.Features.SessionRevocation;
using Diten.AuthService.Application.Features.SessionRevocation.Services;
using Diten.AuthService.Application.Features.Users.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Diten.AuthService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ExceptionHandlingBehavior<,>));
            cfg.AddOpenBehavior(typeof(PerformanceBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<IRoleProvisioningService, RoleProvisioningService>();
        services.AddScoped<IEntitlementPermissionSyncService, EntitlementPermissionSyncService>();
        services.AddSingleton<IPpmEntitlementPermissionPolicy, PpmEntitlementPermissionPolicy>();
        services.AddScoped<ITenantEffectivePermissionResolver, TenantEffectivePermissionResolver>();
        services.AddScoped<IPasswordPolicyService, PasswordPolicyService>();
        services.AddScoped<IFullCatalogPermissionGrantService, FullCatalogPermissionGrantService>();
        services.AddScoped<IRbacAuditRecorder, RbacAuditRecorder>(); // FEAT-AUDIT-RBAC
        services.AddScoped<IRoleAuditRecorder, RoleAuditRecorder>(); // WP-ROLES-CLOSE-01 — role events: local authAuditLogs + Platform central log
        services.AddScoped<IUserAuditRecorder, UserAuditRecorder>(); // BL-456 — local authAuditLogs + Platform central log
        services.AddScoped<AccountKindWriter>(); // WP-AUTH-USER-KIND-UPDATE-01 — the one write path for an account's kind
        services.AddScoped<IRecoveryCapabilityGuard, RecoveryCapabilityGuard>(); // WP-USERS-ROLES-SMALL-02 — the last-steward rule of five paths
        // MOD-0360-FU02 DL-1 — the sequential session-revocation flow, and its test hook: production's probe does nothing and
        // only a test host's own registration replaces it (TryAdd: registered once, never from configuration).
        services.AddScoped<ISessionRevocationWriter, SessionRevocationWriter>();
        services.TryAddSingleton<ISessionRevocationProbe>(NoSessionRevocationProbe.Instance);

        return services;
    }
}
