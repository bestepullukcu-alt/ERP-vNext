using MongoDB.Bson;using MongoDB.Driver;using Microsoft.Extensions.Configuration;using Microsoft.Extensions.Hosting;using Microsoft.Extensions.Logging;using Diten.SupplyChainService.Domain.Features.SandopPlans;
namespace Diten.SupplyChainService.Persistence.Features.SandopPlans;
// Q220 (2026-10-03): this was a static helper that only a test ever called, so in a composed host the six
// indexes below were never created — including five UNIQUE ones that SandopRepository depends on to detect a
// duplicate key. Its five peers (Capacity, Carrier, Load, Return, Claim) all register an IHostedService.
// It now follows that pattern. EnsureAsync stays static so the existing caller in SandopContractTests keeps
// working unchanged. No transaction/replica-set assertion was added here: CapacitySchema has one, but adding
// it would change startup behaviour beyond this fix, so it is recorded as a separate open item.
//
// DL-4 (pack §27.4 r8 F-3, r9 F-2; §27.5 GG-2):
//  * the schema gains sandop_actor_snapshot (S-D2: one person, one role per snapshot) and the GG-2 migration: first
//    sandop_active_horizon_demand_v2 (with UniquenessRelease) is built, then the old sandop_active_horizon_demand is dropped.
//    Step 2 never runs when step 1 failed, so the active-plan guard is never empty. Both steps can run again.
//  * the hosted install no longer stops the service: a failure sets the S&OP schema state Unavailable (six S&OP operations
//    503, the rest of SupplyChain serves). Permanent class (11000 DuplicateKey, 85 IndexOptionsConflict, 86
//    IndexKeySpecsConflict) and any unclassified error close at once, one Error line; the transient class (connection,
//    timeout, primary change) restarts the whole install, at most 5 attempts, waiting 1, 2, 4 and 8 s (the base is
//    configurable for tests only: SandopSchema:RetryBaseDelayMilliseconds; the count and the classification are not).
//  * static EnsureAsync keeps its test-caller behaviour: no classification, no retry, it throws.
public sealed class SandopSchema(IMongoDatabase db,SandopSchemaState state,ILogger<SandopSchema> log,IConfiguration configuration) : IHostedService
{
 public const int MaxAttempts=5;
 public const string ActiveHorizonDemandV1="sandop_active_horizon_demand";
 public const string ActiveHorizonDemandV2="sandop_active_horizon_demand_v2";
 public const string ActorSnapshot="sandop_actor_snapshot";
 public const string RoleSnapshot="sandop_role_snapshot";
 public enum FailureClass { Permanent, Transient, Unclassified }
 public async Task StartAsync(CancellationToken ct)
 { var baseDelay=Math.Max(0,configuration.GetValue("SandopSchema:RetryBaseDelayMilliseconds",1000));
  for(var attempt=1;;attempt++)
  { var step="";
   try{await EnsureAsync(db,s=>step=s,ct);state.MarkAvailable();return;}
   catch(OperationCanceledException)when(ct.IsCancellationRequested){throw;}
   catch(Exception ex)
   { var failure=Classify(ex);var code=ServerCode(ex);
    if(failure==FailureClass.Transient&&attempt<MaxAttempts)
    { log.LogWarning(ex,"S&OP schema install attempt {Attempt}/{Max} failed at index {Index} (code {Code}, transient); retrying",attempt,MaxAttempts,step,code);
     await Task.Delay(TimeSpan.FromMilliseconds(baseDelay*(1<<(attempt-1))),ct);continue; }
    log.LogError(ex,"S&OP schema unavailable: install failed at index {Index} (code {Code}, {Class}, attempt {Attempt}/{Max}); the six S&OP operations answer 503 until the data is fixed and the service restarts",step,code,failure,attempt,MaxAttempts);
    state.MarkUnavailable();return; } } }
 public Task StopAsync(CancellationToken ct)=>Task.CompletedTask;
 public static int? ServerCode(Exception ex)=>ex switch{MongoCommandException c=>c.Code,MongoWriteException w=>w.WriteError?.Code,_=>null};
 public static FailureClass Classify(Exception ex)
 { if(ServerCode(ex) is 11000 or 85 or 86)return FailureClass.Permanent;
  if(ex is MongoConnectionException or TimeoutException or MongoNotPrimaryException or MongoNodeIsRecoveringException)return FailureClass.Transient;
  return FailureClass.Unclassified; }
 public static Task EnsureAsync(IMongoDatabase db,CancellationToken ct=default)=>EnsureAsync(db,_=>{},ct);
 static async Task EnsureAsync(IMongoDatabase db,Action<string> step,CancellationToken ct)
{
 static CreateIndexModel<BsonDocument> Ix(string name,bool unique,params string[] fields)=>new(Builders<BsonDocument>.IndexKeys.Combine(fields.Select(x=>Builders<BsonDocument>.IndexKeys.Ascending(x))),new CreateIndexOptions{Name=name,Unique=unique,Collation=Collation.Simple});
 async Task Create(string collection,CreateIndexModel<BsonDocument> model){step(model.Options.Name);await db.GetCollection<BsonDocument>(collection).Indexes.CreateOneAsync(model,cancellationToken:ct);}
 // GG-2 step 1: the release-aware guard. Every plan without UniquenessRelease (all of them before DL-4) still collides on
 // null; a Rejected plan carries its own id there and collides with nothing.
 await Create("sandop_plans",Ix(ActiveHorizonDemandV2,true,"TenantId","LegalEntityId","IsDeleted","HorizonStart","HorizonEnd","DemandPlanId","DemandPlanVersion","UniquenessRelease"));
 // GG-2 step 2, only after step 1 succeeded: the old guard goes; already gone (27 IndexNotFound) is success.
 step(ActiveHorizonDemandV1);
 try{await db.GetCollection<BsonDocument>("sandop_plans").Indexes.DropOneAsync(ActiveHorizonDemandV1,ct);}
 catch(MongoCommandException ex)when(ex.Code is 27 or 26){}
 await Create("sandop_snapshots",Ix("sandop_snapshot_sequence",true,"TenantId","LegalEntityId","PlanId","Sequence"));
 await Create("sandop_sign_offs",Ix(RoleSnapshot,true,"TenantId","LegalEntityId","IsDeleted","SnapshotId","Role"));
 // S-D2 (pack §27.4): the only guard of "one person, one role per snapshot" — there is no pre-check in the repository.
 await Create("sandop_sign_offs",Ix(ActorSnapshot,true,"TenantId","LegalEntityId","IsDeleted","SnapshotId","DecidedBy"));
 await Create("sandop_receipts",Ix("sandop_receipt_identity",true,"TenantId","LegalEntityId","Operation","TargetId","Key"));
 await Create("sandop_audit",Ix("sandop_audit_scope",false,"TenantId","LegalEntityId","PlanId"));
 await Create("sandop_outbox",Ix("sandop_outbox_scope",false,"TenantId","LegalEntityId","Status"));
} }

/// <summary>DL-4: the S&amp;OP schema state — not available until the hosted install completes (no partial schema).</summary>
public sealed class SandopSchemaState : ISandopSchemaState
{ volatile int _status; // 0 installing, 1 available, 2 closed
 public bool IsAvailable=>_status==1;
 public bool IsClosed=>_status==2;
 public void MarkAvailable()=>_status=1;
 public void MarkUnavailable()=>_status=2; }
