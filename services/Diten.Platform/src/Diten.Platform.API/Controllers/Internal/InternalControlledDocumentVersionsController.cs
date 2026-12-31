using System.Security.Cryptography;
using System.Text;
using Diten.Platform.API.Controllers.Common;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.DocumentManagementControlledDocuments.Internal;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.Platform.API.Controllers.Internal;

/// <summary>
/// MOD-0162-FU06 DL-1 (FU06-K6) — the server-to-server read of ONE controlled-document version: its record and its bytes, for
/// a service whose own rules decide who may see it (CRM serves the version pinned on a published content). Same gate as
/// <see cref="InternalDocumentRepositoryController"/>: under <c>/api/internal/*</c> (no Gateway route, bypassed by tenant
/// resolution), the shared internal key checked BEFORE anything is read, and a call that carries a user token is refused — a
/// user goes through <c>api/v1/document-management</c> and its keys, which this controller does not touch.
/// The tenant and the asking module come from the request; <see cref="InternalControlledDocumentVersionReader"/> pins them.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/internal/document-management/controlled-documents/{documentId:guid}/versions/{versionId:guid}")]
public sealed class InternalControlledDocumentVersionsController : CustomBaseController
{
    private const string InternalApiKeyHeader = "X-Internal-Api-Key";
    private const string CorrelationIdHeader = "X-Correlation-Id";

    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;
    private readonly ILogger<InternalControlledDocumentVersionsController> _logger;

    public InternalControlledDocumentVersionsController(
        IMediator mediator,
        IConfiguration configuration,
        ILogger<InternalControlledDocumentVersionsController> logger)
    {
        _mediator = mediator;
        _configuration = configuration;
        _logger = logger;
    }

    private string CorrelationId => Request.Headers[CorrelationIdHeader].FirstOrDefault() ?? HttpContext.TraceIdentifier;

    /// <summary>The version's record. <paramref name="tenantId"/> is bound as text so that a call without the key is 401
    /// whatever else is wrong with it.</summary>
    [HttpGet]
    public async Task<IActionResult> Get(
        Guid documentId, Guid versionId, [FromQuery] string? tenantId, [FromQuery] string? sourceModule, CancellationToken ct)
    {
        if (Refusal() is { } refused)
        {
            return refused;
        }

        return CreateActionResultInstance(await _mediator.Send(
            new GetInternalControlledDocumentVersionQuery(Tenant(tenantId), sourceModule, documentId, versionId, CorrelationId), ct));
    }

    /// <summary>The version's bytes; a byte range is answered here (K-FU06-2), so a consumer can pass one on without
    /// buffering a file that may be 256 MB.</summary>
    [HttpGet("content")]
    public async Task<IActionResult> OpenContent(
        Guid documentId, Guid versionId, [FromQuery] string? tenantId, [FromQuery] string? sourceModule, CancellationToken ct)
    {
        if (Refusal() is { } refused)
        {
            return refused;
        }

        var response = await _mediator.Send(
            new OpenInternalControlledDocumentVersionQuery(Tenant(tenantId), sourceModule, documentId, versionId, CorrelationId), ct);
        if (!response.IsSuccessful || response.Data is null)
        {
            return CreateActionResultInstance(response);
        }

        return File(response.Data.Content, response.Data.MediaType, response.Data.FileName, enableRangeProcessing: true);
    }

    private static Guid Tenant(string? value) => Guid.TryParse(value, out var tenantId) ? tenantId : Guid.Empty;

    /// <summary>401 without the right internal key, and 401 for a call that carries a user token.</summary>
    private IActionResult? Refusal()
    {
        if (!IsInternalRequestAuthorized())
        {
            _logger.LogWarning("Internal controlled document call rejected. CorrelationId={CorrelationId}", CorrelationId);
            return CreateActionResultInstance(Response<InternalControlledDocumentVersionDto>.Fail("Unauthorized.", 401));
        }

        if (Request.Headers.ContainsKey("Authorization"))
        {
            _logger.LogWarning("Internal controlled document call carried a user token. CorrelationId={CorrelationId}", CorrelationId);
            return CreateActionResultInstance(Response<InternalControlledDocumentVersionDto>.Fail("A user token is not accepted here.", 401));
        }

        return null;
    }

    private bool IsInternalRequestAuthorized()
    {
        // The same shared internal secret Platform's other internal endpoints use (InternalDocumentRepositoryController).
        var expected = _configuration["AuthService:InternalApiKey"];
        if (string.IsNullOrWhiteSpace(expected) || !Request.Headers.TryGetValue(InternalApiKeyHeader, out var providedValues))
        {
            return false;
        }

        var provided = providedValues.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(provided))
        {
            return false;
        }

        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        var providedBytes = Encoding.UTF8.GetBytes(provided);
        return expectedBytes.Length == providedBytes.Length
               && CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);
    }
}
