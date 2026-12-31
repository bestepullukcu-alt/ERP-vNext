using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using ModelContextProtocol.Protocol;

namespace Diten.Platform.McpServer;

/// <summary>
/// MOD-0024-FU04 §4, §8 — turns Platform's answer into the tool's answer: the envelope, the size limit and the error
/// code. It computes no state and checks no permission; Platform already decided both.
/// </summary>
public sealed partial class WorkCenterMcpMapper(ILogger<WorkCenterMcpMapper> logger)
{
    /// <summary>The whole result — the text and the structured part together — stays under this many characters.</summary>
    public const int MaxResultLength = 20_000;

    /// <summary>
    /// Turkish letters are written as they are. The relaxed encoder is safe here: the result is JSON inside a JSON-RPC
    /// message and never becomes part of a page.
    /// </summary>
    private static readonly JsonSerializerOptions ResultJson = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>A surrogate pair as the JSON writer writes it.</summary>
    [GeneratedRegex(@"\\u(D[89AB][0-9A-F]{2})\\u(D[C-F][0-9A-F]{2})", RegexOptions.CultureInvariant)]
    private static partial Regex EscapedPair();

    public CallToolResult ToReference(PlatformReply<ReferenceAnswer> reply, McpRequestNumber requestNumber)
    {
        if (reply.Data is not { } data)
        {
            return ToError(reply, requestNumber);
        }

        return Fit(new ReferenceResult
        {
            ContractVersion = data.ContractVersion,
            TaskTypes = data.TaskTypes,
            States = data.States,
            Priorities = data.Priorities,
            Limits = data.Limits,
            NotAvailableYet = data.NotAvailableYet
        }) ?? TooLarge(requestNumber);
    }

    /// <summary>
    /// <c>page_size</c> is an upper limit, not a promise. When the page does not fit, items are dropped from the END and
    /// <c>next_cursor</c> becomes the cursor of the last item that stayed: nothing is lost, the next call goes on there.
    /// </summary>
    public CallToolResult ToSearch(PlatformReply<WorkItemPageAnswer> reply, McpRequestNumber requestNumber)
    {
        if (reply.Data is not { } page)
        {
            return ToError(reply, requestNumber);
        }

        for (var kept = page.Items.Count; kept > 0 || page.Items.Count == 0; kept--)
        {
            var result = Fit(new WorkItemSearchResult
            {
                ContractVersion = page.ContractVersion,
                AsOf = page.AsOf,
                Items = [.. page.Items.Take(kept).Select(entry => entry.Item)],
                NextCursor = kept == page.Items.Count ? page.NextCursor : page.Items[kept - 1].CursorAfter
            });
            if (result is not null)
            {
                return result;
            }
        }

        return TooLarge(requestNumber);
    }

    public CallToolResult ToWorkItem(PlatformReply<WorkItemDetailAnswer> reply, McpRequestNumber requestNumber)
    {
        if (reply.Data is not { } data)
        {
            return ToError(reply, requestNumber);
        }

        return Fit(new WorkItemResult { ContractVersion = data.ContractVersion, Item = data.Item })
            ?? TooLarge(requestNumber);
    }

    /// <summary>An argument this process refuses itself: a name the tool does not have, or the wrong kind of value.</summary>
    public CallToolResult InvalidArgument(string field, string rule)
        => Error(new ToolError("INVALID_ARGUMENT", "An argument is not valid.", field, rule));

    /// <summary>The detail stays in this process's log; the client gets the number to ask about.</summary>
    public CallToolResult InternalError(McpRequestNumber requestNumber)
        => Error(new ToolError(
            "INTERNAL_ERROR", $"The request could not be completed. Request number: {requestNumber.Value}"));

    /// <summary>
    /// The reason code decides, never the HTTP status alone: a 400 or a 404 without a known code is not the caller's
    /// mistake but a disagreement between the two processes.
    /// </summary>
    private CallToolResult ToError<T>(PlatformReply<T> reply, McpRequestNumber requestNumber)
        where T : class
    {
        switch (reply.StatusCode, reply.ReasonCode)
        {
            case (StatusCodes.Status400BadRequest, "AGENT_TASK_ARGUMENT_INVALID") when reply is { Field: not null, Rule: not null }:
                return Error(new ToolError("INVALID_ARGUMENT", "An argument is not valid.", reply.Field, reply.Rule));
            case (StatusCodes.Status400BadRequest, "AGENT_TASK_CURSOR_INVALID") when reply is { Field: not null, Rule: not null }:
                return Error(new ToolError("INVALID_CURSOR", "The cursor cannot be used.", reply.Field, reply.Rule));
            case (StatusCodes.Status404NotFound, "TASK_NOT_FOUND"):
                return Error(new ToolError("NOT_FOUND", "There is no such work item."));
            case (StatusCodes.Status403Forbidden, "PERM_DENIED"):
                return Error(new ToolError("FORBIDDEN", "This account may not use this tool."));
            case (StatusCodes.Status429TooManyRequests, "RATE_LIMITED") when reply.RetryAfter is { } wait:
                return Error(new ToolError(
                    "RATE_LIMITED", "Too many calls.", null,
                    FormattableString.Invariant($"wait {Math.Ceiling(wait.TotalSeconds)} seconds")));
            case (StatusCodes.Status503ServiceUnavailable, "AUDIT_UNAVAILABLE"):
                return Error(new ToolError(
                    "AUDIT_UNAVAILABLE", "The call could not be recorded, so its result is not given. Try again."));
            default:
                logger.LogError(
                    "Request {RequestNumber}: Platform answered {StatusCode} with reason code {ReasonCode}, which has no tool error",
                    requestNumber.Value, reply.StatusCode, reply.ReasonCode ?? "(none)");
                return InternalError(requestNumber);
        }
    }

    private CallToolResult TooLarge(McpRequestNumber requestNumber)
    {
        logger.LogError(
            "Request {RequestNumber}: one item alone is larger than the {MaxResultLength} characters a result may have",
            requestNumber.Value, MaxResultLength);
        return InternalError(requestNumber);
    }

    private static CallToolResult? Fit<T>(T result)
    {
        var text = WriteUnescaped(result);

        // The same JSON goes out twice: as text (older clients read only that) and as structured content.
        if (text.Length * 2 >= MaxResultLength)
        {
            return null;
        }

        return new CallToolResult
        {
            Content = [new TextContentBlock { Text = text }],
            StructuredContent = JsonSerializer.Deserialize<JsonElement>(text)
        };
    }

    /// <summary>
    /// The relaxed encoder still writes an emoji as two \u sequences: twelve characters for two, so a description Platform
    /// accepts could leave no room for the item. The pair goes out as the character itself. A backslash the author typed is
    /// written twice, so typed text never looks like a pair; half a pair is never written at all.
    /// </summary>
    private static string WriteUnescaped<T>(T result)
        => EscapedPair().Replace(
            JsonSerializer.Serialize(result, ResultJson), pair => $"{ToChar(pair.Groups[1])}{ToChar(pair.Groups[2])}");

    private static char ToChar(Group hexadecimal)
        => (char)ushort.Parse(hexadecimal.ValueSpan, NumberStyles.HexNumber, CultureInfo.InvariantCulture);

    private static CallToolResult Error(ToolError error) => new()
    {
        IsError = true,
        Content = [new TextContentBlock { Text = JsonSerializer.Serialize(error, ResultJson) }]
    };
}
