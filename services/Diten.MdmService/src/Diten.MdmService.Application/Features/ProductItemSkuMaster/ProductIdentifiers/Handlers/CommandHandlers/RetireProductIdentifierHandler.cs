using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.StockBehaviour;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Handlers.CommandHandlers;

/// <summary>
/// MOD-0290-FU07 DL-1 — Active → Retired with a reason (1–500, pack §12). Allowed in every target status, a retired
/// target included (matrix); a sales-box row is the Finished Good door's (422). The same Idempotency-Key and body
/// answers the same result without a second write.
/// </summary>
public sealed class RetireProductIdentifierHandler(
    ProductIdentifierTargets targets,
    IProductIdentifierRepository identifiers,
    TimeProvider clock)
    : IRequestHandler<RetireProductIdentifierCommand, Response<ProductIdentifierView>>
{
    public async Task<Response<ProductIdentifierView>> Handle(
        RetireProductIdentifierCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (!targets.Permitted(ProductIdentifierPermissions.Retire))
            return Fail(ProductIdentifierCodes.Forbidden, 403);
        var reason = command.Reason?.Trim();
        if (command.ProductIdentifierId == Guid.Empty || command.OperationId == Guid.Empty
            || command.ExpectedVersion < 0 || command.ExpectedVersion == int.MaxValue)
            return Fail(ProductIdentifierCodes.Invalid, 400);
        if (string.IsNullOrEmpty(reason) || reason.Length > ProductIdentifierCodes.MaximumReasonLength)
            return Fail(ProductIdentifierCodes.ReasonRequired, 400);
        if (!identifiers.Ready) return Fail(ProductIdentifierCodes.StoreUnavailable, 503);

        var row = await identifiers.GetByIdAsync(command.ProductIdentifierId, cancellationToken);
        if (row is null) return Fail(ProductIdentifierCodes.NotFound, 404);
        var target = await targets.LoadAsync(row.TargetKind, row.TargetId, cancellationToken);
        if (target is null) return Fail(ProductIdentifierCodes.NotFound, 404);
        var scope = await targets.ScopeForAsync(ProductIdentifierPermissions.Retire, target, cancellationToken);
        if (scope is { IsResolved: false }) return Fail(scope.FailureCode ?? ProductIdentifierCodes.NotFound, scope.FailureStatus);
        if (!await targets.InScopeAsync(scope, target, cancellationToken)) return Fail(ProductIdentifierCodes.NotFound, 404);
        if (row.PackagingLevel == ProductIdentifierPackagingLevel.SalesBox)
            return Fail(ProductIdentifierCodes.UseFinishedGoodEndpoint, 422);

        var fingerprint = StockBehaviourPlan.Fingerprint("product-identifier-retire", row.Id, command.ExpectedVersion,
            new { reason });
        if (row.LastCommand is { } last && last.OperationId == command.OperationId)
            return string.Equals(last.Fingerprint, fingerprint, StringComparison.Ordinal)
                ? Response<ProductIdentifierView>.Success(ProductIdentifierView.Of(row, target.PublishedStatus, replay: true), 200)
                : Fail(ProductIdentifierCodes.IdempotencyKeyConflict, 409);
        if (row.Version != command.ExpectedVersion || row.Status != ProductIdentifierStatus.Active)
            return Fail(ProductIdentifierCodes.VersionConflict, 409);

        var written = await identifiers.RetireAsync(row.Id, command.ExpectedVersion, reason,
            new ProductIdentifierCommandMark(command.OperationId, fingerprint, command.ExpectedVersion + 1),
            clock.GetUtcNow().ToUniversalTime(), cancellationToken);
        if (written.Outcome == ProductIdentifierWriteOutcome.Replay && written.Row is { } same)
            return Response<ProductIdentifierView>.Success(ProductIdentifierView.Of(same, target.PublishedStatus, replay: true), 200);
        if (written.Outcome != ProductIdentifierWriteOutcome.Written || written.Row is null)
        {
            var (status, code) = ProductIdentifierCodes.Of(written.Outcome);
            return Fail(code, status);
        }
        command.AuditDetails.Set(ProductIdentifierAudit.EventKey, ProductIdentifierAudit.Retired);
        command.AuditDetails.Set("productIdentifierId", written.Row.Id);
        command.AuditDetails.Set("gtin", written.Row.Gtin);
        command.AuditDetails.Change("status", ProductIdentifierStatus.Active.ToString(), ProductIdentifierStatus.Retired.ToString());
        // The free-text reason stays on the row; the record carries only that one was given (FU04 FIX1-EK rule).
        command.AuditDetails.Set("reasonProvided", true);
        return Response<ProductIdentifierView>.Success(ProductIdentifierView.Of(written.Row, target.PublishedStatus), 200);
    }

    private static Response<ProductIdentifierView> Fail(string code, int status) =>
        Response<ProductIdentifierView>.Fail(code, status);
}
