using Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.StockBehaviour;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Handlers.CommandHandlers;

/// <summary>MOD-0290-FU07 DL-1 — Active → Retired at the expected version; the same Idempotency-Key is a replay.</summary>
public sealed class RetireGs1CompanyPrefixHandler(
    ProductIdentifierTargets targets,
    IGs1CompanyPrefixRepository prefixes,
    TimeProvider clock)
    : IRequestHandler<RetireGs1CompanyPrefixCommand, Response<Gs1CompanyPrefixView>>
{
    public async Task<Response<Gs1CompanyPrefixView>> Handle(RetireGs1CompanyPrefixCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (!targets.Permitted(ProductIdentifierPermissions.ManageGs1CompanyPrefixes))
            return Fail(ProductIdentifierCodes.Forbidden, 403);
        if (command.Gs1CompanyPrefixId == Guid.Empty || command.OperationId == Guid.Empty
            || command.ExpectedVersion < 0 || command.ExpectedVersion == int.MaxValue)
            return Fail(ProductIdentifierCodes.Invalid, 400);
        if (!prefixes.Ready) return Fail(ProductIdentifierCodes.StoreUnavailable, 503);
        var prefix = await prefixes.GetByIdAsync(command.Gs1CompanyPrefixId, cancellationToken);
        if (prefix is null) return Fail(ProductIdentifierCodes.NotFound, 404);

        var fingerprint = StockBehaviourPlan.Fingerprint("gs1-company-prefix-retire", prefix.Id, command.ExpectedVersion, new { });
        if (prefix.LastCommand is { } last && last.OperationId == command.OperationId)
            return string.Equals(last.Fingerprint, fingerprint, StringComparison.Ordinal)
                ? Response<Gs1CompanyPrefixView>.Success(Gs1CompanyPrefixView.Of(prefix, replay: true), 200)
                : Fail(ProductIdentifierCodes.IdempotencyKeyConflict, 409);
        if (prefix.Version != command.ExpectedVersion || prefix.Status != Gs1CompanyPrefixStatus.Active)
            return Fail(ProductIdentifierCodes.VersionConflict, 409);

        var written = await prefixes.RetireAsync(prefix.Id, command.ExpectedVersion,
            new ProductIdentifierCommandMark(command.OperationId, fingerprint, command.ExpectedVersion + 1),
            clock.GetUtcNow().ToUniversalTime(), cancellationToken);
        if (written.Outcome == ProductIdentifierWriteOutcome.Replay && written.Prefix is { } same)
            return Response<Gs1CompanyPrefixView>.Success(Gs1CompanyPrefixView.Of(same, replay: true), 200);
        if (written.Outcome != ProductIdentifierWriteOutcome.Written || written.Prefix is null)
        {
            var (status, code) = ProductIdentifierCodes.Of(written.Outcome);
            return Fail(code, status);
        }
        command.AuditDetails.Set(ProductIdentifierAudit.EventKey, ProductIdentifierAudit.PrefixRetired);
        command.AuditDetails.Set("gs1CompanyPrefixId", written.Prefix.Id);
        command.AuditDetails.Change("status", Gs1CompanyPrefixStatus.Active.ToString(), Gs1CompanyPrefixStatus.Retired.ToString());
        return Response<Gs1CompanyPrefixView>.Success(Gs1CompanyPrefixView.Of(written.Prefix), 200);
    }

    private static Response<Gs1CompanyPrefixView> Fail(string code, int status) => Response<Gs1CompanyPrefixView>.Fail(code, status);
}
