using System.Text.RegularExpressions;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.AuthService.Persistence.Repositories;

/// <summary>
/// MOD-0360-FU01 — the supplier actor binding store (<c>supplierActorBindings</c>).
///
/// <para>TENANT: every read and every write filter carries <c>TenantId</c>; a binding of another tenant is not found.</para>
/// <para>NO PHYSICAL DELETE: a removed binding is replaced by its revoked, soft-deleted self.</para>
/// <para>ONE TRANSACTION per write: the business documents and the outcome row(s) of the supplier access history are
/// inserted in the same Mongo session and commit together or not at all. The commit is sent ONCE — no
/// <c>WithTransaction</c>, no retry loop; an unknown commit result is reported as such and the caller reads its
/// outcome audit id.</para>
/// </summary>
public sealed class SupplierActorBindingRepository : ISupplierActorBindingRepository
{
    public const string CollectionName = "supplierActorBindings";
    public const string UsersCollectionName = "users";

    private const string TransientTransactionError = "TransientTransactionError";

    private readonly IMongoClient _client;
    private readonly IMongoCollection<SupplierActorBinding> _bindings;
    private readonly IMongoCollection<User> _users;
    private readonly SupplierAccessAuditWriter _audit;

    public SupplierActorBindingRepository(IMongoDatabase database, SupplierAccessAuditWriter audit)
    {
        _client = database.Client;
        _bindings = database.GetCollection<SupplierActorBinding>(CollectionName);
        _users = database.GetCollection<User>(UsersCollectionName);
        _audit = audit;
    }

    private static FilterDefinitionBuilder<SupplierActorBinding> F => Builders<SupplierActorBinding>.Filter;

    public async Task<SupplierActorBinding?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct) =>
        await _bindings.Find(F.And(F.Eq(x => x.TenantId, tenantId), F.Eq(x => x.Id, id))).FirstOrDefaultAsync(ct);

    public async Task<SupplierActorBinding?> GetActiveAsync(Guid tenantId, Guid legalEntityId, Guid userId, CancellationToken ct) =>
        await _bindings.Find(F.And(
            F.Eq(x => x.TenantId, tenantId),
            F.Eq(x => x.LegalEntityId, legalEntityId),
            F.Eq(x => x.UserId, userId),
            ActiveOnly())).FirstOrDefaultAsync(ct);

    public async Task<SupplierBindingPage> ListAsync(Guid tenantId, SupplierBindingListFilter filter, CancellationToken ct)
    {
        var clauses = new List<FilterDefinition<SupplierActorBinding>> { F.Eq(x => x.TenantId, tenantId) };

        if (filter.Status is { } status)
        {
            clauses.Add(F.Eq(x => x.Status, status));
        }
        else if (!filter.IncludeRevoked)
        {
            clauses.Add(ActiveOnly());
        }

        if (filter.LegalEntityId is { } legalEntityId) clauses.Add(F.Eq(x => x.LegalEntityId, legalEntityId));
        if (!string.IsNullOrWhiteSpace(filter.SupplierCode)) clauses.Add(F.Eq(x => x.SupplierCode, filter.SupplierCode));

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            // The e-mail lives on the account: the tenant's SUPPLIER accounts whose address contains the text.
            var users = Builders<User>.Filter;
            var ids = await _users.Find(users.And(
                    users.Eq(u => u.TenantId, tenantId),
                    users.Eq(u => u.AccountKind, AccountKind.Supplier),
                    users.Regex(u => u.Email, new BsonRegularExpression(Regex.Escape(filter.Email), "i"))))
                .Project(u => u.Id)
                .ToListAsync(ct);
            clauses.Add(F.In(x => x.UserId, ids));
        }

        var where = F.And(clauses);
        var total = await _bindings.CountDocumentsAsync(where, cancellationToken: ct);
        var items = await _bindings.Find(where)
            .Sort(Builders<SupplierActorBinding>.Sort.Descending(x => x.BoundAt).Ascending(x => x.Id))
            .Skip((filter.Page - 1) * filter.PageSize)
            .Limit(filter.PageSize)
            .ToListAsync(ct);

        return new SupplierBindingPage(items, total);
    }

    public async Task<IReadOnlyList<SupplierActorBinding>> ListActiveAsync(Guid tenantId, CancellationToken ct) =>
        await _bindings.Find(F.And(F.Eq(x => x.TenantId, tenantId), ActiveOnly()))
            .Sort(Builders<SupplierActorBinding>.Sort.Ascending(x => x.BoundAt).Ascending(x => x.Id))
            .ToListAsync(ct);

    public async Task<User?> FindAccountByEmailAsync(Guid tenantId, string email, CancellationToken ct)
    {
        var users = Builders<User>.Filter;
        return await _users.Find(users.And(
                users.Eq(u => u.TenantId, tenantId),
                users.Eq(u => u.IsDeleted, false),
                users.Regex(u => u.Email, new BsonRegularExpression("^" + Regex.Escape(email.Trim()) + "$", "i"))))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyDictionary<Guid, User>> GetAccountsAsync(Guid tenantId, IReadOnlyCollection<Guid> userIds, CancellationToken ct)
    {
        if (userIds.Count == 0) return new Dictionary<Guid, User>();

        var users = Builders<User>.Filter;
        var found = await _users.Find(users.And(users.Eq(u => u.TenantId, tenantId), users.In(u => u.Id, userIds))).ToListAsync(ct);
        return found.ToDictionary(u => u.Id);
    }

    public Task<SupplierBindingWriteOutcome> CreateAsync(
        SupplierActorBinding binding,
        User? newAccount,
        IReadOnlyList<SupplierAccessAuditEntry> outcomes,
        CancellationToken ct)
    {
        if (newAccount is not null && (newAccount.TenantId != binding.TenantId || newAccount.Id != binding.UserId))
        {
            throw new ArgumentException("The new account must be the binding's user in the binding's tenant.", nameof(newAccount));
        }

        if (outcomes.Count == 0 || outcomes.Any(o => o.TenantId != binding.TenantId))
        {
            throw new ArgumentException("A binding write carries its outcome audit rows, in the binding's tenant.", nameof(outcomes));
        }

        return InTransactionAsync(async session =>
        {
            if (newAccount is not null)
            {
                try
                {
                    await _users.InsertOneAsync(session, newAccount, cancellationToken: ct);
                }
                catch (MongoWriteException exception) when (IsDuplicateKey(exception))
                {
                    return SupplierBindingWriteOutcome.EmailTaken;
                }
            }

            try
            {
                await _bindings.InsertOneAsync(session, binding, cancellationToken: ct);
            }
            catch (MongoWriteException exception) when (IsDuplicateKey(exception))
            {
                return SupplierBindingWriteOutcome.DuplicateActiveBinding;
            }

            foreach (var outcome in outcomes)
            {
                await InsertOutcomeAsync(session, outcome, ct);
            }

            return SupplierBindingWriteOutcome.Written;
        }, ct);
    }

    public Task<SupplierBindingWriteOutcome> SaveRevisionAsync(
        SupplierActorBinding binding,
        int expectedRevision,
        SupplierAccessAuditEntry outcome,
        CancellationToken ct)
    {
        if (outcome.TenantId != binding.TenantId)
        {
            throw new ArgumentException("The outcome audit row must be in the binding's tenant.", nameof(outcome));
        }

        return InTransactionAsync(async session =>
        {
            // Conditional on what the caller read: still active, still at the expected revision, in this tenant.
            var stillAsRead = F.And(
                F.Eq(x => x.TenantId, binding.TenantId),
                F.Eq(x => x.Id, binding.Id),
                F.Eq(x => x.Revision, expectedRevision),
                ActiveOnly());

            var replaced = await _bindings.ReplaceOneAsync(session, stillAsRead, binding, cancellationToken: ct);
            if (!replaced.IsAcknowledged || replaced.MatchedCount != 1)
            {
                return SupplierBindingWriteOutcome.RevisionConflict;
            }

            await InsertOutcomeAsync(session, outcome, ct);
            return SupplierBindingWriteOutcome.Written;
        }, ct);
    }

    private async Task InsertOutcomeAsync(IClientSessionHandle session, SupplierAccessAuditEntry outcome, CancellationToken ct)
    {
        try
        {
            await _audit.InsertOutcomeAsync(session, outcome, ct);
        }
        catch (MongoException exception) when (!exception.HasErrorLabel(TransientTransactionError))
        {
            // The outcome row is part of the write: without it the transaction does not commit (K2).
            throw new SupplierAccessAuditUnavailableException("The supplier access outcome row could not be written.", exception);
        }
    }

    private async Task<SupplierBindingWriteOutcome> InTransactionAsync(
        Func<IClientSessionHandle, Task<SupplierBindingWriteOutcome>> work, CancellationToken ct)
    {
        using var session = await _client.StartSessionAsync(cancellationToken: ct);
        session.StartTransaction(new TransactionOptions(ReadConcern.Snapshot, ReadPreference.Primary, WriteConcern.WMajority));

        try
        {
            var result = await work(session);
            if (result != SupplierBindingWriteOutcome.Written)
            {
                await AbortQuietlyAsync(session);
                return result;
            }
        }
        catch (MongoException exception) when (exception.HasErrorLabel(TransientTransactionError))
        {
            // Another transaction holds the same keys (write conflict): this one is aborted, nothing was written.
            await AbortQuietlyAsync(session);
            return SupplierBindingWriteOutcome.ConcurrentWrite;
        }
        catch
        {
            await AbortQuietlyAsync(session);
            throw;
        }

        try
        {
            await session.CommitTransactionAsync(ct); // One attempt only: never WithTransaction, never a retry loop.
            return SupplierBindingWriteOutcome.Written;
        }
        catch (MongoException exception) when (exception.HasErrorLabel(TransientTransactionError))
        {
            // The server aborted the transaction at commit: definitely not written.
            return SupplierBindingWriteOutcome.ConcurrentWrite;
        }
        catch (Exception)
        {
            // Sent, answer unknown. No second commit, no second mutation: the caller reads its outcome audit id.
            return SupplierBindingWriteOutcome.CommitUnknown;
        }
    }

    private static async Task AbortQuietlyAsync(IClientSessionHandle session)
    {
        try
        {
            if (session.IsInTransaction) await session.AbortTransactionAsync();
        }
        catch (Exception)
        {
            // The server aborts an unfinished transaction on its own; the abort is a courtesy.
        }
    }

    private static bool IsDuplicateKey(MongoWriteException exception) =>
        exception.WriteError?.Category == ServerErrorCategory.DuplicateKey
        && !exception.HasErrorLabel(TransientTransactionError);

    private static FilterDefinition<SupplierActorBinding> ActiveOnly() =>
        F.And(F.Eq(x => x.Status, SupplierActorBindingStatus.Active), F.Eq(x => x.IsDeleted, false));
}
