using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace Diten.Platform.McpServer;

/// <summary>
/// MOD-0024-FU04 §3.1 — the read tools. Each one asks one Platform endpoint and translates the answer. What a tool may
/// depend on is a closed list: the Platform client, the mapper and the request number.
/// </summary>
public sealed class WorkCenterReadTools(
    PlatformAgentWorkClient platform, WorkCenterMcpMapper mapper, McpRequestNumber requestNumber)
{
    [McpServerTool(
        Name = "workcenter_get_reference", Title = "Work Center reference",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false,
        UseStructuredContent = true, OutputSchemaType = typeof(ReferenceResult))]
    [Description("Returns the codes the work item tools use: task types, states, priorities, limits, and the fields and "
        + "tools that are not available yet.")]
    public async Task<CallToolResult> GetReferenceAsync(CancellationToken cancellationToken)
        => mapper.ToReference(await platform.GetReferenceAsync(cancellationToken), requestNumber);

    [McpServerTool(
        Name = "workitem_search", Title = "List work items",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false,
        UseStructuredContent = true, OutputSchemaType = typeof(WorkItemSearchResult))]
    [Description("Lists the work items the caller created, finished and cancelled ones included, one page at a time. "
        + "A page can hold fewer items than page_size; next_cursor is empty only on the last page. as_of is the server time "
        + "before the page was read: as_of of the FIRST page, sent as changed_since, returns what changed after this list. "
        + "With states as well, an item that has left those states is not returned: to follow items, send changed_since alone.")]
    public async Task<CallToolResult> SearchAsync(
        [Description("The most items to return, from 1 to 25. The default is 25.")] int? page_size = null,
        [Description("next_cursor of the previous page, with the same states and changed_since. Leave it out for the first page.")]
        string? cursor = null,
        [Description("Only items in one of these states. The codes are in workcenter_get_reference.")] string[]? states = null,
        [Description("Only items that changed at or after this time: ISO 8601 with an offset. The item, its checklist and its "
            + "subtasks count. Items that changed a few seconds earlier can come again.")] string? changed_since = null,
        CancellationToken cancellationToken = default)
        => mapper.ToSearch(await platform.SearchAsync(page_size, cursor, states, changed_since, cancellationToken), requestNumber);

    [McpServerTool(
        Name = "workitem_get", Title = "Read a work item",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false,
        UseStructuredContent = true, OutputSchemaType = typeof(WorkItemResult))]
    [Description("Reads one work item the caller created, with its description.")]
    public async Task<CallToolResult> GetAsync(
        [Description("The id of the work item.")] Guid id,
        CancellationToken cancellationToken = default)
        => mapper.ToWorkItem(await platform.GetWorkItemAsync(id, cancellationToken), requestNumber);
}

/// <summary>Registers the tools and the check every tool call passes.</summary>
public static class WorkCenterToolRegistration
{
    public static IMcpServerBuilder WithWorkCenterTools(this IMcpServerBuilder server)
        => server
            .WithTools(ToolsOf<WorkCenterReadTools>())
            .WithRequestFilters(filters => filters.AddCallToolFilter(CheckCall));

    private static IEnumerable<McpServerTool> ToolsOf<TTools>()
        where TTools : class
    {
        var construct = ActivatorUtilities.CreateFactory<TTools>([]);
        foreach (var method in typeof(TTools).GetMethods(BindingFlags.Public | BindingFlags.Instance)
                     .Where(method => method.IsDefined(typeof(McpServerToolAttribute))))
        {
            var tool = McpServerTool.Create(method, request => construct(request.Services!, []));

            // The SDK accepts and drops an argument the tool does not have. The schema says such an argument is wrong;
            // CheckCall refuses it.
            var schema = JsonNode.Parse(tool.ProtocolTool.InputSchema.GetRawText())!.AsObject();
            schema["additionalProperties"] = false;
            tool.ProtocolTool.InputSchema = JsonSerializer.SerializeToElement(schema);
            yield return tool;
        }
    }

    /// <summary>
    /// Checks the NAMES and the KINDS of the arguments against the tool's own schema, before the tool runs and before
    /// Platform is asked. What the values may be is Platform's rule. An error nobody expected ends here too: the client
    /// gets a number, the log gets the kind of error — never the message, which may repeat an argument.
    /// </summary>
    private static McpRequestHandler<CallToolRequestParams, CallToolResult> CheckCall(
        McpRequestHandler<CallToolRequestParams, CallToolResult> next)
        => async (request, ct) =>
        {
            var services = request.Services!;
            var mapper = services.GetRequiredService<WorkCenterMcpMapper>();
            var requestNumber = services.GetRequiredService<McpRequestNumber>();
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger<WorkCenterReadTools>();

            if (request.MatchedPrimitive is not McpServerTool tool)
            {
                logger.LogWarning("Request {RequestNumber}: a tool that does not exist was called", requestNumber.Value);
                return await next(request, ct);
            }

            if (FindWrongArgument(tool.ProtocolTool.InputSchema, request.Params?.Arguments) is (var field, var rule))
            {
                logger.LogWarning(
                    "Request {RequestNumber}: {Tool} was called with an argument that is not valid",
                    requestNumber.Value, tool.ProtocolTool.Name);
                return mapper.InvalidArgument(field, rule);
            }

            try
            {
                return await next(request, ct);
            }
            catch (Exception failure) when (!ct.IsCancellationRequested)
            {
                logger.LogError(
                    "Request {RequestNumber}: {Tool} failed with {Failure}",
                    requestNumber.Value, tool.ProtocolTool.Name, failure.GetType().Name);
                return mapper.InternalError(requestNumber);
            }
        };

    private static (string Field, string Rule)? FindWrongArgument(
        JsonElement schema, IDictionary<string, JsonElement>? arguments)
    {
        arguments ??= new Dictionary<string, JsonElement>();
        var properties = schema.TryGetProperty("properties", out var declared) ? declared : default;

        foreach (var (name, value) in arguments)
        {
            if (properties.ValueKind != JsonValueKind.Object || !properties.TryGetProperty(name, out var property))
            {
                return (name, "not supported");
            }

            if (WrongKind(property, value) is { } wrong)
            {
                return (name, wrong);
            }
        }

        if (schema.TryGetProperty("required", out var required))
        {
            foreach (var name in required.EnumerateArray().Select(item => item.GetString()!))
            {
                if (!arguments.ContainsKey(name))
                {
                    return (name, "required");
                }
            }
        }

        return null;
    }

    private static string? WrongKind(JsonElement property, JsonElement value)
    {
        var type = property.GetProperty("type");
        string[] kinds = type.ValueKind == JsonValueKind.Array
            ? [.. type.EnumerateArray().Select(kind => kind.GetString()!)]
            : [type.GetString()!];

        if (value.ValueKind == JsonValueKind.Null)
        {
            return kinds.Contains("null") ? null : "required";
        }

        return kinds.First(kind => kind != "null") switch
        {
            "integer" => value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out _) ? null : "integer",
            "string" when property.TryGetProperty("format", out var format) && format.GetString() == "uuid"
                => value.ValueKind == JsonValueKind.String && Guid.TryParseExact(value.GetString(), "D", out _) ? null : "GUID",
            "string" => value.ValueKind == JsonValueKind.String ? null : "string",
            "array" => value.ValueKind == JsonValueKind.Array
                && value.EnumerateArray().All(item => item.ValueKind == JsonValueKind.String) ? null : "list of strings",
            var kind => throw new InvalidOperationException($"No check is written for an argument of type {kind}.")
        };
    }
}
