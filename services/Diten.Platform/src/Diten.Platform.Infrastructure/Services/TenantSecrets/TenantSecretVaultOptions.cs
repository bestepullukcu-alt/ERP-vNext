using Diten.BuildingBlocks.Security.Secrets;
using Diten.Platform.Application.Features.TenantSecrets.Ports;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Diten.Platform.Infrastructure.Services.TenantSecrets;

/// <summary>
/// MOD-0012-FU01 §8.2 — the master KEKs of the tenant secret vault, as read through the MOD-0012 <c>ISecretsProvider</c>
/// (production: environment variables only). No key name has an underscore (§19.2 item 4).
/// <list type="bullet">
/// <item><c>TenantSecretVault:Kek:CurrentId</c> → <c>TenantSecretVault__Kek__CurrentId</c> (1..32, <c>[a-z0-9-]</c>)</item>
/// <item><c>TenantSecretVault:Kek:Current</c> → <c>TenantSecretVault__Kek__Current</c> (base64, exactly 32 bytes decoded)</item>
/// <item><c>TenantSecretVault:Kek:Previous:{id}</c> → <c>TenantSecretVault__Kek__Previous__{id}</c> (during a rotation)</item>
/// </list>
/// The values never leave this object in a message, a log or <see cref="object.ToString"/>.
/// </summary>
public sealed class TenantSecretVaultOptions
{
    public const string CurrentIdKey = "TenantSecretVault:Kek:CurrentId";
    public const string CurrentKey = "TenantSecretVault:Kek:Current";
    public const string PreviousPrefix = "TenantSecretVault:Kek:Previous";

    /// <summary>Where the API layer's consumer list is configured; a non-empty list makes the KEK mandatory.</summary>
    public const string ConsumerEntriesPath = "TrustedSecretVaultConsumerAuthorization:Entries";

    public string? CurrentId { get; set; }
    public string? Current { get; set; }
    public List<TenantSecretVaultPreviousKek> Previous { get; set; } = [];

    /// <summary>True when at least one vault consumer entry is configured.</summary>
    public bool ConsumersConfigured { get; set; }

    public override string ToString() => $"TenantSecretVaultOptions {{ CurrentId = {CurrentId}, Previous = {Previous.Count} }}";
}

public sealed class TenantSecretVaultPreviousKek
{
    public string Id { get; set; } = string.Empty;
    public string? Value { get; set; }

    public override string ToString() => $"TenantSecretVaultPreviousKek {{ Id = {Id} }}";
}

/// <summary>Fills <see cref="TenantSecretVaultOptions"/> from <see cref="ISecretsProvider"/> — never by binding the configuration section directly.</summary>
public sealed class TenantSecretVaultOptionsSetup : IConfigureOptions<TenantSecretVaultOptions>
{
    private readonly ISecretsProvider _secrets;
    private readonly IConfiguration _configuration;

    public TenantSecretVaultOptionsSetup(ISecretsProvider secrets, IConfiguration configuration)
    {
        _secrets = secrets ?? throw new ArgumentNullException(nameof(secrets));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }

    public void Configure(TenantSecretVaultOptions options)
    {
        options.CurrentId = Read(TenantSecretVaultOptions.CurrentIdKey);
        options.Current = Read(TenantSecretVaultOptions.CurrentKey);
        options.Previous = _secrets.GetSecretsAsync(TenantSecretVaultOptions.PreviousPrefix, CancellationToken.None)
            .GetAwaiter().GetResult()
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => new TenantSecretVaultPreviousKek
            {
                Id = pair.Key[(TenantSecretVaultOptions.PreviousPrefix.Length + 1)..],
                Value = pair.Value
            })
            .ToList();
        options.ConsumersConfigured = _configuration.GetSection(TenantSecretVaultOptions.ConsumerEntriesPath).GetChildren().Any();
    }

    private string? Read(string key)
    {
        try
        {
            return _secrets.GetSecretAsync(key, CancellationToken.None).GetAwaiter().GetResult();
        }
        catch (SecretValidationException)
        {
            return null; // missing or empty: the validator decides whether that is allowed
        }
    }
}

public static class TenantSecretVaultServiceCollectionExtensions
{
    /// <summary>
    /// MOD-0012-FU01 — the vault's Infrastructure registrations: the KEK options with their start-up validation
    /// (<c>ValidateOnStart</c>: an invalid KEK stops the Platform), the KEK provider, the cipher and the repository.
    /// </summary>
    public static IServiceCollection AddTenantSecretVault(this IServiceCollection services)
    {
        services.AddOptions<TenantSecretVaultOptions>().ValidateOnStart();
        services.AddSingleton<IConfigureOptions<TenantSecretVaultOptions>, TenantSecretVaultOptionsSetup>();
        services.AddSingleton<IValidateOptions<TenantSecretVaultOptions>, TenantSecretVaultOptionsValidator>();
        services.AddSingleton<IKeyEncryptionKeyProvider, EnvironmentKeyEncryptionKeyProvider>();
        services.AddSingleton<ITenantSecretCipher, AesGcmTenantSecretCipher>();
        services.AddScoped<ITenantSecretRepository, TenantSecretRepository>();
        return services;
    }
}
