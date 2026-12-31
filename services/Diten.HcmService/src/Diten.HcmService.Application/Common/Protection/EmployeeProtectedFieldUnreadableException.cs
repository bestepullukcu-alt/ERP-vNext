using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Application.Common.Protection;

/// <summary>An encrypted value does not open. It carries where, under which key version and why, never the value.</summary>
public sealed class EmployeeProtectedFieldUnreadableException(
    EmployeeProtectedRecord record,
    string field,
    string? keyVersion,
    string errorKind)
    : Exception("A protected employee field cannot be read.")
{
    public const string Code = "HCM_PROTECTED_FIELD_UNREADABLE";
    public const string UnknownKeyVersion = "UnknownKeyVersion";
    public const string MalformedValue = "MalformedValue";

    /// <summary>The digest says that there was a value, but its encrypted text is gone.</summary>
    public const string MissingValue = "MissingValue";
    public const string AuthenticationFailed = "AuthenticationFailed";

    public string RecordKind { get; } = record.Kind;

    public Guid RecordId { get; } = record.RecordId;

    public string Field { get; } = field;

    /// <summary>Nothing when the record names none.</summary>
    public string? KeyVersion { get; } = keyVersion;

    public string ErrorKind { get; } = errorKind;

    /// <summary>The state of the request the value belongs to: the caller may still cancel or withdraw it.</summary>
    public EmployeeDraftRequestStatus? RequestStatus { get; init; }

    public string? ETag { get; init; }

    /// <summary>True when the value belongs to a request, whose state and version may then be told.</summary>
    public bool IsForRequest => RequestStatus is not null;

    /// <summary>The same error, with what the owner of the request may know about it.</summary>
    public EmployeeProtectedFieldUnreadableException ForRequest(EmployeeDraftSession draftSession)
    {
        ArgumentNullException.ThrowIfNull(draftSession);
        return new EmployeeProtectedFieldUnreadableException(new EmployeeProtectedRecord(draftSession.TenantId, RecordKind, RecordId), Field, KeyVersion, ErrorKind)
        {
            RequestStatus = draftSession.RequestStatus,
            ETag = draftSession.ETag
        };
    }
}
