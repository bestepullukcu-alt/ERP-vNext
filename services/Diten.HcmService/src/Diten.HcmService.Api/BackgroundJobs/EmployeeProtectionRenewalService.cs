using Diten.HcmService.Api.CentralAudit;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Api.BackgroundJobs;

/// <summary>
/// After a change of the keys, encrypts the records of the older key again. It does nothing unless it is switched on. What is
/// left to do is read from the records, so a run that was stopped goes on where it was.
/// </summary>
public sealed class EmployeeProtectionRenewalService(
    ProtectionRenewalStatus status,
    IEmployeeProtectionKeyRing keyRing,
    IServiceScopeFactory scopeFactory,
    ILogger<EmployeeProtectionRenewalService> logger) : BackgroundService
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (status.IsRenewalEnabled && !stoppingToken.IsCancellationRequested)
        {
            try
            {
                foreach (var collection in Enum.GetValues<EmployeeProtectedCollection>())
                {
                    await RenewAsync(collection, stoppingToken);
                }

                await status.ReportFinishedAsync(stoppingToken);
                return;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                // Only the type name: the text can hold an address or a stored value.
                logger.LogWarning(
                    "The renewal of the field protection stopped and is tried again. ErrorType={ErrorType}",
                    (exception as HcmStoreUnavailableException)?.CauseType ?? exception.GetType().FullName);
            }

            try
            {
                await Task.Delay(RetryDelay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    /// <summary>Goes through the collection until no record was changed by somebody else on the way.</summary>
    private async Task RenewAsync(EmployeeProtectedCollection collection, CancellationToken cancellationToken)
    {
        var unreadable = new HashSet<Guid>();
        bool changed;
        do
        {
            changed = false;
            EmployeeProtectedRecordReference? last = null;
            while (await NextBatchAsync(collection, last, cancellationToken) is { Count: > 0 } batch)
            {
                last = batch[^1];
                var records = batch.Select(record => record.RecordId).Where(id => !unreadable.Contains(id)).ToArray();
                if (records.Length > 0 && await SendAsync(collection, last.TenantId, records, cancellationToken) is { } result)
                {
                    changed |= result.Changed > 0;
                    unreadable.UnionWith(result.Unreadable);
                }
            }
        }
        while (changed);

        await WarnOfRecordsWithoutTenantAsync(collection, cancellationToken);
    }

    /// <summary>An audit row is filed under a tenant, so a record that names none keeps its key; a person has to look at it.</summary>
    private async Task WarnOfRecordsWithoutTenantAsync(EmployeeProtectedCollection collection, CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var found = await scope.ServiceProvider.GetRequiredService<IEmployeeProtectionRenewalRepository>().FindWithoutTenantAsync(
            collection,
            keyRing.Keys.CurrentEncryptionKeyVersion,
            keyRing.Keys.CurrentDigestKeyVersion,
            cancellationToken);
        foreach (var recordId in found)
        {
            logger.LogWarning(
                "A record keeps its older key, because it names no tenant or has no usable id. Collection={Collection} Record={RecordId}",
                collection,
                recordId);
        }
    }

    /// <summary>The next records of one tenant only: an audit row is filed under one tenant.</summary>
    private async Task<IReadOnlyList<EmployeeProtectedRecordReference>> NextBatchAsync(
        EmployeeProtectedCollection collection,
        EmployeeProtectedRecordReference? after,
        CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var found = await scope.ServiceProvider.GetRequiredService<IEmployeeProtectionRenewalRepository>().FindOutdatedAsync(
            collection,
            keyRing.Keys.CurrentEncryptionKeyVersion,
            keyRing.Keys.CurrentDigestKeyVersion,
            after,
            RenewEmployeeFieldProtectionCommand.MaximumRecords,
            cancellationToken);
        return found.TakeWhile(record => record.TenantId == found[0].TenantId).ToArray();
    }

    private async Task<FieldProtectionRenewalResponse?> SendAsync(
        EmployeeProtectedCollection collection,
        Guid tenantId,
        IReadOnlyList<Guid> records,
        CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var correlationId = Guid.NewGuid();
        scope.ServiceProvider.GetRequiredService<HcmSystemScope>().ActFor(tenantId, correlationId);
        var response = await scope.ServiceProvider.GetRequiredService<ISender>()
            .Send(new RenewEmployeeFieldProtectionCommand(collection, tenantId, records, correlationId), cancellationToken);
        return response.Data;
    }
}
