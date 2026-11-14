using System.Globalization;
using System.Text.Json;
using Diten.Platform.API.Controllers.Common;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.TenantSecrets;
using Diten.Platform.Application.Features.TenantSecrets.Commands;
using Diten.Platform.Application.Features.TenantSecrets.Queries;
using Diten.Platform.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.Platform.API.Controllers.Internal;

/// <summary>
/// MOD-0012-FU01 §15 — the tenant secret vault, service to service (Platform 5057); NOT routed by the Gateway and never
/// called by the Web. Authenticated by the <c>TrustedSecretVaultConsumerService</c> scheme only — no <c>[HasPermission]</c>:
/// a person's permission is not this surface's identity (pack §14; emsal <c>InternalTrustedWorkflowConsumerController</c>).
/// Authorisation is the consumer list fixed in code plus, on the writing endpoints, the delegated user's permission named
/// in the consumer's entry (<see cref="TrustedSecretVaultConsumerRequestExecutor"/>). A person's token never passes.
/// <para>No answer of this controller carries an envelope, and only one carries a value: 200 of <c>resolve</c> (DL-2).</para>
/// </summary>
[ApiController]
[Authorize(AuthenticationSchemes = TrustedServiceTokenValidationExtensions.SecretVaultAuthenticationScheme)]
[Route("api/internal/v1/tenant-secrets")]
public sealed class InternalTenantSecretsController : CustomBaseController
{
    private static readonly HashSet<string> WriteMembers = new(StringComparer.Ordinal) { "legalEntityId", "scopeRef", "name", "value", "expiresAt" };
    private static readonly HashSet<string> RotateMembers = new(StringComparer.Ordinal) { "value", "expectedSecretVersion", "expiresAt", "previousValidForHours" };
    private static readonly HashSet<string> RevokeMembers = new(StringComparer.Ordinal) { "expectedSecretVersion", "reason" };
    private static readonly HashSet<string> ResolveMembers = new(StringComparer.Ordinal) { "use" };

    /// <summary>The resolve body is at most <c>{ "use": "Verify" }</c>.</summary>
    public const int MaximumResolveBodyBytes = 1024;

    private readonly IMediator _mediator;
    private readonly TrustedSecretVaultConsumerRequestExecutor _executor;

    public InternalTenantSecretsController(IMediator mediator, TrustedSecretVaultConsumerRequestExecutor executor)
    {
        _mediator = mediator;
        _executor = executor;
    }

    [HttpPost("")]
    public Task<IActionResult> Write(CancellationToken cancellationToken) =>
        _executor.ExecuteWriteAsync(
            HttpContext,
            TenantSecretAuditIntent.WriteRequestType,
            AuditOperation.Create,
            cancellationToken,
            async (caller, idempotencyKey, body, token) =>
            {
                if (!TryParse(body, WriteMembers, out var document, out var error))
                {
                    return Invalid(error);
                }

                using (document)
                {
                    var root = document!.RootElement;
                    if (!TryGuid(root, "legalEntityId", out var legalEntityId) || !TryDate(root, "expiresAt", out var expiresAt)
                        || !TryString(root, "scopeRef", out var scopeRef) || !TryString(root, "name", out var name)
                        || !TryString(root, "value", out var value))
                    {
                        return Invalid("A field has the wrong JSON type or format.");
                    }

                    using var secret = SensitiveSecretValue.FromUtf8(value ?? string.Empty);
                    return await SendAsync(
                        new WriteTenantSecretCommand(caller, idempotencyKey, legalEntityId, scopeRef ?? string.Empty, name ?? string.Empty, secret, expiresAt),
                        token);
                }
            },
            Failure);

    [HttpPost("{vaultRef}/rotate")]
    public Task<IActionResult> Rotate(string vaultRef, CancellationToken cancellationToken) =>
        _executor.ExecuteWriteAsync(
            HttpContext,
            TenantSecretAuditIntent.RotateRequestType,
            AuditOperation.Update,
            cancellationToken,
            async (caller, idempotencyKey, body, token) =>
            {
                if (!TryParse(body, RotateMembers, out var document, out var error))
                {
                    return Invalid(error);
                }

                using (document)
                {
                    var root = document!.RootElement;
                    if (!TryString(root, "value", out var value) || !TryInt(root, "expectedSecretVersion", out var expectedSecretVersion)
                        || !TryDate(root, "expiresAt", out var expiresAt) || !TryInt(root, "previousValidForHours", out var previousValidForHours))
                    {
                        return Invalid("A field has the wrong JSON type or format.");
                    }

                    using var secret = SensitiveSecretValue.FromUtf8(value ?? string.Empty);
                    return await SendAsync(
                        new RotateTenantSecretCommand(
                            caller, idempotencyKey, vaultRef, secret, expectedSecretVersion ?? 0, expiresAt, previousValidForHours ?? 0),
                        token);
                }
            },
            Failure);

    [HttpPost("{vaultRef}/revoke")]
    public Task<IActionResult> Revoke(string vaultRef, CancellationToken cancellationToken) =>
        _executor.ExecuteWriteAsync(
            HttpContext,
            TenantSecretAuditIntent.RevokeRequestType,
            AuditOperation.Revoke,
            cancellationToken,
            async (caller, idempotencyKey, body, token) =>
            {
                if (!TryParse(body, RevokeMembers, out var document, out var error))
                {
                    return Invalid(error);
                }

                using (document)
                {
                    var root = document!.RootElement;
                    if (!TryInt(root, "expectedSecretVersion", out var expectedSecretVersion) || !TryString(root, "reason", out var reason))
                    {
                        return Invalid("A field has the wrong JSON type or format.");
                    }

                    return await SendAsync(
                        new RevokeTenantSecretCommand(caller, idempotencyKey, vaultRef, expectedSecretVersion ?? 0, reason ?? string.Empty),
                        token);
                }
            },
            Failure);

    [HttpGet("{vaultRef}/metadata")]
    public Task<IActionResult> Metadata(string vaultRef, CancellationToken cancellationToken) =>
        _executor.ExecuteReadAsync(
            HttpContext,
            cancellationToken,
            async (caller, token) => CreateActionResultInstance(await _mediator.Send(new GetTenantSecretMetadataQuery(caller, vaultRef), token)),
            Failure);

    /// <summary>
    /// DL-2 — the value. Service token only (the gate of the metadata read; a delegated user is not read here). The body is
    /// optional: nothing, or <c>{ "use": "Use" | "Verify" }</c>. Every answer of this action says <c>Cache-Control: no-store</c>;
    /// neither the request body nor the answer is logged. Not audited (Q-8) — counted, without the value or the reference.
    /// </summary>
    [HttpPost("{vaultRef}/resolve")]
    public Task<IActionResult> Resolve(string vaultRef, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        return _executor.ExecuteReadAsync(
            HttpContext,
            cancellationToken,
            async (caller, token) =>
            {
                var use = await ReadUseAsync(token);
                if (use is null)
                {
                    TenantSecretResolveMetrics.Record(caller.Consumer.ConsumerModule, TenantSecretResolveMetrics.ValidationFailed);
                    return Invalid("The request body must be empty or a JSON object with the one optional member use (Use or Verify).");
                }

                return CreateActionResultInstance(await _mediator.Send(new ResolveTenantSecretQuery(caller, vaultRef, use.Value), token));
            },
            (statusCode, code, message) =>
            {
                TenantSecretResolveMetrics.Record(TenantSecretResolveMetrics.UnlistedOwnerModule, TenantSecretResolveMetrics.ConsumerNotAllowed);
                return Failure(statusCode, code, message);
            });
    }

    /// <summary>
    /// The resolve body, read once and bounded: no body → <c>Use</c>; a JSON object whose only (optional) member is
    /// <c>use</c> → that; anything else → null (400).
    /// </summary>
    private async Task<TenantSecretUse?> ReadUseAsync(CancellationToken cancellationToken)
    {
        var buffer = new byte[MaximumResolveBodyBytes + 1];
        var length = 0;
        while (length < buffer.Length)
        {
            var read = await Request.Body.ReadAsync(buffer.AsMemory(length), cancellationToken);
            if (read == 0)
            {
                break;
            }

            length += read;
        }

        if (length == 0)
        {
            return TenantSecretUse.Use;
        }

        if (length > MaximumResolveBodyBytes || !TryParse(buffer.AsMemory(0, length), ResolveMembers, out var document, out _))
        {
            return null;
        }

        using (document)
        {
            if (!TryString(document!.RootElement, "use", out var use))
            {
                return null;
            }

            return use switch
            {
                null or nameof(TenantSecretUse.Use) => TenantSecretUse.Use,
                nameof(TenantSecretUse.Verify) => TenantSecretUse.Verify,
                _ => null
            };
        }
    }

    /// <summary>Sends a command; a field-rule failure answers 400 in the envelope, with the rule messages (never a value).</summary>
    private async Task<IActionResult> SendAsync<T>(IRequest<Response<T>> command, CancellationToken cancellationToken)
    {
        try
        {
            return CreateActionResultInstance(await _mediator.Send(command, cancellationToken));
        }
        catch (ValidationException exception)
        {
            var messages = exception.Errors.Select(failure => failure.ErrorMessage).Distinct(StringComparer.Ordinal).ToArray();
            return CreateActionResultInstance(Response<NoContent>.Fail(messages, 400, TenantSecretErrorCodes.ValidationFailed));
        }
    }

    private IActionResult Invalid(string message) => Failure(400, TenantSecretErrorCodes.ValidationFailed, message);

    private IActionResult Failure(int statusCode, string code, string message) =>
        CreateActionResultInstance(Response<NoContent>.Fail(message, statusCode, code));

    /// <summary>A JSON object with known members only; the error text never quotes the body.</summary>
    private static bool TryParse(ReadOnlyMemory<byte> body, HashSet<string> members, out JsonDocument? document, out string error)
    {
        document = null;
        error = "The request body must be a JSON object.";
        try
        {
            document = JsonDocument.Parse(body);
        }
        catch (JsonException)
        {
            return false;
        }

        if (document.RootElement.ValueKind != JsonValueKind.Object)
        {
            document.Dispose();
            document = null;
            return false;
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var property in document.RootElement.EnumerateObject())
        {
            if (!members.Contains(property.Name) || !seen.Add(property.Name))
            {
                document.Dispose();
                document = null;
                error = "The request body has an unknown or repeated member.";
                return false;
            }
        }

        return true;
    }

    private static bool TryString(JsonElement root, string name, out string? value)
    {
        value = null;
        if (!root.TryGetProperty(name, out var element) || element.ValueKind == JsonValueKind.Null)
        {
            return true;
        }

        if (element.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        value = element.GetString();
        return true;
    }

    private static bool TryInt(JsonElement root, string name, out int? value)
    {
        value = null;
        if (!root.TryGetProperty(name, out var element) || element.ValueKind == JsonValueKind.Null)
        {
            return true;
        }

        if (element.ValueKind != JsonValueKind.Number || !element.TryGetInt32(out var parsed))
        {
            return false;
        }

        value = parsed;
        return true;
    }

    private static bool TryGuid(JsonElement root, string name, out Guid? value)
    {
        value = null;
        if (!root.TryGetProperty(name, out var element) || element.ValueKind == JsonValueKind.Null)
        {
            return true;
        }

        if (element.ValueKind != JsonValueKind.String || !Guid.TryParseExact(element.GetString(), "D", out var parsed))
        {
            return false;
        }

        value = parsed;
        return true;
    }

    private static bool TryDate(JsonElement root, string name, out DateTime? value)
    {
        value = null;
        if (!root.TryGetProperty(name, out var element) || element.ValueKind == JsonValueKind.Null)
        {
            return true;
        }

        if (element.ValueKind != JsonValueKind.String
            || !DateTimeOffset.TryParse(
                element.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed))
        {
            return false;
        }

        value = parsed.UtcDateTime;
        return true;
    }
}
