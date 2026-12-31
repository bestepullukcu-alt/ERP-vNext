using System.Reflection;
using Diten.CrmService.Api.Controllers.CRM;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Features.VisitPlanning.CyclePeriods;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using Diten.CrmService.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;

namespace Diten.CrmService.Application.Tests.VisitPlanning;

/// <summary>MOD-0155-FU10 DL-3 (AC-28, AC-29) — the rep's period read: fail-closed without a tenant, one key.</summary>
public sealed class VisitPlanCyclePeriodsTests
{
    [Fact]
    public async Task No_tenant_is_400_and_reads_nothing()
    {
        var store = new CountingPeriods();

        var response = await new GetVisitPlanCyclePeriodsHandler(new TenantContext(), store)
            .Handle(new GetVisitPlanCyclePeriodsQuery(), default);

        Assert.Equal((400, false), (response.StatusCode, response.IsSuccessful));
        Assert.Null(response.Data);
        Assert.Equal(0, store.Reads);
    }

    [Fact]
    public async Task With_a_tenant_the_store_is_read_once_for_that_tenant()
    {
        var store = new CountingPeriods();
        var tenant = new TenantContext();
        tenant.SetTenant(Guid.NewGuid());

        var response = await new GetVisitPlanCyclePeriodsHandler(tenant, store)
            .Handle(new GetVisitPlanCyclePeriodsQuery(), default);

        Assert.Equal(200, response.StatusCode);
        Assert.Empty(response.Data!.Items); // a tenant without periods is an empty list, not an error
        Assert.Equal(0, response.Data.TotalCount);
        Assert.Equal((1, tenant.TenantId), (store.Reads, store.AskedTenant));
    }

    [Fact]
    public void Action_requires_exactly_visit_plan_read()
    {
        var action = typeof(VisitPlanningController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Single(m => m.GetCustomAttributes<HttpMethodAttribute>().Any(h => h.Template == "api/crm/visit-plan/cycle-periods"));

        Assert.Equal(nameof(VisitPlanningController.CyclePeriods), action.Name);
        Assert.Equal(new[] { "GET" }, action.GetCustomAttributes<HttpMethodAttribute>().SelectMany(h => h.HttpMethods));
        Assert.Equal(new[] { "crm.visit-plan.read" }, action.GetCustomAttributes<HasPermissionAttribute>().Select(p => p.Permission));
        Assert.Empty(action.GetCustomAttributes<AllowAnonymousAttribute>());
        Assert.DoesNotContain(action.GetParameters(), p => p.ParameterType != typeof(CancellationToken));
    }

    private sealed class CountingPeriods : ICyclePeriodRepository
    {
        public int Reads { get; private set; }

        public Guid? AskedTenant { get; private set; }

        public Task<IReadOnlyList<Domain.Entities.CyclePeriod>> ListAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            AskedTenant = tenantId;
            return Read<IReadOnlyList<Domain.Entities.CyclePeriod>>([]);
        }

        public Task<Domain.Entities.CyclePeriod?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
            => Read<Domain.Entities.CyclePeriod?>(null);

        public Task<IReadOnlyList<Domain.Entities.CyclePeriod>> ListByCodeAsync(Guid tenantId, string cycleCode, CancellationToken cancellationToken)
            => Read<IReadOnlyList<Domain.Entities.CyclePeriod>>([]);

        public Task<IReadOnlyList<Domain.Entities.CyclePeriod>> ListByYearAsync(Guid tenantId, int year, CancellationToken cancellationToken)
            => Read<IReadOnlyList<Domain.Entities.CyclePeriod>>([]);

        public Task<IReadOnlyList<Domain.Entities.CyclePeriod>> ListActiveAsync(Guid tenantId, CancellationToken cancellationToken)
            => Read<IReadOnlyList<Domain.Entities.CyclePeriod>>([]);

        public Task InsertAsync(Domain.Entities.CyclePeriod entity, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<bool> ReplaceAsync(Domain.Entities.CyclePeriod entity, int expectedVersion, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        private Task<T> Read<T>(T value)
        {
            Reads++;
            return Task.FromResult(value);
        }
    }
}
