using Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.StockBehaviour;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Domain.ValueObjects;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Handlers.CommandHandlers;

/// <summary>
/// MOD-0290-FU07 DL-1 (pack §12): 4–12 digits (422 GS1_PREFIX_INVALID); not equal to, a prefix of or an extension of
/// an active prefix, and unique in the tenant (409 GS1_PREFIX_CONFLICT). The same Idempotency-Key and body answers the
/// same prefix without a second write.
/// </summary>
public sealed class AddGs1CompanyPrefixHandler(
    ProductIdentifierTargets targets,
    IGs1CompanyPrefixRepository prefixes,
    TimeProvider clock)
    : IRequestHandler<AddGs1CompanyPrefixCommand, Response<Gs1CompanyPrefixView>>
{
    public async Task<Response<Gs1CompanyPrefixView>> Handle(AddGs1CompanyPrefixCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (!targets.Permitted(ProductIdentifierPermissions.ManageGs1CompanyPrefixes))
            return Fail(ProductIdentifierCodes.Forbidden, 403);
        if (command.OperationId == Guid.Empty) return Fail(ProductIdentifierCodes.Invalid, 400);
        if (!Gs1Rules.IsValidPrefix(command.Prefix)) return Fail(ProductIdentifierCodes.PrefixInvalid, 422);
        if (!prefixes.Ready) return Fail(ProductIdentifierCodes.StoreUnavailable, 503);

        var fingerprint = StockBehaviourPlan.Fingerprint("gs1-company-prefix-add", Guid.Empty, 0, new { command.Prefix });
        if (await prefixes.GetByAddOperationAsync(command.OperationId, cancellationToken) is { } replayed)
            return string.Equals(replayed.AddCommand?.Fingerprint, fingerprint, StringComparison.Ordinal)
                ? Response<Gs1CompanyPrefixView>.Success(Gs1CompanyPrefixView.Of(replayed, replay: true), 201)
                : Fail(ProductIdentifierCodes.IdempotencyKeyConflict, 409);

        var known = await prefixes.GetAllAsync(cancellationToken);
        if (known.Any(prefix => prefix.Prefix == command.Prefix)
            || Gs1Rules.PrefixConflicts(command.Prefix!, known
                .Where(prefix => prefix.Status == Gs1CompanyPrefixStatus.Active).Select(prefix => prefix.Prefix)))
            return Fail(ProductIdentifierCodes.PrefixConflict, 409);

        var now = clock.GetUtcNow().ToUniversalTime();
        var mark = new ProductIdentifierCommandMark(command.OperationId, fingerprint, 0);
        var written = await prefixes.InsertAsync(new Gs1CompanyPrefix
        {
            Id = Guid.NewGuid(), Prefix = command.Prefix!, Status = Gs1CompanyPrefixStatus.Active, ValidFrom = now,
            Version = 0, AddCommand = mark, LastCommand = mark
        }, cancellationToken);
        if (written.Outcome != ProductIdentifierWriteOutcome.Written || written.Prefix is null)
            return written.Outcome == ProductIdentifierWriteOutcome.GtinConflict
                ? Fail(ProductIdentifierCodes.PrefixConflict, 409)
                : Fail(ProductIdentifierCodes.Of(written.Outcome).Code, ProductIdentifierCodes.Of(written.Outcome).Status);
        command.AuditDetails.Set(ProductIdentifierAudit.EventKey, ProductIdentifierAudit.PrefixAdded);
        command.AuditDetails.Set("gs1CompanyPrefixId", written.Prefix.Id);
        command.AuditDetails.Created("prefix", written.Prefix.Prefix);
        return Response<Gs1CompanyPrefixView>.Success(Gs1CompanyPrefixView.Of(written.Prefix), 201);
    }

    private static Response<Gs1CompanyPrefixView> Fail(string code, int status) => Response<Gs1CompanyPrefixView>.Fail(code, status);
}
