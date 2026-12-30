using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Infrastructure.Middleware;

/// <summary>
/// The one place an error becomes an answer, in every environment. The answer and the log hold fixed texts, codes and the type
/// name of the error, never its own text: that can repeat what a person entered or what the database holds.
/// </summary>
public sealed class HcmExceptionMiddleware(RequestDelegate next, ILogger<HcmExceptionMiddleware> logger)
{
    public const string UnexpectedCode = "HCM_UNEXPECTED";

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // The caller is gone; nobody reads an answer.
        }
        catch (Exception exception)
        {
            await AnswerAsync(context, exception);
        }
    }

    private async Task AnswerAsync(HttpContext context, Exception exception)
    {
        var response = ToResponse(context, exception);
        if (context.Response.HasStarted)
        {
            // Half an answer is already on its way. Thrown further, the error would be logged by the server with its full text.
            context.Abort();
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = response.StatusCode;
        await context.Response.WriteAsJsonAsync(response, context.RequestAborted);
    }

    /// <summary>The refused fields of a request for a new employee, by name, so that the form can mark them.</summary>
    private static string[] DraftFields(HttpContext context, ValidationException validation)
    {
        const string prefix = "Request.";
        if (!context.Request.Path.StartsWithSegments("/api/v1/hcm/employees", StringComparison.OrdinalIgnoreCase))
        {
            return [];
        }

        return validation.Errors
            .Select(error => error.PropertyName)
            .Where(name => name is not null && name.StartsWith(prefix, StringComparison.Ordinal) && name.Length > prefix.Length)
            .Select(name => char.ToLowerInvariant(name[prefix.Length]) + name[(prefix.Length + 1)..])
            .Distinct(StringComparer.Ordinal)
            .ToArray();
    }

    private Response<object> ToResponse(HttpContext context, Exception exception)
    {
        switch (exception)
        {
            case ValidationException validation:
                var messages = validation.Errors.Select(error => error.ErrorMessage).Distinct(StringComparer.Ordinal).ToArray();
                var fields = DraftFields(context, validation);
                return fields.Length == 0
                    ? Response<object>.Fail(messages)
                    : new Response<object> { Data = new { fields }, Errors = messages, StatusCode = StatusCodes.Status400BadRequest, IsSuccessful = false };

            case BadHttpRequestException badRequest:
                return Response<object>.Fail("The request cannot be read.", badRequest.StatusCode);

            case EmployeeProtectedFieldUnreadableException unreadable:
                logger.LogError(
                    "A protected field cannot be read. Record={RecordKind}/{RecordId} Field={Field} KeyVersion={KeyVersion} Error={ErrorKind} TraceId={TraceId}",
                    unreadable.RecordKind,
                    unreadable.RecordId,
                    unreadable.Field,
                    unreadable.KeyVersion,
                    unreadable.ErrorKind,
                    context.TraceIdentifier);
                return new Response<object>
                {
                    // Only a request may be told about: its owner or the reader of it may still have a way out.
                    Data = unreadable.IsForRequest
                        ? new ProtectedFieldUnreadableResponse(unreadable.RequestStatus?.ToString(), unreadable.ETag)
                        : null,
                    Errors = [EmployeeProtectedFieldUnreadableException.Code],
                    StatusCode = StatusCodes.Status500InternalServerError,
                    IsSuccessful = false
                };

            default:
                logger.LogError(
                    "An HCM request failed. ErrorType={ErrorType} TraceId={TraceId}",
                    exception.GetType().FullName,
                    context.TraceIdentifier);
                return Response<object>.Fail(UnexpectedCode, StatusCodes.Status500InternalServerError);
        }
    }
}
