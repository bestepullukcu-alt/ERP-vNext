using System.Net;
using System.Text.Json;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Features.Knowledge.Content;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Infrastructure.Artifacts;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Diten.CrmService.Infrastructure.Knowledge;

/// <summary>
/// MOD-0162-FU06 — <see cref="IKnowledgeFileVersionResolver"/> over the Platform's USER endpoints through the Gateway,
/// with the author's token: document → its current version → the right to download that version. The last one is asked by
/// opening the download and reading ONLY its status: the body is never read. A closed list of answers — anything not named
/// here refuses the save as "cannot reach", never as "allowed"; a redirect is one of them (it is not followed). 10 s for
/// each call, its body included.
/// </summary>
public sealed class GatewayKnowledgeFileVersionResolver : IKnowledgeFileVersionResolver
{
    private static readonly TimeSpan CallTimeout = TimeSpan.FromSeconds(10);

    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ITenantContext _tenant;
    private readonly ILogger<GatewayKnowledgeFileVersionResolver> _logger;

    public GatewayKnowledgeFileVersionResolver(HttpClient http, IConfiguration configuration,
        IHttpContextAccessor httpContextAccessor, ITenantContext tenant, ILogger<GatewayKnowledgeFileVersionResolver> logger)
    {
        _http = http;
        _httpContextAccessor = httpContextAccessor;
        _tenant = tenant;
        _logger = logger;
        _http.BaseAddress = DocumentRepositoryCallerContext.GatewayBase(configuration);
        _http.Timeout = Timeout.InfiniteTimeSpan; // it would end at the headers; each call sets its own limit instead
    }

    public async Task<KnowledgeFileVersionResolution> ResolveCurrentAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var documentPath = $"api/v1/document-management/controlled-documents/{documentId:D}";
        try
        {
            var (document, documentError) = await ReadAsync(documentPath, cancellationToken);
            if (document is not { } facts)
            {
                return KnowledgeFileVersionResolution.Failed(documentError!);
            }

            // The Platform shows an archived document to the author; no reader would get its file (K-FU06-3), so it is
            // refused as a deleted one is.
            if (facts.GetProperty("status").GetString() != ControlledDocumentFileVersion.ServedDocumentStatus)
            {
                return KnowledgeFileVersionResolution.Failed(KnowledgeReasonCodes.FileDocumentNotFound);
            }

            if (facts.GetProperty("currentVersionId") is not { ValueKind: JsonValueKind.String } current)
            {
                return KnowledgeFileVersionResolution.Failed(KnowledgeReasonCodes.FileDocumentNotFound);
            }

            var versionId = current.GetGuid();
            var versionPath = $"{documentPath}/versions/{versionId:D}";
            var (version, versionError) = await ReadAsync(versionPath, cancellationToken);
            if (version is not { } read)
            {
                return KnowledgeFileVersionResolution.Failed(versionError!);
            }

            if (await ProbeDownloadAsync(versionPath + "/download", cancellationToken) is { } refused)
            {
                return KnowledgeFileVersionResolution.Failed(refused);
            }

            var file = read.GetProperty("file");
            return KnowledgeFileVersionResolution.Resolved(new KnowledgeContentFilePin
            {
                DocumentId = documentId,
                VersionId = versionId,
                VersionNumber = read.GetProperty("versionNumber").GetInt32(),
                FileName = file.GetProperty("fileName").GetString()!,
                MediaType = file.GetProperty("mediaType").GetString()!,
                ByteSize = file.GetProperty("byteSize").GetInt64(),
                Checksum = file.GetProperty("checksum").GetString()!,
                UploadedAt = read.GetProperty("uploadedAt").GetDateTimeOffset()
            });
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested
            && ex is HttpRequestException or OperationCanceledException or IOException or JsonException
                or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            _logger.LogWarning("knowledge.file.resolve_unreachable {Type}", ex.GetType().Name);
            return KnowledgeFileVersionResolution.Failed(KnowledgeReasonCodes.FileDependencyUnavailable);
        }
    }

    /// <summary>The <c>data</c> of a read; a document the author cannot see (403 or 404) is "not found" either way.</summary>
    private async Task<(JsonElement? Data, string? ErrorCode)> ReadAsync(string path, CancellationToken cancellationToken)
    {
        using var limit = Limit(cancellationToken);
        using var response = await SendAsync(path, limit.Token);
        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
        {
            return (null, KnowledgeReasonCodes.FileDocumentNotFound);
        }

        if (response.StatusCode != HttpStatusCode.OK)
        {
            return (null, Unavailable(response));
        }

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(limit.Token));
        return (body.RootElement.GetProperty("data").Clone(), null);
    }

    /// <returns>Null when the author may download the version, else the code that refuses the save.</returns>
    private async Task<string?> ProbeDownloadAsync(string path, CancellationToken cancellationToken)
    {
        using var limit = Limit(cancellationToken);
        using var response = await SendAsync(path, limit.Token);
        return response.StatusCode switch
        {
            HttpStatusCode.OK => null,
            HttpStatusCode.Forbidden => KnowledgeReasonCodes.FileDownloadNotPermitted,
            HttpStatusCode.NotFound => KnowledgeReasonCodes.FileDocumentNotFound,
            _ => Unavailable(response)
        };
    }

    private static CancellationTokenSource Limit(CancellationToken cancellationToken)
    {
        var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(CallTimeout);
        return limit;
    }

    private async Task<HttpResponseMessage> SendAsync(string path, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        DocumentRepositoryCallerContext.Forward(request, _httpContextAccessor, _tenant);
        return await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
    }

    private string Unavailable(HttpResponseMessage response)
    {
        _logger.LogWarning("knowledge.file.resolve_refused Status={Status}", (int)response.StatusCode);
        return KnowledgeReasonCodes.FileDependencyUnavailable;
    }
}
