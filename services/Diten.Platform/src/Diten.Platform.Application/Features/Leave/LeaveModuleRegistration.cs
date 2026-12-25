using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Leave.SelfRegistration;
using Diten.Platform.Application.Features.Leave.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.Platform.Application.Features.Leave;

/// <summary>
/// MOD-0280-FU02 — everything the module registers, in one place, called by <c>AddApplication</c> and by the module's HTTP
/// tests, so the tests cannot run on a wiring production does not have. Handlers and validators come from the assembly
/// scan; storage from Infrastructure.
/// </summary>
public static class LeaveModuleRegistration
{
    public static IServiceCollection AddLeaveModule(this IServiceCollection services)
    {
        services.AddScoped<LeaveWriteTransaction>();
        services.AddScoped<LeaveTypeActivation>();
        services.AddSingleton<IModuleManifestProvider, LeaveManifestProvider>();
        return services;
    }
}
