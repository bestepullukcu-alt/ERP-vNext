using Diten.InventoryService.Api.ThirdPartyLogistics;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.ThirdPartyLogistics;

/// <summary>
/// The plumbing the MOD-0179 controllers share (draft §1 rules 6–7): the idempotency key of header + body, the If-Match version, the body
/// reader and the localized 400. A shape failure — the controller's own or the service's validation behaviour's — is answered as
/// <c>VALIDATION_FAILED</c> (pack §8.15). No business rule, no route and NO permission here: the routes and the action-level
/// <c>[HasPermission]</c> are the three concrete controllers' (pack §14, AC-7).
/// </summary>
public abstract class ThirdPartyControllerBase : CustomBaseController
{
    protected ThirdPartyControllerBase(ThirdPartySupport support) => Support = support;

    protected ThirdPartySupport Support { get; }

    /// <summary>null = the key is fine; otherwise what is wrong with it.</summary>
    protected string? KeyError(string? body, out string key)
        => ThirdPartySupport.KeyError(Request.Headers[InventoryContract.IdempotencyKeyHeader].ToString(), body, out key);

    /// <summary>The If-Match version (−1 = unreadable, never matches); null = the header is missing.</summary>
    protected int? IfMatch()
    {
        var header = Request.Headers[InventoryContract.IfMatchHeader].ToString();
        return string.IsNullOrWhiteSpace(header) ? null : ThirdPartySupport.ExpectedVersion(header);
    }

    protected Task<ThirdPartyRequestReader.ReadResult<T>> ReadAsync<T>(IReadOnlySet<string> members, Func<ThirdPartyRequestReader.Body, T> map, CancellationToken ct)
        where T : class => ThirdPartyRequestReader.ReadAsync(Request.Body, members, map, ct);

    protected IActionResult Invalid(string? detail)
        => ContractFailure(StatusCodes.Status400BadRequest, ThirdPartyErrorCodes.ValidationFailed,
            Support.Text(ThirdPartyText.ErrorKey(ThirdPartyErrorCodes.ValidationFailed), detail ?? "The request is malformed."));

    /// <summary>The handler's answer on the wire; the validation behaviour's generic 400 becomes <c>VALIDATION_FAILED</c> with its localized text.</summary>
    protected IActionResult Result<T>(Response<T> response)
        => response is { IsSuccessful: false, StatusCode: StatusCodes.Status400BadRequest, ErrorCode: InventoryErrorCodes.InvalidRequest }
            ? Invalid(string.Join(" ", response.Errors))
            : CreateActionResultInstance(response);

    /// <summary>The answer with its <c>ETag: W/"version"</c> when it carries a record.</summary>
    protected IActionResult WithETag<T>(Response<T> response, Func<T, int> version)
    {
        if (response.IsSuccessful && response.Data is not null) Response.Headers.ETag = $"W/\"{version(response.Data)}\"";
        return Result(response);
    }
}
