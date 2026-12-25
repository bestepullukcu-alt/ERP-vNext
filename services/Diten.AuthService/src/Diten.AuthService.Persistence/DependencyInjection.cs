using Diten.BuildingBlocks.Security.Secrets;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Domain.Repositories;
using Diten.AuthService.Persistence.Configurations;
using Diten.AuthService.Persistence.Repositories;
using Diten.AuthService.Persistence.Seed;
using Diten.AuthService.Persistence.Serialization;
using Diten.AuthService.Persistence.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace Diten.AuthService.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddEntitlementReconciliationPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>()
            ?? throw new InvalidOperationException("MONGO_SETTINGS_REQUIRED");
        if (string.IsNullOrWhiteSpace(settings.ConnectionString) || string.IsNullOrWhiteSpace(settings.DatabaseName))
            throw new InvalidOperationException("MONGO_SETTINGS_REQUIRED");
        BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        var conventions = new ConventionPack { new IgnoreExtraElementsConvention(true) };
        ConventionRegistry.Register("EntitlementOperationalIgnoreExtraElements", conventions,
            type => type.Namespace?.StartsWith("Diten.AuthService.Domain", StringComparison.Ordinal) == true);
        var clientSettings = MongoClientSettings.FromConnectionString(settings.ConnectionString);
        clientSettings.GuidRepresentation = GuidRepresentation.Standard;
        clientSettings.ApplicationName = "Diten.AuthService.EntitlementReconciliation";
        clientSettings.RetryWrites = false;
        clientSettings.ReadPreference = ReadPreference.Primary;
        clientSettings.ReadConcern = ReadConcern.Majority;
        clientSettings.WriteConcern = WriteConcern.WMajority;
        var client = new MongoClient(clientSettings);
        services.AddSingleton<IMongoDatabase>(client.GetDatabase(settings.DatabaseName));
        services.AddSingleton<IEntitlementReconciliationOperationStore, EntitlementReconciliationOperationStore>();
        return services;
    }

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.ValidateRequiredSecrets(configuration, environment, "AuthService.Persistence", [
            new("MongoDbSettings:ConnectionString", "AuthService.Persistence", SecretRequirementKind.ConnectionString)
        ]);

        // MongoDB Serializers
        // WP-INFRA-AUTH-ACCOUNT-KIND-01 (C1/C2) — the registration is process-global and THROWS once a Guid
        // serializer has been registered or merely looked up. In production that never happens (one host, one
        // startup, this line runs first). In a shared test process that hosts the real Api in-process
        // (WebApplicationFactory) after some EARLIER, unrelated Guid-touching operation has already caused the
        // driver's own auto-registration — measured: taking the whole AuthService host down over it broke the
        // Auth suite far beyond this WP's scope. GuidSerializerRegistration.EnsureStandard() distinguishes a
        // second COMPATIBLE registration (silent no-op) from an INCOMPATIBLE one (a loud Console.Error warning,
        // not a throw — see its own remarks for the measured reason).
        GuidSerializerRegistration.EnsureStandard();

        // MongoDB Conventions - Globally ignore extra elements to prevent deserialization errors on schema changes
        var conventionPack = new ConventionPack
        {
            new IgnoreExtraElementsConvention(true)
        };
        ConventionRegistry.Register("IgnoreExtraElementsConvention", conventionPack, type => true);

        // Settings
        var mongoSection = configuration.GetSection("MongoDbSettings");
        if (!mongoSection.Exists())
            throw new InvalidOperationException("Configuration error: 'MongoDbSettings' section is missing in appsettings.json.");

        var mongoSettings = new MongoDbSettings();
        mongoSection.Bind(mongoSettings);

        if (string.IsNullOrWhiteSpace(mongoSettings.ConnectionString))
            throw new InvalidOperationException("Configuration error: 'MongoDbSettings:ConnectionString' is missing.");

        if (string.IsNullOrWhiteSpace(mongoSettings.DatabaseName))
            throw new InvalidOperationException("Configuration error: 'MongoDbSettings:DatabaseName' is missing.");

        services.AddSingleton(mongoSettings);

        // Drivers
        var clientSettings = MongoClientSettings.FromConnectionString(mongoSettings.ConnectionString);
        clientSettings.GuidRepresentation = GuidRepresentation.Standard;
        var client = new MongoClient(clientSettings);
        var database = client.GetDatabase(mongoSettings.DatabaseName);

        services.AddSingleton<IMongoClient>(client);
        services.AddSingleton<IMongoDatabase>(database);

        // Repositories
        // BL-521 FIX6 item 13 (D') — the user repository every handler gets hides platform accounts from a tenant actor
        // (see PlatformAccountScopedUserRepository); the Mongo implementation underneath is unchanged.
        services.AddScoped<UserRepository>();
        services.AddScoped<IUserRepository, PlatformAccountScopedUserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IUserListReader, UserListReader>();
        services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
        services.AddScoped<IRoleAssignmentVersionService, RoleAssignmentVersionRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IPlatformUserRepository, PlatformUserRepository>();
        services.AddScoped<ITenantUserMembershipRepository, TenantUserMembershipRepository>();
        services.AddScoped<IIntegrationEventInboxRepository, IntegrationEventInboxRepository>();
        services.AddScoped<IAuthAuditService, AuthAuditService>();
        services.AddScoped<IMfaChallengeRepository, MfaChallengeRepository>();
        services.AddScoped<IServiceClientIdentityRepository, ServiceClientIdentityRepository>();
        services.AddScoped<IServiceClientTenantGrantRepository, ServiceClientTenantGrantRepository>();
        services.AddScoped<IESignReauthTicketRepository, ESignReauthTicketRepository>();
        services.AddScoped<IESignReauthWindowRepository, ESignReauthWindowRepository>();
        // MOD-0360-FU01 — supplier actor bindings and their access history (trail auth-tedarikci-erisim-gecmisi). The
        // writer is also registered as itself: the binding repository writes the outcome row in its own transaction.
        services.AddScoped<SupplierAccessAuditWriter>();
        services.AddScoped<ISupplierAccessAuditWriter>(sp => sp.GetRequiredService<SupplierAccessAuditWriter>());
        services.AddScoped<ISupplierAccessAuditReader, SupplierAccessAuditReader>();
        services.AddScoped<ISupplierActorBindingRepository, SupplierActorBindingRepository>();
        // MOD-0360-FU02 DL-1 — session revocation records (tokenRevocations) and the session access history (trail
        // auth-oturum-erisim-gecmisi, rows in authAuditLogs). Sequential writes, no transaction (SQ-22).
        services.AddScoped<ITokenRevocationRepository, TokenRevocationRepository>();
        services.AddScoped<ISessionAccessAuditWriter, SessionAccessAuditWriter>();
        services.AddScoped<ISessionAccessAuditReader, SessionAccessAuditReader>();

        // Ensure Indexes and Seed Data
        // Note: In a production environment, this might be handled by an initialization service or migration tool.
        // For this project, we execute it during DI registration as requested.
        try
        {
            MongoDbIndexConfigurations.EnsureIndexesAsync(database).GetAwaiter().GetResult();
            // WP-AUTH-ADMIN-BOOTSTRAP-01 — the system seed (permissions, roles, templates) in every environment, then the account
            // step: dev accounts in Development only, each also under its opt-in key (platform administrator, mock users, dev
            // tenant administrator);
            // anywhere else no account is created, deleted or switched on (AdminAccountSeed).
            DataSeeder.SeedAsync(database).GetAwaiter().GetResult();
            AdminAccountSeed.RunAsync(database, new AdminAccountSeed.Settings(
                    Development: environment.IsDevelopment(),
                    PlatformAdmin: configuration.GetValue<bool>(DevAccountSeed.PlatformAdminOptInConfigurationKey),
                    MockUsers: configuration.GetValue<bool>(DevAccountSeed.MockUsersOptInConfigurationKey),
                    TenantAdmin: configuration.GetValue<bool>(DevAccountSeed.TenantAdminOptInConfigurationKey)))
                .GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            // Log or handle initial connection errors
            Console.WriteLine($"MongoDB Initialization Error: {ex.Message}");
        }

        return services;
    }
}
