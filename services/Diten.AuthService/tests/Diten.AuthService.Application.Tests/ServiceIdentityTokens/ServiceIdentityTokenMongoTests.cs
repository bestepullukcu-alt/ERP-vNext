using Diten.AuthService.Application.Tests.Persistence;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Persistence.Configurations;
using Diten.AuthService.Persistence.Repositories;
using Diten.AuthService.Application.Features.ServiceIdentityTokens;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Commands;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Handlers.CommandHandlers;
using Diten.AuthService.Infrastructure.Services;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.AuthService.Application.Tests.ServiceIdentityTokens;

// Main sync FIX1 (CT decision C, BL-595 Auth): it used to write to the SHARED mongodb://localhost:27017 (measured: 2250
// connection samples in one Auth App run). Now on the OWNED disposable mongod (DITEN_TEST_MONGOD, the
// AuthReconciliationMongoCollection fixture) — skipped BY NAME without one (OwnedMongoFact), red under DITEN_REQUIRE_OWNED_MONGO=1.
[Collection(AuthReconciliationMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class ServiceIdentityTokenMongoTests(DisposableAuthMongoReplicaSet ownedMongo)
{
    private const string DatabaseName = "diten_auth_service_identity_itest";

    [OwnedMongoFact]
    public async Task Fixed_database_enforces_unique_lifecycle_and_exact_tenant_grant_isolation()
    {
        var settings = MongoClientSettings.FromConnectionString(ownedMongo.ConnectionString);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        var client = new MongoClient(settings);
        await client.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
        var database = client.GetDatabase(DatabaseName);
        await MongoDbIndexConfigurations.EnsureServiceIdentityIndexesAsync(database);
        var identities = database.GetCollection<ServiceClientIdentity>("serviceClientIdentities");
        var grants = database.GetCollection<ServiceClientTenantGrant>("serviceClientTenantGrants");
        var marker = Guid.NewGuid().ToString("N");
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var identity = new ServiceClientIdentity
        {
            ClientCode = "mdm-" + marker,
            ServiceName = "Diten.MDM",
            ActiveCredentialHash = new ServiceClientCredentialVerifier().Hash("audit-secret"),
            ActiveCredentialVersion = "v1"
        };
        var workflowIdentity = new ServiceClientIdentity
        {
            ClientCode = "mdm-workflow-" + marker,
            ServiceName = "Diten.MDM",
            AllowedAudience = ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer,
            ActiveCredentialHash = new ServiceClientCredentialVerifier().Hash("workflow-secret"),
            ActiveCredentialVersion = "v1"
        };
        var referenceDataIdentity = new ServiceClientIdentity
        {
            ClientCode = "mdm-reference-data-" + marker,
            ServiceName = "Diten.MDM",
            AllowedAudience = ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer,
            ActiveCredentialHash = new ServiceClientCredentialVerifier().Hash("reference-data-secret"),
            ActiveCredentialVersion = "v1"
        };

        try
        {
            await identities.InsertOneAsync(identity);
            await identities.InsertOneAsync(workflowIdentity);
            await identities.InsertOneAsync(referenceDataIdentity);
            await Assert.ThrowsAsync<MongoWriteException>(() => identities.InsertOneAsync(new ServiceClientIdentity
            {
                ClientCode = identity.ClientCode,
                ServiceName = "Diten.MDM",
                ActiveCredentialHash = "test-only",
                ActiveCredentialVersion = "v1"
            }));

            await grants.InsertManyAsync([
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = identity.Id, Audience = "TRUSTED_AUDIT_SOURCE_INGEST", IsEnabled = true },
                new ServiceClientTenantGrant { TenantId = tenantB, ServiceClientIdentityId = identity.Id, Audience = "TRUSTED_AUDIT_SOURCE_INGEST", IsEnabled = false },
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = identity.Id, Audience = "TRUSTED_WORKFLOW_CONSUMER", IsEnabled = true },
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = workflowIdentity.Id, Audience = "TRUSTED_WORKFLOW_CONSUMER", IsEnabled = true },
                new ServiceClientTenantGrant { TenantId = tenantB, ServiceClientIdentityId = workflowIdentity.Id, Audience = "TRUSTED_WORKFLOW_CONSUMER", IsEnabled = false },
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = workflowIdentity.Id, Audience = "TRUSTED_AUDIT_SOURCE_INGEST", IsEnabled = true },
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = identity.Id, Audience = "TRUSTED_REFERENCE_DATA_CONSUMER", IsEnabled = true },
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = referenceDataIdentity.Id, Audience = "TRUSTED_REFERENCE_DATA_CONSUMER", IsEnabled = true },
                new ServiceClientTenantGrant { TenantId = tenantB, ServiceClientIdentityId = referenceDataIdentity.Id, Audience = "TRUSTED_REFERENCE_DATA_CONSUMER", IsEnabled = false },
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = referenceDataIdentity.Id, Audience = "TRUSTED_WORKFLOW_CONSUMER", IsEnabled = true }
            ]);

            var identityRepository = new ServiceClientIdentityRepository(database);
            var grantRepository = new ServiceClientTenantGrantRepository(database);
            Assert.Equal(identity.Id, (await identityRepository.GetByClientCodeAsync(identity.ClientCode, CancellationToken.None))?.Id);
            Assert.True(await grantRepository.HasEnabledGrantAsync(tenantA, identity.Id, "TRUSTED_AUDIT_SOURCE_INGEST", CancellationToken.None));
            Assert.False(await grantRepository.HasEnabledGrantAsync(tenantB, identity.Id, "TRUSTED_AUDIT_SOURCE_INGEST", CancellationToken.None));
            Assert.False(await grantRepository.HasEnabledGrantAsync(tenantA, identity.Id, "OTHER", CancellationToken.None));
            Assert.True(await grantRepository.HasEnabledGrantAsync(tenantA, workflowIdentity.Id, "TRUSTED_WORKFLOW_CONSUMER", CancellationToken.None));
            Assert.False(await grantRepository.HasEnabledGrantAsync(tenantB, workflowIdentity.Id, "TRUSTED_WORKFLOW_CONSUMER", CancellationToken.None));
            Assert.True(await grantRepository.HasEnabledGrantAsync(tenantA, identity.Id, "TRUSTED_WORKFLOW_CONSUMER", CancellationToken.None));
            Assert.True(await grantRepository.HasEnabledGrantAsync(tenantA, workflowIdentity.Id, "TRUSTED_AUDIT_SOURCE_INGEST", CancellationToken.None));
            Assert.True(await grantRepository.HasEnabledGrantAsync(tenantA, referenceDataIdentity.Id, "TRUSTED_REFERENCE_DATA_CONSUMER", CancellationToken.None));
            Assert.False(await grantRepository.HasEnabledGrantAsync(tenantB, referenceDataIdentity.Id, "TRUSTED_REFERENCE_DATA_CONSUMER", CancellationToken.None));
            Assert.False(await grantRepository.HasEnabledGrantAsync(Guid.NewGuid(), referenceDataIdentity.Id, "TRUSTED_REFERENCE_DATA_CONSUMER", CancellationToken.None));
            Assert.True(await grantRepository.HasEnabledGrantAsync(tenantA, identity.Id, "TRUSTED_REFERENCE_DATA_CONSUMER", CancellationToken.None));
            Assert.True(await grantRepository.HasEnabledGrantAsync(tenantA, referenceDataIdentity.Id, "TRUSTED_WORKFLOW_CONSUMER", CancellationToken.None));

            var verifier = new ServiceClientCredentialVerifier();
            var auditHandler = new IssueServiceIdentityTokenHandler(
                identityRepository, grantRepository, verifier, new StubIssuer(), new NoAudit(), TimeProvider.System);
            var workflowHandler = new IssueServiceIdentityTokenHandler(
                identityRepository, grantRepository, verifier, new StubIssuer(), new NoAudit(), TimeProvider.System);
            var auditSuccess = await auditHandler.Handle(new IssueServiceIdentityTokenCommand(
                identity.ClientCode, "audit-secret", tenantA, ServiceIdentityTokenAudiencePolicy.TrustedAuditSourceIngest), CancellationToken.None);
            var workflowSuccess = await workflowHandler.Handle(new IssueServiceIdentityTokenCommand(
                workflowIdentity.ClientCode, "workflow-secret", tenantA, ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer), CancellationToken.None);
            var workflowFromAuditIdentity = await auditHandler.Handle(new IssueServiceIdentityTokenCommand(
                identity.ClientCode, "audit-secret", tenantA, ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer), CancellationToken.None);
            var auditFromWorkflowIdentity = await workflowHandler.Handle(new IssueServiceIdentityTokenCommand(
                workflowIdentity.ClientCode, "workflow-secret", tenantA, ServiceIdentityTokenAudiencePolicy.TrustedAuditSourceIngest), CancellationToken.None);
            var wrongWorkflowCredential = await workflowHandler.Handle(new IssueServiceIdentityTokenCommand(
                workflowIdentity.ClientCode, "audit-secret", tenantA, ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer), CancellationToken.None);
            var referenceDataHandler = new IssueServiceIdentityTokenHandler(
                identityRepository, grantRepository, verifier, new StubIssuer(), new NoAudit(), TimeProvider.System);
            var referenceDataSuccess = await referenceDataHandler.Handle(new IssueServiceIdentityTokenCommand(
                referenceDataIdentity.ClientCode, "reference-data-secret", tenantA,
                ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer), CancellationToken.None);
            var referenceDataFromAuditIdentity = await auditHandler.Handle(new IssueServiceIdentityTokenCommand(
                identity.ClientCode, "audit-secret", tenantA,
                ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer), CancellationToken.None);
            var workflowFromReferenceDataIdentity = await referenceDataHandler.Handle(new IssueServiceIdentityTokenCommand(
                referenceDataIdentity.ClientCode, "reference-data-secret", tenantA,
                ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer), CancellationToken.None);
            var wrongReferenceDataCredential = await referenceDataHandler.Handle(new IssueServiceIdentityTokenCommand(
                referenceDataIdentity.ClientCode, "workflow-secret", tenantA,
                ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer), CancellationToken.None);
            var disabledReferenceDataGrant = await referenceDataHandler.Handle(new IssueServiceIdentityTokenCommand(
                referenceDataIdentity.ClientCode, "reference-data-secret", tenantB,
                ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer), CancellationToken.None);
            var missingReferenceDataGrant = await referenceDataHandler.Handle(new IssueServiceIdentityTokenCommand(
                referenceDataIdentity.ClientCode, "reference-data-secret", Guid.NewGuid(),
                ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer), CancellationToken.None);

            Assert.True(auditSuccess.IsSuccessful);
            Assert.True(workflowSuccess.IsSuccessful);
            Assert.Equal(403, workflowFromAuditIdentity.StatusCode);
            Assert.Equal(403, auditFromWorkflowIdentity.StatusCode);
            Assert.Equal(401, wrongWorkflowCredential.StatusCode);
            Assert.True(referenceDataSuccess.IsSuccessful);
            Assert.Equal(403, referenceDataFromAuditIdentity.StatusCode);
            Assert.Equal(403, workflowFromReferenceDataIdentity.StatusCode);
            Assert.Equal(401, wrongReferenceDataCredential.StatusCode);
            Assert.Equal(403, disabledReferenceDataGrant.StatusCode);
            Assert.Equal(403, missingReferenceDataGrant.StatusCode);

            await Assert.ThrowsAsync<MongoBulkWriteException<ServiceClientTenantGrant>>(() => grants.InsertManyAsync([
                new ServiceClientTenantGrant
                {
                    TenantId = tenantA,
                    ServiceClientIdentityId = identity.Id,
                    Audience = "TRUSTED_AUDIT_SOURCE_INGEST",
                    IsEnabled = true
                }
            ]));

            await grants.UpdateOneAsync(
                x => x.TenantId == tenantA && x.ServiceClientIdentityId == identity.Id,
                Builders<ServiceClientTenantGrant>.Update.Set(x => x.IsDeleted, true));
            await grants.InsertOneAsync(new ServiceClientTenantGrant
            {
                TenantId = tenantA,
                ServiceClientIdentityId = identity.Id,
                Audience = "TRUSTED_AUDIT_SOURCE_INGEST",
                IsEnabled = true
            });
            Assert.True(await grantRepository.HasEnabledGrantAsync(
                tenantA, identity.Id, "TRUSTED_AUDIT_SOURCE_INGEST", CancellationToken.None));

            var grantIndexes = await (await grants.Indexes.ListAsync()).ToListAsync();
            var uniqueGrantIndex = Assert.Single(grantIndexes, x =>
                x["name"] == "ux_service_client_grant_tenant_client_audience_active");
            Assert.True(uniqueGrantIndex["unique"].AsBoolean);
            Assert.Equal(
                new BsonDocument { { "TenantId", 1 }, { "ServiceClientIdentityId", 1 }, { "Audience", 1 } },
                uniqueGrantIndex["key"].AsBsonDocument);
            Assert.Equal(
                new BsonDocument("IsDeleted", false),
                uniqueGrantIndex["partialFilterExpression"].AsBsonDocument);

            var malformedCode = "malformed-" + marker;
            var rawIdentities = database.GetCollection<BsonDocument>("serviceClientIdentities");
            await rawIdentities.InsertOneAsync(new BsonDocument
            {
                { "_id", new BsonBinaryData(Guid.NewGuid(), GuidRepresentation.Standard) },
                { "ClientCode", malformedCode },
                { "ServiceName", 42 },
                { "ActiveCredentialHash", "test-only" },
                { "ActiveCredentialVersion", "v1" },
                { "IsRevoked", false },
                { "IsDeleted", false },
                { "CreatedAt", DateTime.UtcNow },
                { "CreatedBy", "test" }
            });
            await Assert.ThrowsAsync<ServiceIdentityPersistenceUnavailableException>(() =>
                identityRepository.GetByClientCodeAsync(malformedCode, CancellationToken.None));
            await rawIdentities.DeleteManyAsync(new BsonDocument("ClientCode", malformedCode));

            await identities.UpdateOneAsync(x => x.Id == identity.Id, Builders<ServiceClientIdentity>.Update.Set(x => x.IsDeleted, true));
            var replacement = new ServiceClientIdentity
            {
                ClientCode = identity.ClientCode,
                ServiceName = "Diten.MDM",
                ActiveCredentialHash = "replacement",
                ActiveCredentialVersion = "v2"
            };
            await identities.InsertOneAsync(replacement);
            Assert.Equal(replacement.Id, (await identityRepository.GetByClientCodeAsync(identity.ClientCode, CancellationToken.None))?.Id);
        }
        finally
        {
            await identities.DeleteManyAsync(x => x.ClientCode == identity.ClientCode);
            await identities.DeleteManyAsync(x => x.ClientCode == workflowIdentity.ClientCode);
            await identities.DeleteManyAsync(x => x.ClientCode == referenceDataIdentity.ClientCode);
            await grants.DeleteManyAsync(x => x.ServiceClientIdentityId == identity.Id
                || x.ServiceClientIdentityId == workflowIdentity.Id
                || x.ServiceClientIdentityId == referenceDataIdentity.Id);
        }
    }

    // MOD-0033-FU03 DL-1 AC-3: tenant A / tenant B isolation for TRUSTED_MDM_REFERENCE_CONSUMER through the real grant
    // repository on the owned mongod; a wrong-purpose grant row does not open an existing audience to a new client.
    [OwnedMongoFact]
    public async Task Reference_client_grants_keep_tenants_apart_for_the_new_audience()
    {
        const string audience = "TRUSTED_MDM_REFERENCE_CONSUMER";
        var settings = MongoClientSettings.FromConnectionString(ownedMongo.ConnectionString);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        var client = new MongoClient(settings);
        await client.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
        var database = client.GetDatabase(DatabaseName);
        await MongoDbIndexConfigurations.EnsureServiceIdentityIndexesAsync(database);
        var identities = database.GetCollection<ServiceClientIdentity>("serviceClientIdentities");
        var grants = database.GetCollection<ServiceClientTenantGrant>("serviceClientTenantGrants");
        var marker = Guid.NewGuid().ToString("N");
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var verifier = new ServiceClientCredentialVerifier();
        var manufacturing = new ServiceClientIdentity
        {
            ClientCode = "svc-manufacturing-" + marker,
            ServiceName = "Diten.Manufacturing",
            AllowedAudience = audience,
            ActiveCredentialHash = verifier.Hash("manufacturing-secret"),
            ActiveCredentialVersion = "v1"
        };
        var supplyChain = new ServiceClientIdentity
        {
            ClientCode = "svc-supplychain-" + marker,
            ServiceName = "Diten.SupplyChain",
            AllowedAudience = audience,
            ActiveCredentialHash = verifier.Hash("supplychain-secret"),
            ActiveCredentialVersion = "v1"
        };

        try
        {
            await identities.InsertManyAsync([manufacturing, supplyChain]);
            await grants.InsertManyAsync([
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = manufacturing.Id, Audience = audience, IsEnabled = true },
                new ServiceClientTenantGrant { TenantId = tenantB, ServiceClientIdentityId = supplyChain.Id, Audience = audience, IsEnabled = true },
                // Wrong-purpose row: an audit grant for a reference client must not let it obtain the audit audience.
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = manufacturing.Id, Audience = "TRUSTED_AUDIT_SOURCE_INGEST", IsEnabled = true }
            ]);

            var grantRepository = new ServiceClientTenantGrantRepository(database);
            Assert.True(await grantRepository.HasEnabledGrantAsync(tenantA, manufacturing.Id, audience, CancellationToken.None));
            Assert.False(await grantRepository.HasEnabledGrantAsync(tenantB, manufacturing.Id, audience, CancellationToken.None));
            Assert.True(await grantRepository.HasEnabledGrantAsync(tenantB, supplyChain.Id, audience, CancellationToken.None));
            Assert.False(await grantRepository.HasEnabledGrantAsync(tenantA, supplyChain.Id, audience, CancellationToken.None));
            Assert.False(await grantRepository.HasEnabledGrantAsync(Guid.NewGuid(), manufacturing.Id, audience, CancellationToken.None));

            var handler = new IssueServiceIdentityTokenHandler(
                new ServiceClientIdentityRepository(database), grantRepository, verifier, new StubIssuer(), new NoAudit(), TimeProvider.System);
            var manufacturingA = await handler.Handle(new IssueServiceIdentityTokenCommand(
                manufacturing.ClientCode, "manufacturing-secret", tenantA, audience), CancellationToken.None);
            var manufacturingB = await handler.Handle(new IssueServiceIdentityTokenCommand(
                manufacturing.ClientCode, "manufacturing-secret", tenantB, audience), CancellationToken.None);
            var supplyChainB = await handler.Handle(new IssueServiceIdentityTokenCommand(
                supplyChain.ClientCode, "supplychain-secret", tenantB, audience), CancellationToken.None);
            var supplyChainA = await handler.Handle(new IssueServiceIdentityTokenCommand(
                supplyChain.ClientCode, "supplychain-secret", tenantA, audience), CancellationToken.None);
            var manufacturingAudit = await handler.Handle(new IssueServiceIdentityTokenCommand(
                manufacturing.ClientCode, "manufacturing-secret", tenantA, "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);

            Assert.True(manufacturingA.IsSuccessful);
            Assert.Equal(403, manufacturingB.StatusCode);
            Assert.Null(manufacturingB.Data);
            Assert.True(supplyChainB.IsSuccessful);
            Assert.Equal(403, supplyChainA.StatusCode);
            Assert.Null(supplyChainA.Data);
            Assert.Equal(403, manufacturingAudit.StatusCode);
        }
        finally
        {
            await identities.DeleteManyAsync(x => x.ClientCode == manufacturing.ClientCode || x.ClientCode == supplyChain.ClientCode);
            await grants.DeleteManyAsync(x => x.ServiceClientIdentityId == manufacturing.Id || x.ServiceClientIdentityId == supplyChain.Id);
        }
    }

    // MOD-0033-FU04 DL-1 AC-3: tenant A / tenant B isolation for TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER through the real
    // grant repository on the owned mongod, with both identities of Diten.SupplyChain present; wrong-purpose grant rows
    // open neither identity to the other's audience.
    [OwnedMongoFact]
    public async Task Supplier_eligibility_client_grants_keep_tenants_apart_for_the_new_audience()
    {
        const string eligibilityAudience = "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER";
        const string referenceAudience = "TRUSTED_MDM_REFERENCE_CONSUMER";
        var settings = MongoClientSettings.FromConnectionString(ownedMongo.ConnectionString);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        var client = new MongoClient(settings);
        await client.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
        var database = client.GetDatabase(DatabaseName);
        await MongoDbIndexConfigurations.EnsureServiceIdentityIndexesAsync(database);
        var identities = database.GetCollection<ServiceClientIdentity>("serviceClientIdentities");
        var grants = database.GetCollection<ServiceClientTenantGrant>("serviceClientTenantGrants");
        var marker = Guid.NewGuid().ToString("N");
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var verifier = new ServiceClientCredentialVerifier();
        var eligibility = new ServiceClientIdentity
        {
            ClientCode = "svc-supplychain-supplier-eligibility-" + marker,
            ServiceName = "Diten.SupplyChain",
            AllowedAudience = eligibilityAudience,
            ActiveCredentialHash = verifier.Hash("eligibility-secret"),
            ActiveCredentialVersion = "v1"
        };
        var reference = new ServiceClientIdentity
        {
            ClientCode = "svc-supplychain-" + marker,
            ServiceName = "Diten.SupplyChain",
            AllowedAudience = referenceAudience,
            ActiveCredentialHash = verifier.Hash("reference-secret"),
            ActiveCredentialVersion = "v1"
        };

        try
        {
            await identities.InsertManyAsync([eligibility, reference]);
            await grants.InsertManyAsync([
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = eligibility.Id, Audience = eligibilityAudience, IsEnabled = true },
                new ServiceClientTenantGrant { TenantId = tenantB, ServiceClientIdentityId = reference.Id, Audience = referenceAudience, IsEnabled = true },
                // Wrong-purpose rows: each identity also holds a grant for the other's audience in its own tenant.
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = eligibility.Id, Audience = referenceAudience, IsEnabled = true },
                new ServiceClientTenantGrant { TenantId = tenantB, ServiceClientIdentityId = reference.Id, Audience = eligibilityAudience, IsEnabled = true }
            ]);

            var grantRepository = new ServiceClientTenantGrantRepository(database);
            Assert.True(await grantRepository.HasEnabledGrantAsync(tenantA, eligibility.Id, eligibilityAudience, CancellationToken.None));
            Assert.False(await grantRepository.HasEnabledGrantAsync(tenantB, eligibility.Id, eligibilityAudience, CancellationToken.None));
            Assert.False(await grantRepository.HasEnabledGrantAsync(Guid.NewGuid(), eligibility.Id, eligibilityAudience, CancellationToken.None));

            var handler = new IssueServiceIdentityTokenHandler(
                new ServiceClientIdentityRepository(database), grantRepository, verifier, new StubIssuer(), new NoAudit(), TimeProvider.System);
            var eligibilityA = await handler.Handle(new IssueServiceIdentityTokenCommand(
                eligibility.ClientCode, "eligibility-secret", tenantA, eligibilityAudience), CancellationToken.None);
            var eligibilityB = await handler.Handle(new IssueServiceIdentityTokenCommand(
                eligibility.ClientCode, "eligibility-secret", tenantB, eligibilityAudience), CancellationToken.None);
            var eligibilityAsksReference = await handler.Handle(new IssueServiceIdentityTokenCommand(
                eligibility.ClientCode, "eligibility-secret", tenantA, referenceAudience), CancellationToken.None);
            var referenceB = await handler.Handle(new IssueServiceIdentityTokenCommand(
                reference.ClientCode, "reference-secret", tenantB, referenceAudience), CancellationToken.None);
            var referenceAsksEligibility = await handler.Handle(new IssueServiceIdentityTokenCommand(
                reference.ClientCode, "reference-secret", tenantB, eligibilityAudience), CancellationToken.None);

            Assert.True(eligibilityA.IsSuccessful);
            Assert.Equal(403, eligibilityB.StatusCode);
            Assert.Null(eligibilityB.Data);
            Assert.Equal(403, eligibilityAsksReference.StatusCode);
            Assert.Null(eligibilityAsksReference.Data);
            Assert.True(referenceB.IsSuccessful);
            Assert.Equal(403, referenceAsksEligibility.StatusCode);
            Assert.Null(referenceAsksEligibility.Data);
        }
        finally
        {
            await identities.DeleteManyAsync(x => x.ClientCode == eligibility.ClientCode || x.ClientCode == reference.ClientCode);
            await grants.DeleteManyAsync(x => x.ServiceClientIdentityId == eligibility.Id || x.ServiceClientIdentityId == reference.Id);
        }
    }

    // MOD-0033-FU05 DL-1 AC-5: tenant A / tenant B isolation for svc-platform through the real grant repository on the
    // owned mongod. Platform serves every tenant, so the persisted (tenant, identity, audience) row is the only thing
    // that keeps a tenant without a grant closed. A wrong-purpose row opens none of Platform's own audiences.
    [OwnedMongoFact]
    public async Task Platform_client_grants_keep_tenants_apart_for_the_mdm_reference_audience()
    {
        const string audience = "TRUSTED_MDM_REFERENCE_CONSUMER";
        const string workflow = "TRUSTED_WORKFLOW_CONSUMER";
        var settings = MongoClientSettings.FromConnectionString(ownedMongo.ConnectionString);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        var client = new MongoClient(settings);
        await client.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
        var database = client.GetDatabase(DatabaseName);
        await MongoDbIndexConfigurations.EnsureServiceIdentityIndexesAsync(database);
        var identities = database.GetCollection<ServiceClientIdentity>("serviceClientIdentities");
        var grants = database.GetCollection<ServiceClientTenantGrant>("serviceClientTenantGrants");
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var disabledTenant = Guid.NewGuid();
        var verifier = new ServiceClientCredentialVerifier();
        var platform = new ServiceClientIdentity
        {
            ClientCode = "svc-platform-" + Guid.NewGuid().ToString("N"),
            ServiceName = "Diten.Platform",
            AllowedAudience = audience,
            ActiveCredentialHash = verifier.Hash("platform-secret"),
            ActiveCredentialVersion = "v1"
        };

        try
        {
            await identities.InsertOneAsync(platform);
            await grants.InsertManyAsync([
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = platform.Id, Audience = audience, IsEnabled = true },
                new ServiceClientTenantGrant { TenantId = disabledTenant, ServiceClientIdentityId = platform.Id, Audience = audience, IsEnabled = false },
                new ServiceClientTenantGrant { TenantId = tenantA, ServiceClientIdentityId = platform.Id, Audience = workflow, IsEnabled = true }
            ]);

            var grantRepository = new ServiceClientTenantGrantRepository(database);
            Assert.True(await grantRepository.HasEnabledGrantAsync(tenantA, platform.Id, audience, CancellationToken.None));
            Assert.False(await grantRepository.HasEnabledGrantAsync(tenantB, platform.Id, audience, CancellationToken.None));

            var handler = new IssueServiceIdentityTokenHandler(
                new ServiceClientIdentityRepository(database), grantRepository, verifier, new StubIssuer(), new NoAudit(), TimeProvider.System);
            Task<Diten.AuthService.Application.Common.Response<ServiceIdentityTokenResponse>> Ask(Guid tenant, string requested) =>
                handler.Handle(new IssueServiceIdentityTokenCommand(platform.ClientCode, "platform-secret", tenant, requested), CancellationToken.None);

            Assert.True((await Ask(tenantA, audience)).IsSuccessful);
            foreach (var refused in new[] { await Ask(tenantB, audience), await Ask(disabledTenant, audience), await Ask(tenantA, workflow) })
            {
                Assert.Equal(403, refused.StatusCode);
                Assert.Null(refused.Data);
            }
        }
        finally
        {
            await identities.DeleteManyAsync(x => x.ClientCode == platform.ClientCode);
            await grants.DeleteManyAsync(x => x.ServiceClientIdentityId == platform.Id);
        }
    }

    private sealed class StubIssuer : IServiceIdentityTokenIssuer
    {
        public ServiceIdentityTokenIssue Issue(Guid clientId, string serviceName, Guid tenantId, string audience) =>
            new("token", DateTimeOffset.UtcNow.AddMinutes(5), 300);
    }

    /// <summary>This test runs against the shared server; the token audit is proven elsewhere and writes nothing here.</summary>
    private sealed class NoAudit : IAuthAuditService
    {
        public Task WriteEmptyRoleLoginAsync(Guid userId, Guid tenantId, string email, CancellationToken ct = default) => Task.CompletedTask;
        public Task WriteAsync(string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default) => Task.CompletedTask;
        public Task<bool> WriteOnceAsync(Guid auditId, string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default) =>
            Task.FromResult(true);
    }
}
