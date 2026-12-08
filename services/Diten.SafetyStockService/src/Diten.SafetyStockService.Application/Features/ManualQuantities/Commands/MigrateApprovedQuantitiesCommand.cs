using MediatR;

namespace Diten.SafetyStockService.Application.Features.ManualQuantities.Commands;

/// <summary>
/// MOD-0191 §23.3 (K1): the one-time, system-actor migration of r1 <c>Approved</c> records to <c>Active</c>. Runs at service
/// start; it is not a user request and carries no permission key (§14).
/// </summary>
public sealed record MigrateApprovedQuantitiesCommand : IRequest<MigrationK1Result>;
