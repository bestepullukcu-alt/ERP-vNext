using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Infrastructure.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Infrastructure.Directory;

/// <summary>
/// The organisation directory and the legal entity name, through the Gateway with the caller's token. A refusal, a missing
/// record and an outage stay apart; an answer that cannot be read is an outage, never an empty directory.
/// </summary>
public sealed class GatewayDirectoryClient : IDirectoryClient
{
    private const string UnitsPath = "/api/platform/organization-units";
    private const string PositionsPath = "/api/platform/positions";
    private const string AssignmentsPath = "/api/platform/position-assignments";
    private const string LegalEntitiesPath = "/api/legal-entities";

    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _accessor;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<GatewayDirectoryClient> _logger;

    public GatewayDirectoryClient(
        HttpClient httpClient,
        IConfiguration configuration,
        IHttpContextAccessor accessor,
        ITenantContext tenantContext,
        ILogger<GatewayDirectoryClient> logger)
    {
        _httpClient = httpClient;
        _accessor = accessor;
        _tenantContext = tenantContext;
        _logger = logger;
        _httpClient.BaseAddress = new Uri(configuration["Gateway:BaseUrl"] ?? "http://localhost:5000");
    }

    public Task<DirectoryRead<OrganizationUnitEntry>> ReadOrganizationUnitsAsync(CancellationToken cancellationToken)
        => ReadListAsync(
            UnitsPath,
            "organization_units",
            item => new OrganizationUnitEntry(
                Text(item, "name") ?? string.Empty,
                Id(item, "legalEntityId"),
                Property(item, "isArchived") is { ValueKind: JsonValueKind.True },
                Text(item, "status"),
                Day(item, "effectiveFrom"),
                Day(item, "effectiveTo")),
            cancellationToken);

    public Task<DirectoryRead<PositionEntry>> ReadPositionsAsync(CancellationToken cancellationToken)
        => ReadListAsync(
            PositionsPath,
            "positions",
            item => new PositionEntry(
                Text(item, "name") ?? string.Empty,
                Guid.TryParse(Text(item, "reportsToPositionId"), out var above) ? above : null,
                Property(item, "isArchived") is { ValueKind: JsonValueKind.True },
                Id(item, "organizationUnitId"),
                Text(item, "status"),
                Day(item, "effectiveFrom"),
                Day(item, "effectiveTo")),
            cancellationToken);

    public Task<DirectoryRead<PositionAssignmentEntry>> ReadPositionAssignmentsAsync(CancellationToken cancellationToken)
        => ReadListAsync(
            AssignmentsPath,
            "position_assignments",
            item => new PositionAssignmentEntry(
                Id(item, "positionId"),
                Id(item, "userId"),
                Text(item, "assignmentType"),
                Property(item, "isCancelled") is { ValueKind: JsonValueKind.True },
                Day(item, "effectiveFrom"),
                Day(item, "effectiveTo")),
            cancellationToken);

    /// <summary>Without a filter the answer holds every legal entity of the tenant; it is not paged.</summary>
    public Task<DirectoryRead<LegalEntityEntry>> ReadLegalEntitiesAsync(CancellationToken cancellationToken)
        => ReadListAsync(
            LegalEntitiesPath,
            "legal_entities",
            item => new LegalEntityEntry(LegalEntityName(item) ?? string.Empty),
            cancellationToken,
            idName: "legalEntityId");

    public async Task<NamedValue> ReadLegalEntityNameAsync(Guid legalEntityId, CancellationToken cancellationToken)
    {
        var (status, data) = await GetAsync($"/api/legal-entities/{legalEntityId:D}", "legal_entity", cancellationToken);
        if (status == HttpStatusCode.Forbidden)
        {
            return new NamedValue(NamedValue.Forbidden);
        }

        if (status == HttpStatusCode.NotFound)
        {
            return new NamedValue(NamedValue.NotFound);
        }

        if (data is { ValueKind: JsonValueKind.Object } record)
        {
            if (LegalEntityName(record) is { } name)
            {
                return NamedValue.Of(name);
            }
        }

        return new NamedValue(NamedValue.Unavailable);
    }

    /// <summary>Only the name is taken from the record.</summary>
    private static string? LegalEntityName(JsonElement record)
        => new[] { Text(record, "displayName"), Text(record, "legalName") }.FirstOrDefault(name => !string.IsNullOrWhiteSpace(name));

    private async Task<DirectoryRead<T>> ReadListAsync<T>(
        string path,
        string what,
        Func<JsonElement, T> read,
        CancellationToken cancellationToken,
        string idName = "id")
    {
        var (status, data) = await GetAsync(path, what, cancellationToken);
        if (status == HttpStatusCode.Forbidden)
        {
            return DirectoryRead<T>.Failed(NamedValue.Forbidden);
        }

        if (data is not { ValueKind: JsonValueKind.Array } items)
        {
            return DirectoryRead<T>.Failed(NamedValue.Unavailable);
        }

        var entries = new Dictionary<Guid, T>();
        foreach (var item in items.EnumerateArray())
        {
            if (Guid.TryParse(Text(item, idName), out var id))
            {
                entries[id] = read(item);
            }
        }

        return DirectoryRead<T>.Read(entries);
    }

    /// <summary>The status and, for a successful envelope, its <c>data</c>. No status means that no answer came.</summary>
    private async Task<(HttpStatusCode? Status, JsonElement? Data)> GetAsync(string path, string what, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            CallerHeaders.Forward(request, _tenantContext, _accessor);
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("A directory read was refused. Directory={Directory} StatusCode={StatusCode}", what, (int)response.StatusCode);
                return (response.StatusCode, null);
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = document.RootElement;
            return Property(root, "isSuccessful") is { ValueKind: JsonValueKind.True } && Property(root, "data") is { } data
                ? (response.StatusCode, data.Clone())
                : (response.StatusCode, null);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or IOException
                                          || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            // Only the type name: the text of the error can hold an address.
            _logger.LogWarning("A directory is unavailable. Directory={Directory} ErrorType={ErrorType}", what, exception.GetType().FullName);
            return (null, null);
        }
    }

    private static Guid Id(JsonElement source, string name) => Guid.TryParse(Text(source, name), out var id) ? id : Guid.Empty;

    /// <summary>The calendar day of a moment the directory wrote, as it wrote it.</summary>
    private static DateOnly? Day(JsonElement source, string name)
        => Property(source, name) is { ValueKind: JsonValueKind.String } value && value.TryGetDateTimeOffset(out var moment)
            ? DateOnly.FromDateTime(moment.DateTime)
            : null;

    private static JsonElement? Property(JsonElement source, string name)
    {
        if (source.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        foreach (var property in source.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return property.Value;
            }
        }

        return null;
    }

    private static string? Text(JsonElement source, string name)
        => Property(source, name) is { ValueKind: JsonValueKind.String } value ? value.GetString() : null;
}
