using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Infrastructure.Authorization;
using Diten.HcmService.Infrastructure.Context;
using Diten.HcmService.Infrastructure.Directory;
using Diten.HcmService.Infrastructure.Middleware;
using Diten.HcmService.Infrastructure.Platform;
using Diten.HcmService.Infrastructure.ReferenceValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Diten.HcmService.Infrastructure;

public static class DependencyInjection
{
    /// <summary>How long a read from another service may take; after that the screen says it could not be read.</summary>
    private static readonly TimeSpan ReadTimeout = TimeSpan.FromSeconds(10);

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, HttpUserContext>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddHttpClient<IReferenceValidationClient, GatewayReferenceValidationClient>(client => client.Timeout = ReadTimeout);
        services.AddHttpClient<IDirectoryClient, GatewayDirectoryClient>(client => client.Timeout = ReadTimeout);
        // A redirect would carry the internal key to wherever it points.
        services.AddHttpClient<IUserNameClient, AuthUserNameClient>(client => client.Timeout = ReadTimeout)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddHttpClient<IUserContactClient, AuthUserContactClient>(client => client.Timeout = ReadTimeout)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddHttpClient<ICompanyTimeZoneClient, PlatformCompanyTimeZoneClient>(client => client.Timeout = ReadTimeout)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.TryAddSingleton(TimeProvider.System);

        services.AddSingleton(provider => PersonDirectoryOptions.From(provider.GetRequiredService<IConfiguration>()));
        services.AddSingleton(provider => SearchLimits(provider.GetRequiredService<IConfiguration>()));
        // A redirect would carry the token or the name to wherever it points.
        services.AddHttpClient(PersonDirectoryTokenProvider.HttpClientName)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddSingleton<IPersonDirectoryTokenProvider, PersonDirectoryTokenProvider>();
        services.AddHttpClient<IPersonDirectorySearch, PlatformPersonDirectorySearch>()
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });

        return services;
    }

    private static PersonSearchLimits SearchLimits(IConfiguration configuration)
    {
        var section = configuration.GetSection(PersonDirectoryOptions.Section);
        return new PersonSearchLimits(
            Math.Clamp(section.GetValue("MaximumPages", 10), 1, 1000),
            TimeSpan.FromSeconds(Math.Clamp(section.GetValue("PageTimeoutSeconds", 3.0), 0.05, 60)),
            TimeSpan.FromSeconds(Math.Clamp(section.GetValue("TotalTimeoutSeconds", 10.0), 0.1, 120)));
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
