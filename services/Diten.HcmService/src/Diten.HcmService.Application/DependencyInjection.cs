using Diten.HcmService.Application.Common.Protection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.HcmService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Behaviors.ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Behaviors.LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Behaviors.ExceptionHandlingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Behaviors.PerformanceBehavior<,>));
        services.AddValidatorsFromAssembly(assembly);
        services.AddSingleton<IEmployeeFieldProtector, EmployeeFieldProtector>();
        services.AddScoped<Features.CoreHrEmployeeMaster.SimilarPersonMatcher>();
        services.AddScoped<Features.CoreHrEmployeeMaster.DraftPlacementReader>();
        services.AddScoped<Features.CoreHrEmployeeMaster.DraftChecker>();
        services.AddScoped<Features.CoreHrEmployeeMaster.DraftResponseReader>();

        return services;
    }
}
