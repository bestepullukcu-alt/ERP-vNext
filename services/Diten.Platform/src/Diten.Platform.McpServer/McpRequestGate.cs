using Microsoft.Extensions.Primitives;

namespace Diten.Platform.McpServer;

/// <summary>The number of this request: in every answer, in this process's log and in Platform's log.</summary>
public sealed class McpRequestNumber
{
    public string Value { get; } = Guid.NewGuid().ToString("N");
}

/// <summary>
/// The Authorization header of the request being served. Scoped: it lives exactly as long as the request, and is written
/// onto each outgoing message one by one.
/// </summary>
public sealed class McpCallerToken
{
    public string? Authorization { get; set; }
}

/// <summary>
/// MOD-0024-FU04 §10 — every request under <c>/mcp</c>, the tool list and the handshake included, passes here first.
/// The gate protects the transport (no token, a tenant header, a proxy, a browser) and then asks Platform
/// <c>GET …/access</c>. Platform decides who may enter; its answer is never kept.
/// </summary>
public sealed class McpRequestGate(RequestDelegate next, ILogger<McpRequestGate> logger)
{
    public const string McpPath = "/mcp";
    public const string RequestNumberHeader = "X-Correlation-Id";

    private static readonly string[] ProxyHeaders = ["Forwarded", "X-Forwarded-For"];

    public async Task InvokeAsync(
        HttpContext context, McpRequestNumber requestNumber, McpCallerToken callerToken, PlatformAgentWorkClient platform)
    {
        context.Response.Headers[RequestNumberHeader] = requestNumber.Value;
        using var scope = logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = requestNumber.Value });

        var refusal = CheckTransport(context.Request);
        if (refusal is null)
        {
            callerToken.Authorization = context.Request.Headers.Authorization.ToString();
            refusal = ToRefusal(await platform.AskAccessAsync(context.RequestAborted));
        }

        refusal ??= await CheckBodyAsync(context);
        if (refusal is not null)
        {
            await RefuseAsync(context, refusal, requestNumber);
            return;
        }

        await next(context);
    }

    private static Refusal? CheckTransport(HttpRequest request)
    {
        // Segment match, not string equality: /MCP, /mcp/ and /mcp/x are the same door.
        if (!request.Path.StartsWithSegments(McpPath, StringComparison.OrdinalIgnoreCase))
        {
            return Refusal.NotFound;
        }

        if (!HasBearerToken(request.Headers.Authorization))
        {
            return Refusal.Unauthorized;
        }

        if (request.Headers.ContainsKey("X-Tenant-Id"))
        {
            return new Refusal(StatusCodes.Status400BadRequest, "TENANT_HEADER_NOT_ALLOWED",
                "The tenant comes from the token. Remove the X-Tenant-Id header.");
        }

        if (ProxyHeaders.Any(request.Headers.ContainsKey))
        {
            return Refusal.LocalOnly;
        }

        if (request.Headers.ContainsKey("Origin"))
        {
            return new Refusal(StatusCodes.Status403Forbidden, "ORIGIN_NOT_ALLOWED",
                "This server does not serve browsers.");
        }

        return null;
    }

    private static bool HasBearerToken(StringValues authorization)
    {
        const string scheme = "Bearer ";
        return authorization is [{ } value]
            && value.StartsWith(scheme, StringComparison.OrdinalIgnoreCase)
            && !string.IsNullOrWhiteSpace(value[scheme.Length..]);
    }

    /// <summary>
    /// Only a readable 200 lets the request in. Platform's 400 means "the token does not name a verified tenant" —
    /// this process sends nothing else that could be wrong — so the client sees 401.
    /// </summary>
    private static Refusal? ToRefusal(PlatformReply<AccessAnswer> access) => access switch
    {
        { StatusCode: StatusCodes.Status200OK, Data: not null } => null,
        { StatusCode: StatusCodes.Status400BadRequest or StatusCodes.Status401Unauthorized } => Refusal.Unauthorized,
        { StatusCode: StatusCodes.Status403Forbidden, ReasonCode: "LOCAL_ONLY" } => Refusal.LocalOnly,
        { StatusCode: StatusCodes.Status403Forbidden, ReasonCode: "TENANT_NOT_ALLOWED" } => new Refusal(
            StatusCodes.Status403Forbidden, "TENANT_NOT_ALLOWED", "The tenant of this token may not use this server."),
        { StatusCode: StatusCodes.Status403Forbidden } => new Refusal(
            StatusCodes.Status403Forbidden, "ACCESS_DENIED", "This account may not use this server."),
        { StatusCode: StatusCodes.Status404NotFound } => Refusal.NotFound,
        { StatusCode: StatusCodes.Status503ServiceUnavailable, ReasonCode: "TENANT_LOOKUP_UNAVAILABLE" } => new Refusal(
            StatusCodes.Status503ServiceUnavailable, "TENANT_LOOKUP_UNAVAILABLE", "The tenant could not be checked. Try again."),
        _ => new Refusal(StatusCodes.Status503ServiceUnavailable, "PLATFORM_UNAVAILABLE", "Platform did not answer. Try again.")
    };

    /// <summary>
    /// The body is read once, here: too large → 413 (Kestrel's own limit), a JSON array (batch) → 400. What was read is
    /// handed on unchanged.
    /// </summary>
    private static async Task<Refusal?> CheckBodyAsync(HttpContext context)
    {
        if (!HttpMethods.IsPost(context.Request.Method))
        {
            return null;
        }

        var body = new MemoryStream();
        context.Response.RegisterForDispose(body);
        try
        {
            await context.Request.Body.CopyToAsync(body, context.RequestAborted);
        }
        catch (BadHttpRequestException rejected)
        {
            return new Refusal(rejected.StatusCode, "REQUEST_NOT_ACCEPTED",
                rejected.StatusCode == StatusCodes.Status413PayloadTooLarge
                    ? "The request body is larger than 64 KB."
                    : "The request body could not be read.");
        }

        if (FirstCharacter(body.GetBuffer().AsSpan(0, (int)body.Length)) == (byte)'[')
        {
            return new Refusal(StatusCodes.Status400BadRequest, "BATCH_NOT_ALLOWED", "Send one message per request.");
        }

        body.Position = 0;
        context.Request.Body = body;
        return null;
    }

    private static byte FirstCharacter(ReadOnlySpan<byte> json)
    {
        ReadOnlySpan<byte> byteOrderMark = [0xEF, 0xBB, 0xBF];
        json = json.StartsWith(byteOrderMark) ? json[byteOrderMark.Length..] : json;
        json = json.TrimStart(" \t\r\n"u8);
        return json.IsEmpty ? (byte)0 : json[0];
    }

    private async Task RefuseAsync(HttpContext context, Refusal refusal, McpRequestNumber requestNumber)
    {
        logger.LogInformation(
            "Request {RequestNumber} was refused: {StatusCode} {Code}", requestNumber.Value, refusal.StatusCode, refusal.Code);

        context.Response.StatusCode = refusal.StatusCode;
        if (refusal.StatusCode == StatusCodes.Status401Unauthorized)
        {
            context.Response.Headers.WWWAuthenticate = "Bearer";
        }

        await context.Response.WriteAsJsonAsync(
            new { code = refusal.Code, message = refusal.Message, request_number = requestNumber.Value },
            context.RequestAborted);
    }

    private sealed record Refusal(int StatusCode, string Code, string Message)
    {
        public static readonly Refusal NotFound = new(StatusCodes.Status404NotFound, "NOT_FOUND", "Not found.");

        public static readonly Refusal Unauthorized = new(
            StatusCodes.Status401Unauthorized, "UNAUTHORIZED", "Send a valid bearer token.");

        public static readonly Refusal LocalOnly = new(
            StatusCodes.Status403Forbidden, "LOCAL_ONLY", "This server answers only local requests.");
    }
}
