using System.Text.Json;using MediatR;using Microsoft.AspNetCore.Mvc;using Microsoft.AspNetCore.Authorization;
using Diten.SupplyChainService.Application.Features.SandopPlans;using Diten.SupplyChainService.Application.Features.SandopPlans.Commands;using Diten.SupplyChainService.Application.Features.SandopPlans.Queries;using Diten.SupplyChainService.Domain.Features.SandopPlans;using Diten.SupplyChainService.Infrastructure.Features.SandopPlans;
namespace Diten.SupplyChainService.Api.Features.SandopPlans;
[Authorize,Route("api/supply-chain/sandop-plans")]
public sealed class SandopPlansController(ISender sender):ControllerBase
{
 IActionResult Result(SandopResult r,Guid correlation){Response.Headers["X-Correlation-Id"]=correlation.ToString();return r.Code is null?new ContentResult{StatusCode=r.Status,ContentType="application/json",Content=r.Body}:StatusCode(r.Status,SandopContractError.Create(r.Code,correlation));}
 IActionResult Gate(SandopContextMiddleware.Resolution c)=>Result(SandopResult.Error(c.Status,c.ErrorCode!),c.Correlation);
 // DL-4 (pack §27.4, r8 F-3): while the S&OP schema is not fully installed every one of the six operations answers 503
 // DEPENDENCY_UNAVAILABLE after the gate, before any repository call — no read, no write, no partial schema.
 bool SchemaUnavailable()=>HttpContext.RequestServices.GetService<ISandopSchemaState>() is not {IsAvailable:true};
 IActionResult Unavailable(SandopContextMiddleware.Resolution c)=>Result(SandopResult.Error(503,"DEPENDENCY_UNAVAILABLE"),c.Correlation);
 [HttpPost,SandopPermission(SandopPermissions.Create)] public async Task<IActionResult> Create([FromBody]JsonElement body,CancellationToken ct)
 {var c=await SandopContextMiddleware.ResolveAsync(HttpContext,SandopPermissions.Create,true);if(c.ErrorCode is not null)return Gate(c);if(SchemaUnavailable())return Unavailable(c);return Result(await sender.Send(new CreateSandopPlanCommand(new(c.Scope,c.Key,c.Correlation),null,body),ct),c.Correlation);}
 [HttpGet("{sandopPlanId:guid}"),SandopPermission(SandopPermissions.Read)] public async Task<IActionResult> Get(Guid sandopPlanId,CancellationToken ct)
 {var c=await SandopContextMiddleware.ResolveAsync(HttpContext,SandopPermissions.Read,false);if(c.ErrorCode is not null)return Gate(c);if(SchemaUnavailable())return Unavailable(c);return Result(await sender.Send(new GetSandopPlanQuery(new(c.Scope,c.Correlation),sandopPlanId),ct),c.Correlation);}
 [HttpPost("{sandopPlanId:guid}/snapshots"),SandopPermission(SandopPermissions.Capture)] public async Task<IActionResult> Capture(Guid sandopPlanId,[FromBody]JsonElement body,CancellationToken ct)
 {var c=await SandopContextMiddleware.ResolveAsync(HttpContext,SandopPermissions.Capture,true);if(c.ErrorCode is not null)return Gate(c);if(SchemaUnavailable())return Unavailable(c);return Result(await sender.Send(new CaptureSandopSnapshotCommand(new(c.Scope,c.Key,c.Correlation),sandopPlanId,body),ct),c.Correlation);}
 [HttpGet("{sandopPlanId:guid}/snapshots"),SandopPermission(SandopPermissions.Read)] public async Task<IActionResult> ListSnapshots(Guid sandopPlanId,CancellationToken ct)
 {var c=await SandopContextMiddleware.ResolveAsync(HttpContext,SandopPermissions.Read,false);if(c.ErrorCode is not null)return Gate(c);if(SchemaUnavailable())return Unavailable(c);return Result(await sender.Send(new ListSandopSnapshotsQuery(new(c.Scope,c.Correlation),sandopPlanId),ct),c.Correlation);}
 [HttpPost("{sandopPlanId:guid}/sign-offs"),SandopPermission(SandopPermissions.SignOff,SandopPermissions.SignOffDemandPlanning,SandopPermissions.SignOffSupplyPlanning,SandopPermissions.SignOffFinance,SandopPermissions.SignOffOperations,SandopPermissions.SignOffExecutive)] public async Task<IActionResult> SignOff(Guid sandopPlanId,[FromBody]JsonElement body,CancellationToken ct)
 {var c=await SandopContextMiddleware.ResolveAsync(HttpContext,SandopPermissions.SignOffAny,true);if(c.ErrorCode is not null)return Gate(c);if(SchemaUnavailable())return Unavailable(c);
 // The role set comes from the token's permission claims only (§27.3); the handler compares the body role with it.
 var roles=SandopPermissions.SignOffRoles(p=>User.HasClaim("permission",p));
 return Result(await sender.Send(new RecordSandopSignOffCommand(new(c.Scope,c.Key,c.Correlation,roles),sandopPlanId,body),ct),c.Correlation);}
 [HttpGet("{sandopPlanId:guid}/sign-offs"),SandopPermission(SandopPermissions.Read)] public async Task<IActionResult> ListSignOffs(Guid sandopPlanId,CancellationToken ct)
 {var c=await SandopContextMiddleware.ResolveAsync(HttpContext,SandopPermissions.Read,false);if(c.ErrorCode is not null)return Gate(c);if(SchemaUnavailable())return Unavailable(c);return Result(await sender.Send(new ListSandopSignOffsQuery(new(c.Scope,c.Correlation),sandopPlanId),ct),c.Correlation);}
}
