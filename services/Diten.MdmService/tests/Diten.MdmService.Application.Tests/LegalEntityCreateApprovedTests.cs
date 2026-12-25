using Diten.MdmService.Application.Common;
using Diten.MdmService.Application.Features.LegalEntity;
using Diten.MdmService.Application.Features.LegalEntity.Commands;
using Diten.MdmService.Application.Features.LegalEntity.Handlers.CommandHandlers;
using Diten.MdmService.Application.Features.LegalEntity.Handlers.QueryHandlers;
using Diten.MdmService.Application.Features.LegalEntity.Queries;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T12 (MDM-0220-DL1; §22.3 item 4, approval-path decision Karar 1) — create writes APPROVED whatever
/// the request's approvalStatus says (silently ignored, no 400), through the real CreateLegalEntityHandler and the real
/// repository on the owned mongod.
/// </summary>
public sealed class LegalEntityCreateApprovedTests
{
    private const string Db = "diten_mdm_dl1_ac_t12";

    [Theory]
    [InlineData("omitted")]
    [InlineData("null")]
    [InlineData("APPROVED")]
    [InlineData("DRAFT")]
    [InlineData("Rejected")]
    [InlineData("7")]
    public async Task Create_stores_approved_whatever_the_request_sends(string requestCase)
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
        using var scope = provider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ILegalEntityRepository>();
        // "omitted" and "null" are the same value once bound (the member is absent / null); the HTTP test sends both shapes.
        var sent = requestCase is "omitted" or "null" ? null : requestCase;
        var request = LegalEntityTestData.ValidRequest(code: "DL1-K1-" + tenantId.ToString("N")[..8].ToUpperInvariant())
            with { ApprovalStatus = sent };

        var created = await new CreateLegalEntityHandler(repository)
            .Handle(new CreateLegalEntityCommand(request), CancellationToken.None);

        Assert.True(created.IsSuccessful, string.Join(", ", created.Errors));
        Assert.Equal(201, created.StatusCode);
        var id = created.Data;
        var raw = await provider.GetRequiredService<IMongoClient>().GetDatabase(Db).GetCollection<BsonDocument>("mdm_legal_entities")
            .Find(Builders<BsonDocument>.Filter.Eq("_id", new BsonBinaryData(id, GuidRepresentation.Standard))).SingleAsync();
        Assert.Equal(BsonType.Int32, raw["ApprovalStatus"].BsonType);
        Assert.Equal(3, raw["ApprovalStatus"].AsInt32);

        var detail = await new GetLegalEntityByIdHandler(repository)
            .Handle(new GetLegalEntityByIdQuery(id), CancellationToken.None);
        Assert.Equal("APPROVED", detail.Data!.ApprovalStatus);

        var activated = await new ActivateLegalEntityHandler(repository)
            .Handle(new ActivateLegalEntityCommand(id), CancellationToken.None);
        Assert.True(activated.IsSuccessful, string.Join(", ", activated.Errors));

        var lookup = await new ValidateLegalEntityReferenceHandler(repository)
            .Handle(new ValidateLegalEntityReferenceQuery(id), CancellationToken.None);
        Assert.True(lookup.IsSuccessful);
        Assert.Equal("APPROVED", lookup.Data!.ApprovalStatus);
    }
}
