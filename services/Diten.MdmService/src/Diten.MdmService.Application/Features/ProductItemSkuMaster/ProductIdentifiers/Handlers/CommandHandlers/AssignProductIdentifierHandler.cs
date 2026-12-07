using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.StockBehaviour;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Domain.ValueObjects;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Handlers.CommandHandlers;

/*
 * MOD-0290-FU07 DL-1 — the ledger's assignment (pack §12, in this order): the key; the GTIN's digits (8 / 12 / 13 / 14,
 * padded to GTIN-14, check digit); the level (no sales box — the Finished Good door's) and the target kind it binds to;
 * the ledger's readiness (K-15); the replay of the same Idempotency-Key; the target in this tenant and — a Finished Good
 * or LSKU — inside the caller's legal-entity scope (K-14, a 404 like an unknown one); the status matrix; the Own prefix
 * rule (ACTIVE prefixes only, never a GTIN-8); one active GTIN per target and level; the GTIN held nowhere in the tenant
 * (any level, Retired included — AK-3), then ONE insert that the unique indexes guard against the race.
 */
public sealed class AssignProductIdentifierHandler(
    ProductIdentifierTargets targets,
    IProductIdentifierRepository identifiers,
    IGs1CompanyPrefixRepository prefixes,
    TimeProvider clock)
    : IRequestHandler<AssignProductIdentifierCommand, Response<ProductIdentifierView>>
{
    public async Task<Response<ProductIdentifierView>> Handle(
        AssignProductIdentifierCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (!targets.Permitted(ProductIdentifierPermissions.Assign))
            return Fail(ProductIdentifierCodes.Forbidden, 403);
        if (command.OperationId == Guid.Empty || command.TargetId == Guid.Empty
            || !ProductIdentifierParse.TryEnum<ProductIdentifierPackagingLevel>(command.PackagingLevel, out var level)
            || !ProductIdentifierParse.TryEnum<ProductIdentifierTargetKind>(command.TargetKind, out var kind)
            || !ProductIdentifierParse.TryEnum<ProductIdentifierOrigin>(command.Origin, out var origin))
            return Fail(ProductIdentifierCodes.Invalid, 400);
        if (Gs1Rules.ToGtin14(command.Gtin) is not { } gtin)
            return Fail(ProductIdentifierCodes.GtinInvalid, 422);
        if (level == ProductIdentifierPackagingLevel.SalesBox)
            return Fail(ProductIdentifierCodes.UseFinishedGoodEndpoint, 422);
        if (ProductIdentifierParse.KindOf(level) != kind)
            return Fail(ProductIdentifierCodes.LevelTargetMismatch, 422);
        if (!identifiers.Ready) return Fail(ProductIdentifierCodes.StoreUnavailable, 503);

        var fingerprint = StockBehaviourPlan.Fingerprint("product-identifier-assign", command.TargetId, 0,
            new { gtin, level, kind, origin });
        if (await identifiers.GetByAssignOperationAsync(command.OperationId, cancellationToken) is { } replayed)
            return string.Equals(replayed.AssignCommand?.Fingerprint, fingerprint, StringComparison.Ordinal)
                ? Response<ProductIdentifierView>.Success(ProductIdentifierView.Of(replayed, null, replay: true), 201)
                : Fail(ProductIdentifierCodes.IdempotencyKeyConflict, 409);

        var target = await targets.LoadAsync(kind, command.TargetId, cancellationToken);
        if (target is null) return Fail(ProductIdentifierCodes.TargetNotFound, 404);
        var scope = await targets.ScopeForAsync(ProductIdentifierPermissions.Assign, target, cancellationToken);
        if (scope is { IsResolved: false })
            return Fail(scope.FailureCode ?? ProductIdentifierCodes.TargetNotFound, scope.FailureStatus);
        // K-14: a Finished Good / LSKU outside the caller's legal-entity scope is not found.
        if (!await targets.InScopeAsync(scope, target, cancellationToken))
            return Fail(ProductIdentifierCodes.TargetNotFound, 404);
        if (target.IsCancelledDraft) return Fail(ProductIdentifierCodes.TargetDraftCancelled, 409);
        if (target.IsRetired) return Fail(ProductIdentifierCodes.TargetRetired, 409);

        Guid? prefixId = null;
        if (origin == ProductIdentifierOrigin.Own)
        {
            var known = await prefixes.GetAllAsync(cancellationToken);
            // Only ACTIVE prefixes make a GTIN Own; a retired prefix keeps its old GTINs but takes no new one (pack §12).
            var active = known.Where(prefix => prefix.Status == Gs1CompanyPrefixStatus.Active).ToList();
            var match = Gs1Rules.OwnPrefix(command.Gtin!, gtin, active, prefix => prefix.Prefix);
            if (match is null) return Fail(ProductIdentifierCodes.PrefixMismatch, 422);
            prefixId = match.Id;
        }

        var ofTarget = await identifiers.GetOfTargetAsync(kind, target.Id, cancellationToken);
        if (ofTarget.Any(row => row.PackagingLevel == level && row.Status == ProductIdentifierStatus.Active))
            return Fail(ProductIdentifierCodes.LevelOccupied, 409);
        // AK-3: held anywhere in the tenant — another level or target, a retired row, or a Finished Good's sales box the
        // migration has not moved into the ledger yet.
        if (await identifiers.GetByGtinAsync(gtin, cancellationToken) is not null
            || (await identifiers.GetFinishedGoodHoldersAsync(gtin, cancellationToken)).Count > 0)
            return Fail(ProductIdentifierCodes.GtinConflict, 409);

        var now = clock.GetUtcNow().ToUniversalTime();
        var mark = new ProductIdentifierCommandMark(command.OperationId, fingerprint, 0);
        var row = new ProductIdentifier
        {
            Id = Guid.NewGuid(), Gtin = gtin, PackagingLevel = level, TargetKind = kind, TargetId = target.Id,
            TargetCode = target.CanonicalCode, Origin = origin, Gs1CompanyPrefixId = prefixId,
            Status = ProductIdentifierStatus.Active, AssignedAt = now, Version = 0, AssignCommand = mark, LastCommand = mark
        };
        var written = await identifiers.InsertAsync(row, cancellationToken);
        if (written.Outcome != ProductIdentifierWriteOutcome.Written || written.Row is null)
        {
            var (status, code) = ProductIdentifierCodes.Of(written.Outcome);
            return Fail(code, status);
        }
        ProductIdentifierAudit.Row(command.AuditDetails, ProductIdentifierAudit.Assigned, written.Row);
        return Response<ProductIdentifierView>.Success(ProductIdentifierView.Of(written.Row, target.PublishedStatus), 201);
    }

    private static Response<ProductIdentifierView> Fail(string code, int status) =>
        Response<ProductIdentifierView>.Fail(code, status);
}
