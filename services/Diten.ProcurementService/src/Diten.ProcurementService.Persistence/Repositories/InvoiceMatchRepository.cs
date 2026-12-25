using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using MongoDB.Driver;

namespace Diten.ProcurementService.Persistence.Repositories;

/// <summary>
/// Invoice + Match-Exception Mongo repository (MOD-0143). Tek yazıcı (K15). HER sorgu Tenant + LegalEntity +
/// IsDeleted=false ile filtrelenir (multi-tenancy.md hard rules; cross-tenant/LE → boş sonuç → handler 404).
/// Soft-delete zorunlu; hard delete YOK. State geçişi (match/resolve) optimistic concurrency: Version filtresi +
/// increment. Modül ÖDEME YÜRÜTMEZ — yalnız match outcome + exception kuyruğunu persist eder.
/// </summary>
public sealed class InvoiceMatchRepository : IInvoiceMatchRepository
{
    private readonly IMongoCollection<Invoice> _invoices;
    private readonly IMongoCollection<MatchException> _exceptions;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;
    private readonly IMongoClient _client;

    public InvoiceMatchRepository(IMongoDatabase database, ITenantContext tenantContext)
    {
        _client = database.Client;
        _invoices = database.GetCollection<Invoice>(InvoiceMatchIndexConfiguration.InvoiceCollectionName);
        _exceptions = database.GetCollection<MatchException>(InvoiceMatchIndexConfiguration.MatchExceptionCollectionName);
        _tenantId = tenantContext.TenantId;
        _legalEntityId = tenantContext.LegalEntityId;
    }

    // ── Invoice ────────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<Invoice>> GetAllAsync(string? supplierId = null, InvoiceStatus? status = null, CancellationToken cancellationToken = default)
    {
        var filter = InvoiceTenantFilter();
        if (!string.IsNullOrWhiteSpace(supplierId))
        {
            filter &= Builders<Invoice>.Filter.Eq(x => x.SupplierId, supplierId);
        }
        if (status.HasValue)
        {
            filter &= Builders<Invoice>.Filter.Eq(x => x.Status, status.Value);
        }
        return await _invoices.Find(filter).SortBy(x => x.InvoiceId).ToListAsync(cancellationToken);
    }

    /// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0143 DL-5): server-mode page / export read over <see cref="ExceptionTenantFilter"/>.</summary>
    public Task<ServerListPage<MatchException>> ListPageAsync(MatchExceptionListCriteria criteria, ServerListOrder order, ServerListWindow window,
        CancellationToken cancellationToken = default)
    {
        var filter = ServerListMongo.Search<MatchException>(criteria.Search, nameof(MatchException.ExceptionId), nameof(MatchException.InvoiceId), nameof(MatchException.PoId));
        if (criteria.Reasons.Count > 0)
            filter &= Builders<MatchException>.Filter.In(x => x.ReasonCode, criteria.Reasons);
        if (criteria.Statuses.Count > 0)
            filter &= Builders<MatchException>.Filter.In(x => x.Status, criteria.Statuses);

        var element = order.Key switch
        {
            "exceptionId" => "ExceptionId",
            "invoiceId" => "InvoiceId",
            "poId" => "PoId",
            "reasonCode" => "ReasonCode",
            "status" => "Status",
            _ => throw new ArgumentOutOfRangeException(nameof(order), order.Key, "Not a MatchException list key.")
        };
        return ServerListMongo.PageAsync(_exceptions, ExceptionTenantFilter(), filter, ServerListMongo.Sort<MatchException>(element, order.Descending),
            window, cancellationToken);
    }

    public async Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Invoice>.Filter.And(
            InvoiceTenantFilter(),
            Builders<Invoice>.Filter.Eq(x => x.Id, id));
        return await _invoices.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Invoice?> GetByInvoiceIdAsync(string invoiceId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Invoice>.Filter.And(
            InvoiceTenantFilter(),
            Builders<Invoice>.Filter.Eq(x => x.InvoiceId, invoiceId));
        return await _invoices.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Invoice?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Invoice>.Filter.And(
            InvoiceTenantFilter(),
            Builders<Invoice>.Filter.Eq(x => x.IdempotencyKey, idempotencyKey));
        return await _invoices.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByInvoiceNumberAsync(string supplierId, string invoiceNumber, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Invoice>.Filter.And(
            InvoiceTenantFilter(),
            Builders<Invoice>.Filter.Eq(x => x.SupplierId, supplierId),
            Builders<Invoice>.Filter.Eq(x => x.InvoiceNumber, invoiceNumber));
        return await _invoices.Find(filter).AnyAsync(cancellationToken);
    }

    public async Task<Invoice> CreateAsync(Invoice entity, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        entity.IsDeleted = false;
        await _invoices.InsertOneAsync(entity, cancellationToken: cancellationToken);
        return entity;
    }

    public async Task<bool> UpdateAsync(Invoice entity, int expectedVersion, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        var filter = Builders<Invoice>.Filter.And(
            InvoiceTenantFilter(),
            Builders<Invoice>.Filter.Eq(x => x.Id, entity.Id),
            Builders<Invoice>.Filter.Eq(x => x.Version, expectedVersion));

        entity.Version = expectedVersion + 1;
        var result = await _invoices.ReplaceOneAsync(filter, entity, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Invoice>.Filter.And(
            InvoiceTenantFilter(),
            Builders<Invoice>.Filter.Eq(x => x.Id, id));

        var update = Builders<Invoice>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.DeletedAt, DateTimeOffset.UtcNow)
            .Set(x => x.UpdatedAt, DateTimeOffset.UtcNow);

        var result = await _invoices.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    public async Task<int> BulkDeleteAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Invoice>.Filter.And(
            InvoiceTenantFilter(),
            Builders<Invoice>.Filter.In(x => x.Id, ids));

        var update = Builders<Invoice>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.DeletedAt, DateTimeOffset.UtcNow)
            .Set(x => x.UpdatedAt, DateTimeOffset.UtcNow);

        var result = await _invoices.UpdateManyAsync(filter, update, cancellationToken: cancellationToken);
        return (int)result.ModifiedCount;
    }

    // ── Match Exception kuyruğu ──────────────────────────────────────────────────

    public async Task<MatchException> CreateExceptionAsync(MatchException entity, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        entity.IsDeleted = false;
        await _exceptions.InsertOneAsync(entity, cancellationToken: cancellationToken);
        return entity;
    }

    public async Task<MatchException?> GetExceptionByExceptionIdAsync(string exceptionId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<MatchException>.Filter.And(
            ExceptionTenantFilter(),
            Builders<MatchException>.Filter.Eq(x => x.ExceptionId, exceptionId));
        return await _exceptions.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<MatchException?> GetExceptionByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var filter = Builders<MatchException>.Filter.And(
            ExceptionTenantFilter(),
            Builders<MatchException>.Filter.Eq(x => x.ResolveIdempotencyKey, idempotencyKey));
        return await _exceptions.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MatchException>> ListExceptionsAsync(MatchExceptionReason? reasonCode = null, CancellationToken cancellationToken = default)
    {
        var filter = ExceptionTenantFilter();
        if (reasonCode.HasValue)
        {
            filter &= Builders<MatchException>.Filter.Eq(x => x.ReasonCode, reasonCode.Value);
        }
        return await _exceptions.Find(filter).SortBy(x => x.ExceptionId).ToListAsync(cancellationToken);
    }

    public async Task<bool> UpdateExceptionAsync(MatchException entity, int expectedVersion, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        var filter = Builders<MatchException>.Filter.And(
            ExceptionTenantFilter(),
            Builders<MatchException>.Filter.Eq(x => x.Id, entity.Id),
            Builders<MatchException>.Filter.Eq(x => x.Version, expectedVersion));

        entity.Version = expectedVersion + 1;
        var result = await _exceptions.ReplaceOneAsync(filter, entity, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    // ── MOD-0143 DL-6 (Y-2, D-04, R-5): the match write in one transaction ─────────────────────────

    public async Task<bool> SaveMatchAsync(Invoice invoice, int expectedVersion, MatchException? newException, string? resolvedBy,
        DateTimeOffset resolvedAt, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        invoice.TenantId = _tenantId;
        invoice.LegalEntityId = _legalEntityId;
        invoice.UpdatedAt = now;
        if (newException is not null)
        {
            newException.TenantId = _tenantId;
            newException.LegalEntityId = _legalEntityId;
            newException.CreatedAt = now;
            newException.UpdatedAt = now;
            newException.IsDeleted = false;
        }

        // Every Open exception of THIS invoice in this tenant + company — the shared scope, then the invoice code.
        var openOfInvoice = Builders<MatchException>.Filter.And(
            ExceptionTenantFilter(),
            Builders<MatchException>.Filter.Eq(x => x.InvoiceId, invoice.InvoiceId),
            Builders<MatchException>.Filter.Eq(x => x.Status, MatchExceptionStatus.Open));
        var supersede = Builders<MatchException>.Update
            .Set(x => x.Status, MatchExceptionStatus.Resolved)
            .Set(x => x.ResolutionDecision, MatchExceptionResolution.Superseded)
            .Set(x => x.ResolvedBy, resolvedBy)
            .Set(x => x.ResolvedAt, (DateTimeOffset?)resolvedAt)
            .Set(x => x.ResolutionNote, (string?)null)
            .Set(x => x.UpdatedAt, now)
            .Inc(x => x.Version, 1);

        var invoiceFilter = Builders<Invoice>.Filter.And(
            InvoiceTenantFilter(),
            Builders<Invoice>.Filter.Eq(x => x.Id, invoice.Id),
            Builders<Invoice>.Filter.Eq(x => x.Version, expectedVersion));

        invoice.Version = expectedVersion + 1;
        try
        {
            using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
            await session.WithTransactionAsync(async (s, ct) =>
            {
                await _exceptions.UpdateManyAsync(s, openOfInvoice, supersede, cancellationToken: ct);
                if (newException is not null)
                {
                    await _exceptions.InsertOneAsync(s, newException, cancellationToken: ct);
                }

                if ((await _invoices.ReplaceOneAsync(s, invoiceFilter, invoice, cancellationToken: ct)).ModifiedCount == 0)
                {
                    throw new MatchWriteConflictException();   // version moved on: undo the closures and the new exception
                }

                await CentralAuditTransaction.EnlistAsync(s, invoice.Id, ct);
                return true;
            }, cancellationToken: cancellationToken);
            return true;
        }
        catch (Exception e) when (e is MatchWriteConflictException or MongoWriteException)
        {
            // Nothing of the match is written (the transaction aborted); today's answer for a lost write is 409.
            invoice.Version = expectedVersion;
            return false;
        }
        catch
        {
            invoice.Version = expectedVersion;
            throw;
        }
    }

    // ── MOD-0143 DL-7 (R-5): capture and resolution, each in one transaction with its audit row ─────────────────────────

    public async Task<Invoice> CreateCapturedAsync(Invoice entity, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.CreatedAt = now;
        entity.UpdatedAt = now;
        entity.IsDeleted = false;

        using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
        await session.WithTransactionAsync(async (s, ct) =>
        {
            await _invoices.InsertOneAsync(s, entity, cancellationToken: ct);
            await CentralAuditTransaction.EnlistAsync(s, entity.Id, ct);
            return true;
        }, cancellationToken: cancellationToken);
        return entity;
    }

    public async Task<bool> SaveResolutionAsync(MatchException exception, int exceptionExpectedVersion, Invoice invoice, int invoiceExpectedVersion,
        CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        exception.TenantId = _tenantId;
        exception.LegalEntityId = _legalEntityId;
        exception.UpdatedAt = now;
        invoice.TenantId = _tenantId;
        invoice.LegalEntityId = _legalEntityId;
        invoice.UpdatedAt = now;

        var exceptionFilter = Builders<MatchException>.Filter.And(
            ExceptionTenantFilter(),
            Builders<MatchException>.Filter.Eq(x => x.Id, exception.Id),
            Builders<MatchException>.Filter.Eq(x => x.Version, exceptionExpectedVersion));
        var invoiceFilter = Builders<Invoice>.Filter.And(
            InvoiceTenantFilter(),
            Builders<Invoice>.Filter.Eq(x => x.Id, invoice.Id),
            Builders<Invoice>.Filter.Eq(x => x.Version, invoiceExpectedVersion));

        exception.Version = exceptionExpectedVersion + 1;
        invoice.Version = invoiceExpectedVersion + 1;
        try
        {
            using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
            await session.WithTransactionAsync(async (s, ct) =>
            {
                if ((await _exceptions.ReplaceOneAsync(s, exceptionFilter, exception, cancellationToken: ct)).ModifiedCount == 0)
                {
                    throw new MatchWriteConflictException();   // the exception moved on: nothing of the resolution is written
                }

                if ((await _invoices.ReplaceOneAsync(s, invoiceFilter, invoice, cancellationToken: ct)).ModifiedCount == 0)
                {
                    throw new MatchWriteConflictException();   // the invoice moved on: undo the exception write
                }

                await CentralAuditTransaction.EnlistAsync(s, exception.Id, ct);
                return true;
            }, cancellationToken: cancellationToken);
            return true;
        }
        catch (Exception e) when (e is MatchWriteConflictException or MongoWriteException)
        {
            // Nothing of the resolution is written (the transaction aborted); today's answer for a lost write is 409.
            exception.Version = exceptionExpectedVersion;
            invoice.Version = invoiceExpectedVersion;
            return false;
        }
        catch
        {
            exception.Version = exceptionExpectedVersion;
            invoice.Version = invoiceExpectedVersion;
            throw;
        }
    }

    /// <summary>The invoice's version-conditional replace did not take inside <see cref="SaveMatchAsync"/> — aborts the transaction.</summary>
    private sealed class MatchWriteConflictException : Exception;

    /// <summary>Tenant + LegalEntity + IsDeleted=false — her Invoice sorgusunun zorunlu giriş filtresi.</summary>
    private FilterDefinition<Invoice> InvoiceTenantFilter()
        => Builders<Invoice>.Filter.And(
            Builders<Invoice>.Filter.Eq(x => x.TenantId, (Guid?)_tenantId),
            Builders<Invoice>.Filter.Eq(x => x.LegalEntityId, (Guid?)_legalEntityId),
            Builders<Invoice>.Filter.Eq(x => x.IsDeleted, false));

    /// <summary>Tenant + LegalEntity + IsDeleted=false — her MatchException sorgusunun zorunlu giriş filtresi.</summary>
    private FilterDefinition<MatchException> ExceptionTenantFilter()
        => Builders<MatchException>.Filter.And(
            Builders<MatchException>.Filter.Eq(x => x.TenantId, (Guid?)_tenantId),
            Builders<MatchException>.Filter.Eq(x => x.LegalEntityId, (Guid?)_legalEntityId),
            Builders<MatchException>.Filter.Eq(x => x.IsDeleted, false));
}
