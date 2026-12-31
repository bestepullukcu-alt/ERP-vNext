namespace Diten.Platform.API.AgentWorkItems;

/// <summary>
/// MOD-0024-FU04 §8 — whether <c>api/v1/agent-work-items</c> is open, decided once at start. Open = switched on, in
/// Development or Test, with at least one tenant and no blank or unreadable tenant id. Everything else is closed (404).
///
/// <para>The section is read as TEXT, not bound: a value nobody can understand closes the endpoints and never stops
/// Platform from starting, and a blank id in the list is seen instead of being dropped by the binder.</para>
/// </summary>
public sealed class AgentWorkItemsOptions
{
    public const string SectionName = "AgentWorkItems";

    private static readonly string[] AllowedEnvironments = ["Development", "Test"];

    private readonly HashSet<Guid> _allowedTenants = [];

    public AgentWorkItemsOptions(IConfiguration configuration, IHostEnvironment environment)
    {
        var section = configuration.GetSection(SectionName);
        if (!string.Equals(section["Enabled"]?.Trim(), "true", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        Misconfiguration = Read(section.GetSection("AllowedTenantIds"), environment);
        IsOpen = Misconfiguration is null;
    }

    public bool IsOpen { get; }

    /// <summary>Why the endpoints stay closed although they are switched on; null when nothing is wrong.</summary>
    public string? Misconfiguration { get; }

    public bool Allows(Guid tenantId) => _allowedTenants.Contains(tenantId);

    private string? Read(IConfigurationSection allowedTenantIds, IHostEnvironment environment)
    {
        if (!AllowedEnvironments.Contains(environment.EnvironmentName, StringComparer.OrdinalIgnoreCase))
        {
            return "they are answered only in the Development and Test environments";
        }

        var ids = allowedTenantIds.GetChildren().Select(item => item.Value).ToList();
        if (ids.Count == 0)
        {
            return "AllowedTenantIds is empty";
        }

        foreach (var text in ids)
        {
            if (!Guid.TryParse(text, out var tenantId) || tenantId == Guid.Empty)
            {
                return "AllowedTenantIds holds a blank or unreadable id";
            }

            _allowedTenants.Add(tenantId);
        }

        return null;
    }
}

/// <summary>Writes the one warning line when the endpoints are switched on but stay closed.</summary>
internal sealed class AgentWorkItemsStartupNotice(
    AgentWorkItemsOptions options, ILogger<AgentWorkItemsStartupNotice> logger) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (options.Misconfiguration is { } reason)
        {
            logger.LogWarning("AgentWorkItems is enabled, but its endpoints stay closed: {Reason}", reason);
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

public static class AgentWorkItemsRegistration
{
    public static IServiceCollection AddAgentWorkItems(this IServiceCollection services)
    {
        services.AddSingleton<AgentWorkItemsOptions>();
        services.AddHostedService<AgentWorkItemsStartupNotice>();
        return services;
    }
}
