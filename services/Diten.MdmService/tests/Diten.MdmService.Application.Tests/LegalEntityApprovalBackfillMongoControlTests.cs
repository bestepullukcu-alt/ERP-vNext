using Diten.MdmService.Application.Common;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MDM-0220-DL1 acceptance control (instruction v1.6): the owned mongod of this project answers and a typed Legal Entity
/// round-trips through the production repository. It uses none of what the sabotages change (no lookup mapping, no create
/// mapping, no query handler, no backfill store, runner or Program.cs), so in every sabotage run of this project it must
/// pass — a red here means the mongod, not the sabotage.
/// </summary>
public sealed class LegalEntityApprovalBackfillMongoControlTests
{
    private const string Db = "diten_mdm_dl1_control";

    [Fact]
    public async Task Owned_mongod_answers_and_a_typed_legal_entity_round_trips()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Mongo:ConnectionString"] = MdmTestMongo.ConnectionString,
                ["Mongo:DatabaseName"] = Db
            })
            .Build();
        var tenantId = Guid.NewGuid();
        var tenant = new TenantContext();
        tenant.SetTenant(tenantId);
        var services = new ServiceCollection();
        services.AddSingleton<ITenantContext>(tenant);
        services.AddPersistence(configuration, runStartupMaintenance: false);
        await using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<IMongoClient>();
        var ping = await client.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
        Assert.Equal(1, ping["ok"].ToInt32());

        using var scope = provider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ILegalEntityRepository>();
        var entity = new LegalEntity
        {
            Code = "DL1-CONTROL-" + tenantId.ToString("N")[..8].ToUpperInvariant(),
            LegalName = "Control company",
            LegalFormCode = "CORPORATION",
            OrganizationRoleCode = "LEGALENTITY",
            CountryCode = "TR",
            BaseCurrencyCode = "TRY",
            OperationalStatus = LegalEntityOperationalStatus.Active,
            ApprovalStatus = LegalEntityApprovalStatus.Approved
        };
        await repository.CreateAsync(entity);

        var read = await repository.GetByIdAsync(entity.Id);

        Assert.NotNull(read);
        Assert.Equal(tenantId, read!.TenantId);
        Assert.Equal(LegalEntityApprovalStatus.Approved, read.ApprovalStatus);
        Assert.Equal(LegalEntityOperationalStatus.Active, read.OperationalStatus);
    }
}
