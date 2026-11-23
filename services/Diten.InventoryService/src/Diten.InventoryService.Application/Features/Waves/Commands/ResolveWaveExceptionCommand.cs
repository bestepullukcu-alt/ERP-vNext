using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Commands;

/// <summary>
/// MOD-0180 DL-3 — an action on an Open exception (pack §8.10; draft <c>resolveWaveException</c>): <c>RemoveOrder</c> (withdraw the order
/// from the wave), <c>MoveToNextWave</c> (withdraw it and add it to a Draft wave — D-13) or <c>Ignore</c>. The reason (10–500) is mandatory
/// for every action; If-Match is the exception's version.
/// </summary>
public sealed record ResolveWaveExceptionCommand(Guid ExceptionId, string? Action, string? TargetWaveId, string? Reason, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<WaveResolveResultDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => WaveCentralAudit.For("Execute", "WaveException");

    public Guid? CentralAuditEntityId(object? response) => ExceptionId;
}
