using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Infrastructure.Authorization;
using Diten.HcmService.Infrastructure.Context;
using Diten.HcmService.Infrastructure.Directory;
using Diten.HcmService.Infrastructure.Middleware;
using Diten.HcmService.Infrastructure.ReferenceValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.HcmService.Infrastructure;

public static class DependencyInjection
{
    /// <summary>How long a name may take; after that the screen says it could not be read.</summary>
    private static readonly TimeSpan ReadTimeout = TimeSpan.FromSeconds(10);

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, HttpUserContext>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddHttpClient<IReferenceValidationClient, GatewayReferenceValidationClient>();
        services.AddHttpClient<IDirectoryClient, GatewayDirectoryClient>(client => client.Timeout = ReadTimeout);
        // A redirect would carry the internal key to wherever it points.
        services.AddHttpClient<IUserNameClient, AuthUserNameClient>(client => client.Timeout = ReadTimeout)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });

        return services;
    }

    /// <summary>Goes before every other middleware, so that no error passes it.</summary>
    public static IApplicationBuilder UseHcmErrorMapping(this IApplicationBuilder app)
    {
        app.UseMiddleware<HcmExceptionMiddleware>();
        return app;
    }

    public static IApplicationBuilder UseTenantResolution(this IApplicationBuilder app)
    {
        app.UseMiddleware<TenantResolutionMiddleware>();
        return app;
    }
}
