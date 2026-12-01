using System.Globalization;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Diten.ProcurementService.Infrastructure.Clients;

/// <summary>
/// MOD-0142-FU01 §8.1 — the GRN → INVENTORY / TRACE / LOCATION wiring and its start-up checks (AC-1, AC-30). Every refusal
/// names the setting; none of the values is a secret.
///
/// <list type="bullet">
/// <item><c>Inventory:Mode</c> = <c>Http</c> | <c>Mock</c>; absent → <c>Http</c>; anything else stops the start-up.
/// <c>Mock</c> is accepted ONLY in the <c>Testing</c> environment — a Development or Production host can never run GRN
/// against the mock (stock would rise nowhere). The mode selects the three clients together.</item>
/// <item><c>Http</c>: <c>Inventory:ReferenceBaseUrl</c> must be an absolute http/https URL (S-9, owner decision 2026-11-27 (2)
/// item 8: a wrongly configured service does not start, instead of answering 503 in the middle of a receipt).</item>
/// <item><c>Inventory:RequestTimeoutSeconds</c> (default 10) is the typed clients' timeout; no retry inside a client.</item>
/// <item><c>Grn:PostingLeaseSeconds</c> (default 60) ≥ 3 × the request timeout; <c>Grn:MaxPostingAttempts</c> (default 5) in 1–20.</item>
/// </list>
/// </summary>
public static class InventoryModeRegistration
{
    public const string ModeHttp = "Http";
    public const string ModeMock = "Mock";
    public const string MockEnvironment = "Testing";

    public static IServiceCollection AddGrnInventoryIntegration(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var mode = configuration["Inventory:Mode"];
        if (string.IsNullOrWhiteSpace(mode))
        {
            mode = ModeHttp;
        }

        if (mode is not (ModeHttp or ModeMock))
        {
            throw new InvalidOperationException($"Configuration error: 'Inventory:Mode' must be '{ModeHttp}' or '{ModeMock}' (found '{mode}').");
        }

        if (mode == ModeMock && !string.Equals(environment.EnvironmentName, MockEnvironment, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Configuration error: 'Inventory:Mode' = '{ModeMock}' is accepted only in the '{MockEnvironment}' environment (this is '{environment.EnvironmentName}').");
        }

        var timeoutSeconds = Number(configuration, "Inventory:RequestTimeoutSeconds", 10);
        if (timeoutSeconds < 1)
        {
            throw new InvalidOperationException("Configuration error: 'Inventory:RequestTimeoutSeconds' must be a positive whole number of seconds.");
        }

        var leaseSeconds = Number(configuration, "Grn:PostingLeaseSeconds", 60);
        if (leaseSeconds < 3 * timeoutSeconds)
        {
            throw new InvalidOperationException(
                $"Configuration error: 'Grn:PostingLeaseSeconds' ({leaseSeconds}) must be at least 3 × 'Inventory:RequestTimeoutSeconds' ({timeoutSeconds}).");
        }

        var maxAttempts = Number(configuration, "Grn:MaxPostingAttempts", 5);
        if (maxAttempts is < 1 or > 20)
        {
            throw new InvalidOperationException($"Configuration error: 'Grn:MaxPostingAttempts' must be between 1 and 20 (found {maxAttempts}).");
        }

        services.AddSingleton(new GrnPostingOptions(leaseSeconds, maxAttempts, timeoutSeconds));
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IUpstreamCallContext, HttpUpstreamCallContext>();
        services.AddScoped<GrnInventoryPostingService>();

        if (mode == ModeMock)
        {
            services.AddSingleton<IInventoryPostingClient, MockInventoryPostingClient>();
            services.AddSingleton<ITraceLotClient, MockTraceLotClient>();
            services.AddSingleton<ILocationReferenceClient, MockLocationReferenceClient>();
            return services;
        }

        var baseUrl = configuration["Inventory:ReferenceBaseUrl"];
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var root) || root.Scheme is not ("http" or "https"))
        {
            throw new InvalidOperationException(
                "Configuration error: 'Inventory:ReferenceBaseUrl' must be an absolute http/https URL (the Gateway) when 'Inventory:Mode' is 'Http'.");
        }

        var timeout = TimeSpan.FromSeconds(timeoutSeconds);
        services.AddHttpClient<IInventoryPostingClient, HttpInventoryPostingClient>(c => c.Timeout = timeout);
        services.AddHttpClient<ITraceLotClient, HttpTraceLotClient>(c => c.Timeout = timeout);
        services.AddHttpClient<ILocationReferenceClient, HttpLocationReferenceClient>(c => c.Timeout = timeout);
        return services;
    }

    /// <summary>An absent setting takes the default; a present one must be a whole number.</summary>
    private static int Number(IConfiguration configuration, string name, int fallback)
    {
        var raw = configuration[name];
        if (string.IsNullOrWhiteSpace(raw))
        {
            return fallback;
        }

        return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new InvalidOperationException($"Configuration error: '{name}' must be a whole number (found '{raw}').");
    }
}
