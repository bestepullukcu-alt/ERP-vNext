using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Diten.CrmService.Api.Authorization;

/// <summary>
/// MOD-0149-FU01 DL-2 (K-FC-15) — a <c>[HasPermission]</c> refusal answers CRM's own envelope instead of ASP.NET's
/// ProblemDetails: 403, <c>{ data: null, errors: ["This needs &lt;key&gt;.", "permission_denied"], statusCode: 403,
/// isSuccessful: false }</c>. Only a Forbidden result of an AUTHENTICATED caller whose failed requirements include a
/// <see cref="PermissionRequirement"/> is rewritten; success, 401 (Challenged), an anonymous Forbid, any other requirement's
/// refusal and an already-started response go to the default handler unchanged. The handler never changes the decision:
/// it only writes the refusal's body. Pattern: Inventory <c>ContractAuthorizationResultHandler</c>.
/// </summary>
public sealed class CrmPermissionDeniedResultHandler : IAuthorizationMiddlewareResultHandler
{
    public const string PermissionDeniedCode = "permission_denied";

    private readonly AuthorizationMiddlewareResultHandler _default = new();
    private readonly Microsoft.AspNetCore.Mvc.JsonOptions _json;

    public CrmPermissionDeniedResultHandler(IOptions<Microsoft.AspNetCore.Mvc.JsonOptions> json)
    {
        ArgumentNullException.ThrowIfNull(json);
        _json = json.Value;
    }

    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(authorizeResult);

        var missing = authorizeResult.Forbidden && context.User.Identity?.IsAuthenticated == true
            ? MissingPermissions(authorizeResult.AuthorizationFailure)
            : [];
        if (missing.Count == 0 || context.Response.HasStarted)
        {
            await _default.HandleAsync(next, context, policy, authorizeResult);
            return;
        }

        // The same envelope and serializer settings a controller's 403 (CustomBaseController → StatusCode(403, response)) uses;
        // the content type is written, so UseStatusCodePages adds no ProblemDetails.
        var body = Response<object>.Fail(new[] { "This needs " + string.Join(" and ", missing) + ".", PermissionDeniedCode },
            StatusCodes.Status403Forbidden);
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        await context.Response.WriteAsJsonAsync(body, _json.JsonSerializerOptions, "application/json; charset=utf-8", context.RequestAborted);
    }

    /// <summary>The failed permission keys, in the order they failed, case kept, each once.</summary>
    private static IReadOnlyList<string> MissingPermissions(AuthorizationFailure? failure)
        => failure?.FailedRequirements.OfType<PermissionRequirement>()
               .Select(r => r.Permission)
               .Distinct(StringComparer.Ordinal)
               .ToList()
           ?? [];
}
