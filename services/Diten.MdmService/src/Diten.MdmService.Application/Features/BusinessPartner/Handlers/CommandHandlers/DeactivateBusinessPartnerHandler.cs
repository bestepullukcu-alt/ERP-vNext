using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Handlers.CommandHandlers;

public sealed class DeactivateBusinessPartnerHandler : IRequestHandler<Commands.DeactivateBusinessPartnerCommand, Response<NoContent>>
{
    private readonly IBusinessPartnerRepository _repository;

    public DeactivateBusinessPartnerHandler(IBusinessPartnerRepository repository)
    {
        _repository = repository;
    }

    public Task<Response<NoContent>> Handle(Commands.DeactivateBusinessPartnerCommand request, CancellationToken cancellationToken)
        => BusinessPartnerStatusChange.RunAsync(
            _repository, request.BusinessPartnerId, request.Request, request.Actor, request.CorrelationId, request.AuditDetails,
            from: BusinessPartnerStatus.Active, to: BusinessPartnerStatus.Inactive,
            eventType: BusinessPartnerHistoryEntry.EventDeactivated,
            alreadyThere: BusinessPartnerErrorCodes.AlreadyInactive, cancellationToken);
}

/// <summary>
/// §8.2 — the one status move both lifecycle commands make: Active ⇄ Inactive, with a reason, on the version the
/// decision was made on. A move to the status the partner already has is its own 409; a stale version is a 409 that
/// writes nothing.
/// </summary>
internal static class BusinessPartnerStatusChange
{
    public static async Task<Response<NoContent>> RunAsync(
        IBusinessPartnerRepository repository, Guid id, BusinessPartnerStatusChangeRequest request, string? actor,
        string? correlationId, AuditDetails audit, BusinessPartnerStatus from, BusinessPartnerStatus to, string eventType,
        string alreadyThere, CancellationToken cancellationToken)
    {
        var stored = await repository.GetByIdAsync(id, cancellationToken);
        if (stored is null)
        {
            return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.NotFound);
        }

        var fromName = from.ToString();
        var toName = to.ToString();
        if (string.Equals(stored.Status, toName, StringComparison.Ordinal))
        {
            return BusinessPartnerRefusal.Fail<NoContent>(alreadyThere);
        }

        var expectedVersion = request.ExpectedVersion!.Value;
        if (stored.Version != expectedVersion)
        {
            return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.VersionConflict);
        }

        var reason = request.Reason!.Trim();
        var history = BusinessPartnerHistory.Entry(eventType, actor, correlationId);
        history.ChangedFields = ["Status"];
        history.ValuesBefore["Status"] = stored.Status;
        history.ValuesAfter["Status"] = toName;
        history.Reason = reason;

        // §21 — previous / next status and the reason.
        audit.Change("Status", stored.Status, toName);
        audit.Set("Reason", reason);

        var outcome = await repository.ChangeStatusWithHistoryAsync(
            id, expectedVersion, fromName, toName, reason, actor, history, cancellationToken);
        switch (outcome)
        {
            case BusinessPartnerWriteOutcome.Written:
                return Response<NoContent>.SuccessWithoutData(204);
            case BusinessPartnerWriteOutcome.Stale:
                var current = await repository.GetByIdAsync(id, cancellationToken);
                if (current is null) return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.NotFound);
                return BusinessPartnerRefusal.Fail<NoContent>(
                    string.Equals(current.Status, toName, StringComparison.Ordinal)
                        ? alreadyThere
                        : BusinessPartnerErrorCodes.VersionConflict);
            default:
                return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.StoreUnavailable);
        }
    }
}
