using MediatR;using Diten.SupplyChainService.Domain.Features.SandopPlans;using Diten.SupplyChainService.Application.Features.SandopPlans.Commands;
namespace Diten.SupplyChainService.Application.Features.SandopPlans.Handlers.CommandHandlers;
public sealed class RecordSandopSignOffHandler(ISandopRepository repository,IDemandFixtureReader fixture):IRequestHandler<RecordSandopSignOffCommand,SandopResult>
{ public Task<SandopResult> Handle(RecordSandopSignOffCommand request,CancellationToken ct)
{ var bad=SandopWire.Validate(SandopAction.SignOff,request.Body);if(bad is not null)return Task.FromResult(bad);
 // DL-4 §27.6 step 9 (S-D1): after the body (400), before the plan lookup (404) — the caller needs .sign-off.record or the
 // body role's own key. Refused before the repository: no plan read, nothing written, the plan's existence is not disclosed.
 if(!SandopSignOffAuthorization.Allows(request.Context.SignOffRoles,request.Body))return Task.FromResult(SandopResult.Error(403,"FORBIDDEN"));
 return repository.MutateAsync(request.Context.Scope,SandopAction.SignOff,request.PlanId,request.Context.Key,SandopRequestFingerprint.Create(request.Body),request.Context.Correlation,request.Body,fixture,ct); } }
