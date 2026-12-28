using Diten.Platform.Application.Features.Leave.Services;
using Diten.Platform.Common.Persistence;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.Leave;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Driver;

namespace Diten.Platform.Infrastructure.Persistence.Repositories;

// MOD-0280-FU02 — the leave module's repositories over the live TenantRepository<T> base. Every filter ANDs the base's
// ExecutionFilter (tenant from the server context, not deleted); every insert stamps the tenant from the same context.

/// <summary>Raw storage for <see cref="LeaveType"/>.</summary>
public sealed class LeaveTypeRepository : TenantRepository<LeaveType>, ILeaveTypeRepository
{
    private readonly IPlatformDbContext _dbContext;

    public LeaveTypeRepository(IPlatformDbContext dbContext, ITenantContext tenantContext)
        : base(dbContext.Database, tenantContext, PlatformCollections.LeaveTypes)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<LeaveType>> ListAsync(
        bool includeInactive, int page, int pageSize, CancellationToken ct = default)
        => await Collection.Find(ListFilter(includeInactive))
            .SortBy(x => x.Code)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

    public Task<long> CountAsync(bool includeInactive, CancellationToken ct = default)
        => Collection.CountDocumentsAsync(ListFilter(includeInactive), cancellationToken: ct);

    public async Task<bool> TryCreateAsync(IPlatformTransactionSession session, LeaveType type, CancellationToken ct = default)
    {
        try
        {
            await ReadVersionWrites.InsertAsync(
                Collection, PlatformMongoTransactionSession.Require(session, _dbContext), type, TenantContext.TenantId, ct);
            return true;
        }
        catch (MongoWriteException exception) when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    public Task<bool> UpdateAsync(
        IPlatformTransactionSession session, LeaveType type, int expectedVersion, CancellationToken ct = default)
        => ReadVersionWrites.ReplaceAsync(
            Collection, PlatformMongoTransactionSession.Require(session, _dbContext), ExecutionFilter, type, expectedVersion, ct);

    private FilterDefinition<LeaveType> ListFilter(bool includeInactive)
        => includeInactive
            ? ExecutionFilter
            : Builders<LeaveType>.Filter.And(ExecutionFilter, Builders<LeaveType>.Filter.Eq(x => x.IsActive, true));
}

/// <summary>
/// MOD-0280-FU02 — recognises the loser of a write race: another writer held the document through every attempt, or the
/// commit was refused with the driver's transient label. In both cases the transaction was aborted and nothing was written.
/// </summary>
public sealed class LeaveWriteConflictDetector : ILeaveWriteConflictDetector
{
    private const int WriteConflictCode = 112;
    private const string TransientLabel = "TransientTransactionError";
    private const string UnknownCommitLabel = "UnknownTransactionCommitResult";

    public bool IsLostRace(Exception exception, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return false;
        }

        // Wrapped: the body failed on its last attempt. Only a write conflict is a race; a lost connection carries the same
        // transient label and stays "not available". Not wrapped: the commit itself was refused.
        return exception switch
        {
            PlatformTransactionUnavailableException { InnerException: MongoException inner }
                => IsWriteConflict(inner) && !inner.HasErrorLabel(UnknownCommitLabel),
            MongoException atCommit
                => atCommit.HasErrorLabel(TransientLabel) && !atCommit.HasErrorLabel(UnknownCommitLabel),
            _ => false
        };
    }

    private static bool IsWriteConflict(MongoException exception)
        => exception is MongoCommandException { Code: WriteConflictCode }
            or MongoWriteException { WriteError.Code: WriteConflictCode };
}
