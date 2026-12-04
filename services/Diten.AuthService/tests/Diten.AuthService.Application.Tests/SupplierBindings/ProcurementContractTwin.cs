using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 — THE CONTRACT TWIN of MOD-0140's eligibility endpoint: a REAL HTTP server on a loopback port (the
/// production <c>SupplierEligibilityClient</c> reaches it through a real <c>HttpClient</c> and a real socket), whose
/// bodies come from the frozen contract file (<see cref="SupplierEligibilityContract"/>).
///
/// <para>It answers per supplier code, so test classes sharing one host never see each other's answers. A code nobody
/// configured answers the contract's 404 UNKNOWN_SUPPLIER. Every request is recorded with the headers the contract and
/// the pack care about.</para>
/// </summary>
public sealed class ProcurementContractTwin : IAsyncDisposable
{
    public sealed record Answer(int Status, string? Body, TimeSpan Delay = default, bool AbortConnection = false);

    public sealed record Request(string SupplierCode, string? Authorization, string? LegalEntityId, string? CorrelationId);

    private readonly ConcurrentDictionary<string, Answer> _answers = new(StringComparer.Ordinal);
    private readonly ConcurrentQueue<Request> _requests = new();
    private readonly WebApplication _app;

    private ProcurementContractTwin(WebApplication app)
    {
        _app = app;
    }

    public string BaseUrl { get; private set; } = string.Empty;

    public IReadOnlyList<Request> Requests => _requests.ToArray();

    public IReadOnlyList<Request> RequestsFor(string supplierCode) =>
        _requests.Where(request => request.SupplierCode == supplierCode).ToArray();

    public static ProcurementContractTwin Start()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        var app = builder.Build();
        var twin = new ProcurementContractTwin(app);

        // The route is the contract's: servers[0].url + the eligibility path.
        app.MapGet(SupplierEligibilityContract.EligibilityRouteTemplate, async (HttpContext context, string supplierId) =>
        {
            twin._requests.Enqueue(new Request(
                supplierId,
                context.Request.Headers.Authorization.FirstOrDefault(),
                context.Request.Headers["X-Legal-Entity-Id"].FirstOrDefault(),
                context.Request.Headers["X-Correlation-Id"].FirstOrDefault()));

            var answer = twin._answers.TryGetValue(supplierId, out var configured)
                ? configured
                : new Answer(StatusCodes.Status404NotFound, SupplierEligibilityContract.UnknownSupplier().ToJsonString());

            if (answer.Delay > TimeSpan.Zero)
            {
                try
                {
                    await Task.Delay(answer.Delay, context.RequestAborted);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }

            if (answer.AbortConnection)
            {
                context.Abort();
                return;
            }

            context.Response.StatusCode = answer.Status;
            if (answer.Body is not null)
            {
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(answer.Body);
            }
        });

        app.StartAsync().GetAwaiter().GetResult();
        twin.BaseUrl = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        return twin;
    }

    public void Answers(string supplierCode, Answer answer) => _answers[supplierCode] = answer;

    /// <summary>200 — the contract's example with the three binding conditions true and the given canonical code.</summary>
    public void Eligible(string supplierCode, string canonicalCode, Guid? supplierMasterId = null) =>
        Answers(supplierCode, Ok(EligibleBody(canonicalCode, supplierMasterId)));

    /// <summary>200 with a body derived from the contract example by <paramref name="change"/>.</summary>
    public void EligibleExcept(string supplierCode, string canonicalCode, Action<JsonObject> change)
    {
        var body = EligibleBody(canonicalCode, null);
        change(body);
        Answers(supplierCode, Ok(body));
    }

    public void UnknownSupplier(string supplierCode) =>
        Answers(supplierCode, new Answer(StatusCodes.Status404NotFound, SupplierEligibilityContract.UnknownSupplier().ToJsonString()));

    public void UnknownLegalEntity(string supplierCode) =>
        Answers(supplierCode, new Answer(StatusCodes.Status404NotFound, SupplierEligibilityContract.UnknownLegalEntity().ToJsonString()));

    public void Forbidden(string supplierCode) =>
        Answers(supplierCode, new Answer(StatusCodes.Status403Forbidden, SupplierEligibilityContract.LegalEntityLookupForbidden().ToJsonString()));

    public void DependencyUnavailable(string supplierCode) =>
        Answers(supplierCode, new Answer(StatusCodes.Status503ServiceUnavailable, SupplierEligibilityContract.DependencyUnavailable().ToJsonString()));

    public static Answer Ok(JsonObject body) => new(StatusCodes.Status200OK, body.ToJsonString());

    /// <summary>The contract's 200 example, moved to "may be bound": Active, Approved, purchasing enabled, eligible.</summary>
    public static JsonObject EligibleBody(string canonicalCode, Guid? supplierMasterId)
    {
        var body = SupplierEligibilityContract.EligibilityExample();
        body["supplierId"] = canonicalCode;
        if (supplierMasterId is { } masterId) body["supplierMasterId"] = masterId.ToString("D");
        body["relationshipExists"] = true;
        body["status"] = "Active";
        body["onboardingStatus"] = "Approved";
        body["purchasingEnabled"] = true;
        body["eligibleForTransactions"] = true;
        return body;
    }

    /// <summary>
    /// MOD-0140's response envelope as Procurement serves it today (<c>Response&lt;T&gt;</c>, camelCase:
    /// <c>{ data, statusCode, isSuccessful, errors }</c>; <c>CustomBaseController.CreateActionResultInstance</c>).
    /// A success carries the contract body in <c>data</c>; a failure carries <c>data: null</c> and its code in
    /// <c>errors</c> (<c>Response.Fail("UNKNOWN_SUPPLIER", 404)</c>, <c>SupplierQueryHandlers.cs:86,94</c>).
    /// </summary>
    public static Answer Enveloped(int status, JsonObject? data, params string[] errors) =>
        new(status, new JsonObject
        {
            ["data"] = data,
            ["statusCode"] = status,
            ["isSuccessful"] = status is >= 200 and < 300,
            ["errors"] = new JsonArray(errors.Select(error => (JsonNode)JsonValue.Create(error)!).ToArray())
        }.ToJsonString());

    public async ValueTask DisposeAsync()
    {
        await _app.StopAsync();
        await _app.DisposeAsync();
    }
}
