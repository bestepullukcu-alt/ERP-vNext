using System.Net;
using System.Text.Json;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.VisitEvidence;
using Diten.CrmService.Infrastructure.Commercial;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

// The namespace is not "...Infrastructure.Account": a sibling namespace named Account would shadow the Account entity
// for every other Infrastructure namespace.
namespace Diten.CrmService.Infrastructure.AccountVisibility;

/// <summary>
/// MOD-0149-FU02 §3.5 — the company countries of a read-all holder (fail closed):
/// <list type="number">
/// <item>the Platform primary seat through the existing <see cref="IOrganizationSeatReader"/> (the own seat needs no key):
/// <c>Available = false</c> ⇒ <see cref="CompanyCountryOutcome.Unavailable"/>; no seat / no legal entity on it ⇒
/// <see cref="CompanyCountryOutcome.NoCompany"/> (OD-1) — the pre-order order (<c>PreOrderContext.cs:143-176</c>);</item>
/// <item>MDM <c>GET api/legal-entities</c> through the Gateway with the CALLER's token (<c>mdm.legal-entities.read</c>;
/// the <see cref="MdmPreOrderDirectory"/> transport, 10 s): non-2xx (403 included — OD-13), timeout, a body that is not
/// a JSON array of legal entities ⇒ <see cref="CompanyCountryOutcome.Unavailable"/>;</item>
/// <item>the tree walk and the countries: <see cref="CompanyCountries.FromTree"/>.</item>
/// </list>
/// No cache across requests (the resolver caches per request).
/// </summary>
public sealed class MdmCompanyCountryReader : ICompanyCountryReader
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _context;
    private readonly ITenantContext _tenant;
    private readonly IOrganizationSeatReader _seats;
    private readonly ILogger<MdmCompanyCountryReader> _logger;

    public MdmCompanyCountryReader(HttpClient http, IConfiguration configuration, IHttpContextAccessor context, ITenantContext tenant,
        IOrganizationSeatReader seats, ILogger<MdmCompanyCountryReader> logger)
    {
        _http = http;
        _context = context;
        _tenant = tenant;
        _seats = seats;
        _logger = logger;
        var gateway = configuration["Gateway:BaseUrl"] ?? configuration["GatewayUrl"] ?? "http://localhost:5000";
        _http.BaseAddress ??= new Uri(gateway.TrimEnd('/') + "/");
    }

    public async Task<CompanyCountries> ReadAsync(Guid callerId, CancellationToken ct)
    {
        if (_tenant.TenantId is null || callerId == Guid.Empty)
        {
            return CompanyCountries.Unavailable;
        }

        var seat = await _seats.GetAsync(callerId.ToString("D"), ct);
        if (!seat.Available)
        {
            _logger.LogWarning("crm.visibility.company_unavailable Source=platform-seat");
            return CompanyCountries.Unavailable;
        }

        if (seat.Primary?.LegalEntityId is not { } legalEntityId || legalEntityId == Guid.Empty)
        {
            return CompanyCountries.NoCompany;
        }

        var legalEntities = await ListLegalEntitiesAsync(ct);
        return legalEntities is null
            ? CompanyCountries.Unavailable
            : CompanyCountries.FromTree(legalEntityId, legalEntities);
    }

    /// <summary>Every legal entity of the tenant, or null when MDM could not be asked.</summary>
    private async Task<IReadOnlyList<CompanyCountries.LegalEntityNode>?> ListLegalEntitiesAsync(CancellationToken ct)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(Timeout);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "api/legal-entities");
            MdmForwarding.Forward(request, _context, _tenant);
            using var response = await _http.SendAsync(request, timeout.Token);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("crm.visibility.company_unavailable Source=mdm Status={Status}", (int)response.StatusCode);
                return null;
            }

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
            var root = document.RootElement;
            var data = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var d) ? d : root;
            if (data.ValueKind != JsonValueKind.Array)
            {
                _logger.LogWarning("crm.visibility.company_unavailable Source=mdm Reason=body");
                return null;
            }

            var nodes = new List<CompanyCountries.LegalEntityNode>();
            foreach (var row in data.EnumerateArray())
            {
                if (row.ValueKind != JsonValueKind.Object || GuidOf(row, "legalEntityId") is not { } id)
                {
                    _logger.LogWarning("crm.visibility.company_unavailable Source=mdm Reason=row");
                    return null;
                }

                nodes.Add(new CompanyCountries.LegalEntityNode(id, GuidOf(row, "parentLegalEntityId"), Text(row, "countryCode")));
            }

            return nodes;
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or NotSupportedException
                                       or InvalidOperationException)
        {
            _logger.LogWarning(ex, "crm.visibility.company_unavailable Source=mdm");
            return null;
        }
    }

    private static string? Text(JsonElement e, string name)
        => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static Guid? GuidOf(JsonElement e, string name)
        => Text(e, name) is { } raw && Guid.TryParse(raw, out var id) && id != Guid.Empty ? id : null;
}
