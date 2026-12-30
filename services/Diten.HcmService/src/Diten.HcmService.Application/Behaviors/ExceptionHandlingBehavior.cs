using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Application.Behaviors;

public sealed class ExceptionHandlingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> _logger;

    public ExceptionHandlingBehavior(ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next();
        }
        catch (Exception ex)
        {
            // Only the type name: the text of an error can repeat what a person entered.
            _logger.LogError(
                "Unhandled HCM request exception for {RequestName}. ErrorType={ErrorType}",
                typeof(TRequest).Name,
                ex.GetType().FullName);
            throw;
        }
    }
}
