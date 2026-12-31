using System.Diagnostics;
using Diten.Platform.API.Observability;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Diten.Platform.API.AgentWorkItems;

/// <summary>
/// MOD-0024-FU04 §21 — one central audit record for every call that passed the gate, refused ones included, written BEFORE
/// the answer leaves. Only <see cref="AuditAppendStatus.Queued"/> counts as written; anything else and the caller gets 503
/// <c>AUDIT_UNAVAILABLE</c> with no work data (OQ-4).
///
/// <para>An always-running result filter, because a refusal of <c>[HasPermission]</c> never reaches an action filter; the
/// exception half records the call that ended with an unexpected error. Never written: a title, a description, an
/// argument, a cursor, a token.</para>
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class AgentWorkItemsCallAuditAttribute(string tool) : Attribute, IAsyncAlwaysRunResultFilter, IAsyncExceptionFilter
{
    public const string RequestType = "work-center.mcp.tool-called";
    public const string EntityType = "McpToolCall";

    /// <summary>The one tool this endpoint serves.</summary>
    public string Tool { get; } = tool;

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (AgentWorkItemsGateAttribute.PassedAt(context.HttpContext) is { } passedAt
            && !await WasRecordedAsync(context.HttpContext, passedAt, context.Result))
        {
            var refusal = Response<NoContent>.Fail(
                "The call could not be recorded, so its result is not given.",
                StatusCodes.Status503ServiceUnavailable, AgentTaskReasonCodes.AuditUnavailable);
            context.Result = new ObjectResult(refusal) { StatusCode = refusal.StatusCode };
        }

        await next();
    }

    public async Task OnExceptionAsync(ExceptionContext context)
    {
        if (AgentWorkItemsGateAttribute.PassedAt(context.HttpContext) is { } passedAt)
        {
            // The answer is an error without work data either way: a record that fails here is only logged.
            await WasRecordedAsync(context.HttpContext, passedAt, null);
        }
    }

    private async Task<bool> WasRecordedAsync(HttpContext http, long passedAt, IActionResult? result)
    {
        var services = http.RequestServices;
        var requestNumber = services.GetRequiredService<ICorrelationContext>().CorrelationId;
        var answer = (result as ObjectResult)?.Value;
        var statusCode = (result as ObjectResult)?.StatusCode
            ?? (result is null ? StatusCodes.Status500InternalServerError : StatusCodes.Status200OK);
        var request = new AuditAppendRequest
        {
            CorrelationId = Guid.TryParse(requestNumber, out var number) && number != Guid.Empty ? number : Guid.NewGuid(),

            // Two equal calls with one request number are two calls.
            EventId = Guid.NewGuid(),
            RequestType = RequestType,
            ActorType = AuditActorTypeResolver.FromActorTypeClaim(http.User.FindFirst("actor_type")?.Value),
            Category = AuditCategory.Integration,
            EntityType = EntityType,
            Operation = statusCode == StatusCodes.Status403Forbidden ? AuditOperation.PermissionDenied : AuditOperation.Read,
            Outcome = statusCode switch
            {
                < 400 => AuditOutcome.Succeeded,
                StatusCodes.Status403Forbidden => AuditOutcome.Denied,
                _ => AuditOutcome.Failed
            },
            Metadata = new Dictionary<string, object?>
            {
                ["Tool"] = Tool,
                ["ItemIds"] = ItemIds(answer),
                ["StatusCode"] = statusCode,
                ["ResultCode"] = ResultCode(answer, statusCode),
                ["DurationMs"] = (long)Stopwatch.GetElapsedTime(passedAt).TotalMilliseconds
            },
            SourceModule = "MOD-0024-FU04"
        };

        string failure;
        try
        {
            // Not the request's own token: a caller that hangs up has still read.
            var appended = await services.GetRequiredService<IAuditService>().AppendAsync(request, CancellationToken.None);
            if (appended.Status == AuditAppendStatus.Queued)
            {
                return true;
            }

            failure = appended.Status.ToString();
        }
        catch (Exception thrown)
        {
            failure = thrown.GetType().Name;
        }

        services.GetRequiredService<ILogger<AgentWorkItemsCallAuditAttribute>>().LogError(
            "Agent call {RequestNumber} of {Tool} could not be recorded: {Failure}", requestNumber, Tool, failure);
        return false;
    }

    private static string[] ItemIds(object? answer) => answer switch
    {
        Response<AgentTaskPageDto> { Data: { } page } => [.. page.Items.Select(entry => entry.Item.Id.ToString())],
        Response<AgentTaskAnswerDto> { Data: { } one } => [one.Item.Id.ToString()],
        _ => []
    };

    private static string ResultCode(object? answer, int statusCode)
        => answer?.GetType().GetProperty(nameof(Response<NoContent>.ReasonCode))?.GetValue(answer) as string
            ?? (statusCode < 400 ? "OK" : statusCode >= 500 ? "INTERNAL_ERROR" : "REFUSED");
}
