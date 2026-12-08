using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.StockBehaviour;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Handlers.CommandHandlers;

/// <summary>
/// MOD-0290-FU07 DL-1 — withdraws a row (soft delete, GTIN free again) only while its target is a draft; any other
/// target status is 409 GTIN_WITHDRAW_NOT_DRAFT (pack §12 matrix). A sales-box row is the Finished Good door's (422).
/// </summary>
public sealed class WithdrawProductIdentifierHandler(
    ProductIdentifierTargets targets,
    IProductIdentifierRepository identifiers,
    TimeProvider clock)
    : IRequestHandler<WithdrawProductIdentifierCommand, Response<ProductIdentifierView>>
{
    public async Task<Response<ProductIdentifierView>> Handle(
        WithdrawProductIdentifierCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (!targets.Permitted(ProductIdentifierPermissions.Assign))
            return Fail(ProductIdentifierCodes.Forbidden, 403);
        if (command.ProductIdentifierId == Guid.Empty || command.OperationId == Guid.Empty
            || command.ExpectedVersion < 0 || command.ExpectedVersion == int.MaxValue)
            return Fail(ProductIdentifierCodes.Invalid, 400);
        if (!identifiers.Ready) return Fail(ProductIdentifierCodes.StoreUnavailable, 503);

        var fingerprint = StockBehaviourPlan.Fingerprint("product-identifier-withdraw", command.ProductIdentifierId,
            command.ExpectedVersion, new { });
        // A withdrawn row is read too: the same withdraw again is its replay.
        var row = await identifiers.GetByIdIncludingWithdrawnAsync(command.ProductIdentifierId, cancellationToken);
        if (row is null) return Fail(ProductIdentifierCodes.NotFound, 404);
        var target = await targets.LoadAsync(row.TargetKind, row.TargetId, cancellationToken);
        var scope = target is null ? null
            : await targets.ScopeForAsync(ProductIdentifierPermissions.Assign, target, cancellationToken);
        if (scope is { IsResolved: false }) return Fail(scope.FailureCode ?? ProductIdentifierCodes.NotFound, scope.FailureStatus);
        if (target is not null && !await targets.InScopeAsync(scope, target, cancellationToken))
            return Fail(ProductIdentifierCodes.NotFound, 404);
        if (row.LastCommand is { } last && last.OperationId == command.OperationId)
            return string.Equals(last.Fingerprint, fingerprint, StringComparison.Ordinal)
                ? Response<ProductIdentifierView>.Success(ProductIdentifierView.Of(row, target?.PublishedStatus, replay: true), 200)
                : Fail(ProductIdentifierCodes.IdempotencyKeyConflict, 409);
        if (row.IsDeleted || target is null) return Fail(ProductIdentifierCodes.NotFound, 404);
        if (row.PackagingLevel == ProductIdentifierPackagingLevel.SalesBox)
            return Fail(ProductIdentifierCodes.UseFinishedGoodEndpoint, 422);
        if (!target.IsDraft) return Fail(ProductIdentifierCodes.WithdrawNotDraft, 409);
        if (row.Version != command.ExpectedVersion) return Fail(ProductIdentifierCodes.VersionConflict, 409);

        var written = await identifiers.WithdrawAsync(row.Id, command.ExpectedVersion,
            ProductIdentifierCodes.WithdrawnByCommand,
            new ProductIdentifierCommandMark(command.OperationId, fingerprint, command.ExpectedVersion + 1),
            clock.GetUtcNow().ToUniversalTime(), cancellationToken);
        if (written.Outcome == ProductIdentifierWriteOutcome.Replay && written.Row is { } same)
            return Response<ProductIdentifierView>.Success(ProductIdentifierView.Of(same, target.PublishedStatus, replay: true), 200);
        if (written.Outcome != ProductIdentifierWriteOutcome.Written || written.Row is null)
        {
            var (status, code) = ProductIdentifierCodes.Of(written.Outcome);
            return Fail(code, status);
        }
        command.AuditDetails.Set(ProductIdentifierAudit.EventKey, ProductIdentifierAudit.Withdrawn);
        command.AuditDetails.Set("productIdentifierId", written.Row.Id);
        command.AuditDetails.Change("gtin", written.Row.Gtin, null);
        command.AuditDetails.Change("targetId", written.Row.TargetId, null);
        return Response<ProductIdentifierView>.Success(ProductIdentifierView.Of(written.Row, target.PublishedStatus), 200);
    }

    private static Response<ProductIdentifierView> Fail(string code, int status) =>
        Response<ProductIdentifierView>.Fail(code, status);
}
