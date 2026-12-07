using System.Security.Claims;
using Diten.MdmService.Application.Common;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Persistence.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;
using MongoDB.Driver;

namespace Diten.MdmService.Api.Services.ProductIdentifiers;

/*
 * MOD-0290-FU07 DL-1 — the start-up GTIN migration (K-11, K-17, N-4). For every tenant whose Finished Goods carry a
 * sales-box GTIN: one DI scope with the tenant set (and ProductIdentityBackgroundScope read by the command), then, per
 * GTIN no ledger row holds yet, MigrateFinishedGoodGtinsCommand through MediatR — the runner never writes a row itself,
 * so the write fence, the validation and the path b audit (one record per written row, system actor) all apply.
 *
 * The commands go through the product write fence, which reads its actor from the request principal; a background
 * start has none, so for the duration of the send — in this async flow only — the runner stands as the system actor
 * system:mdm-gtin-migration (a stable UUID as subject, actor_type system). Nothing here stops the start: every failure is
 * logged and counted, the tenant is tried again at the next start. Idempotent: a second run finds nothing to send.
 */
public sealed class ProductIdentifierMigrationRunner(
    IServiceScopeFactory scopes,
    ILogger<ProductIdentifierMigrationRunner> logger)
{
    public async Task<ProductIdentifierMigrationReport> RunAsync(CancellationToken cancellationToken)
    {
        var report = new ProductIdentifierMigrationReport();
        IReadOnlyList<Guid> tenants;
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            tenants = await ProductIdentifierRepository.DiscoverTenantsWithFinishedGoodGtinsAsync(
                scope.ServiceProvider.GetRequiredService<IMongoDatabase>(), cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "GTIN migration could not list its tenants ({Error}); it runs again at the next start.",
                exception.GetType().Name);
            report.Failed++;
            return report;
        }
        foreach (var tenant in tenants)
        {
            var tenantReport = await RunTenantAsync(tenant, cancellationToken);
            report.Add(tenantReport);
        }
        logger.LogInformation(
            "GTIN migration finished: {Tenants} tenant(s), {Written} row(s) written, {Skipped} skipped, {Failed} failed.",
            tenants.Count, report.Written, report.Skipped, report.Failed);
        return report;
    }

    public async Task<ProductIdentifierMigrationReport> RunTenantAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var report = new ProductIdentifierMigrationReport();
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<ITenantContext>().SetTenant(tenantId);
            var store = scope.ServiceProvider.GetRequiredService<IProductIdentifierRepository>();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            var accessor = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
            var gtins = await store.GetUnmigratedFinishedGoodGtinsAsync(cancellationToken);
            var previous = accessor.HttpContext;
            accessor.HttpContext = SystemActorContext();
            try
            {
                foreach (var gtin in gtins)
                {
                    try
                    {
                        var answer = await sender.Send(new MigrateFinishedGoodGtinsCommand(tenantId, gtin), cancellationToken);
                        if (answer.IsSuccessful) report.Written++;
                        else if (answer.Errors?.FirstOrDefault() is ProductIdentifierCodes.MigrationNotNeeded) report.NotNeeded++;
                        else
                        {
                            report.Skipped++;
                            logger.LogWarning("GTIN migration: tenant {TenantId}, GTIN {Gtin} not migrated ({Code}).",
                                tenantId, gtin, answer.Errors?.FirstOrDefault());
                            // A closed fence or an unready ledger holds for the whole tenant: try it at the next start.
                            if (answer.StatusCode is 503 || answer.Errors?.FirstOrDefault() is ProductIdentifierCodes.MigrationTenantSkipped)
                                break;
                        }
                    }
                    catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
                    {
                        report.Failed++;
                        logger.LogWarning(exception, "GTIN migration: tenant {TenantId}, GTIN {Gtin} failed ({Error}).",
                            tenantId, gtin, exception.GetType().Name);
                    }
                }
            }
            finally
            {
                accessor.HttpContext = previous;
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            report.Failed++;
            logger.LogWarning(exception, "GTIN migration of tenant {TenantId} failed ({Error}); it runs again at the next start.",
                tenantId, exception.GetType().Name);
        }
        return report;
    }

    // The system actor the write fence and the audit read (K-17): its stable UUID as subject, actor type system.
    private static DefaultHttpContext SystemActorContext() => new()
    {
        User = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim("sub", ProductIdentifierAudit.MigrationActorId.ToString("D")),
            new Claim(ClaimTypes.NameIdentifier, ProductIdentifierAudit.MigrationActorId.ToString("D")),
            new Claim("actor_type", "system"),
            new Claim("actor_name", ProductIdentifierAudit.MigrationActor)
        ], authenticationType: "system"))
    };
}

/// <summary>What one migration run did (counts; the per-GTIN conflicts are log lines and a counter — pack §15).</summary>
public sealed class ProductIdentifierMigrationReport
{
    public int Written { get; set; }
    public int NotNeeded { get; set; }
    public int Skipped { get; set; }
    public int Failed { get; set; }

    public void Add(ProductIdentifierMigrationReport other)
    {
        Written += other.Written;
        NotNeeded += other.NotNeeded;
        Skipped += other.Skipped;
        Failed += other.Failed;
    }
}
