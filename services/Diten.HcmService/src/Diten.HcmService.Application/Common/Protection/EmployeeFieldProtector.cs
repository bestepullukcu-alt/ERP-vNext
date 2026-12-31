using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Application.Common.Protection;

/// <summary>
/// AES-256-GCM with a new random nonce for every value; stored as base64 of the format byte, the nonce, the encrypted text and
/// the tag. The digests are HMAC-SHA256 under their own key.
/// </summary>
public sealed class EmployeeFieldProtector(IEmployeeProtectionKeyRing keyRing) : IEmployeeFieldProtector
{
    private const byte FormatByte = 0x01;
    private const int NonceLength = 12;
    private const int TagLength = 16;
    private const string DateFormat = "yyyy-MM-dd";

    private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    public string CurrentEncryptionKeyVersion => keyRing.Keys.CurrentEncryptionKeyVersion;

    public EmployeeProtectedFields? Seal(EmployeeProtectedRecord record, EmployeeSensitiveValues values)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(values);

        var dateOfBirth = values.DateOfBirth?.ToString(DateFormat, CultureInfo.InvariantCulture);
        var enteredDateOfBirth = values.EnteredDateOfBirth?.ToString(DateFormat, CultureInfo.InvariantCulture);
        var personalEmail = NullIfEmpty(values.PersonalEmail);
        var mobilePhone = NullIfEmpty(values.MobilePhone);
        if (dateOfBirth is null && personalEmail is null && mobilePhone is null && enteredDateOfBirth is null)
        {
            return null;
        }

        var keys = keyRing.Keys;
        return new EmployeeProtectedFields
        {
            DateOfBirth = SealField(record, EmployeeSensitiveFieldNames.DateOfBirth, dateOfBirth),
            PersonalEmail = SealField(record, EmployeeSensitiveFieldNames.PersonalEmail, personalEmail),
            MobilePhone = SealField(record, EmployeeSensitiveFieldNames.MobilePhone, mobilePhone),
            EnteredDateOfBirth = SealField(record, EmployeeSensitiveFieldNames.EnteredDateOfBirth, enteredDateOfBirth),
            DateOfBirthDigest = dateOfBirth is null
                ? null
                : Digest(record.TenantId, EmployeeMatchKind.DateOfBirth, dateOfBirth, keys.CurrentDigestKeyVersion),
            PersonalEmailDigest = personalEmail is null
                ? null
                : Digest(record.TenantId, EmployeeMatchKind.Email, personalEmail, keys.CurrentDigestKeyVersion),
            EncryptionKeyVersion = keys.CurrentEncryptionKeyVersion,
            DigestKeyVersion = keys.CurrentDigestKeyVersion
        };
    }

    public EmployeeSensitiveValues Open(EmployeeProtectedRecord record, EmployeeProtectedFields? fields)
    {
        ArgumentNullException.ThrowIfNull(record);
        if (fields is null)
        {
            return EmployeeSensitiveValues.Empty;
        }

        var version = fields.EncryptionKeyVersion;
        // Before any value is opened: a loss is told whatever the other values hold.
        RefuseIfLost(record, EmployeeSensitiveFieldNames.DateOfBirth, version, fields.DateOfBirth, fields.DateOfBirthDigest);
        RefuseIfLost(record, EmployeeSensitiveFieldNames.PersonalEmail, version, fields.PersonalEmail, fields.PersonalEmailDigest);
        return new EmployeeSensitiveValues(
            OpenDate(record, EmployeeSensitiveFieldNames.DateOfBirth, version, fields.DateOfBirth),
            OpenField(record, EmployeeSensitiveFieldNames.PersonalEmail, version, fields.PersonalEmail),
            OpenField(record, EmployeeSensitiveFieldNames.MobilePhone, version, fields.MobilePhone))
        {
            EnteredDateOfBirth = OpenDate(record, EmployeeSensitiveFieldNames.EnteredDateOfBirth, version, fields.EnteredDateOfBirth)
        };
    }

    public string SealHistoryValue(EmployeeProtectedRecord history, string field, EmployeeHistorySlot slot, string value)
    {
        ArgumentNullException.ThrowIfNull(history);
        ArgumentException.ThrowIfNullOrEmpty(value);
        return Encrypt(history, HistoryField(field, slot), value);
    }

    public string OpenHistoryValue(EmployeeProtectedRecord history, string field, EmployeeHistorySlot slot, string? keyVersion, string sealedValue)
    {
        ArgumentNullException.ThrowIfNull(history);
        return Decrypt(history, HistoryField(field, slot), keyVersion, sealedValue);
    }

    public IReadOnlyList<string> MatchDigests(Guid tenantId, EmployeeMatchKind kind, string value)
        => keyRing.Keys.DigestKeyVersions
            .Select(version => Digest(tenantId, kind, value, version))
            .ToArray();

    /// <summary>A digest is only written together with its text. The phone has none, so a lost phone cannot be told from an empty one.</summary>
    private static void RefuseIfLost(EmployeeProtectedRecord record, string field, string? keyVersion, string? sealedValue, string? digest)
    {
        if (sealedValue is null && digest is not null)
        {
            throw Unreadable(record, field, keyVersion, EmployeeProtectedFieldUnreadableException.MissingValue);
        }
    }

    private string? SealField(EmployeeProtectedRecord record, string field, string? value)
        => value is null ? null : Encrypt(record, field, value);

    private string? OpenField(EmployeeProtectedRecord record, string field, string? keyVersion, string? sealedValue)
        => sealedValue is null ? null : Decrypt(record, field, keyVersion, sealedValue);

    private string Encrypt(EmployeeProtectedRecord record, string field, string value)
    {
        var version = keyRing.Keys.CurrentEncryptionKeyVersion;
        var key = keyRing.Keys.FindEncryptionKey(version)!;
        var plain = StrictUtf8.GetBytes(value);
        var result = new byte[1 + NonceLength + plain.Length + TagLength];
        result[0] = FormatByte;
        var nonce = result.AsSpan(1, NonceLength);
        RandomNumberGenerator.Fill(nonce);

        using var aes = new AesGcm(key, TagLength);
        aes.Encrypt(
            nonce,
            plain,
            result.AsSpan(1 + NonceLength, plain.Length),
            result.AsSpan(1 + NonceLength + plain.Length, TagLength),
            AuthenticatedData(record, field, version));
        CryptographicOperations.ZeroMemory(plain);
        return Convert.ToBase64String(result);
    }

    private string Decrypt(EmployeeProtectedRecord record, string field, string? keyVersion, string sealedValue)
    {
        if (UnreadableStoredText.IsMarker(keyVersion))
        {
            throw Unreadable(record, field, null, EmployeeProtectedFieldUnreadableException.MalformedValue);
        }

        var key = keyRing.Keys.FindEncryptionKey(keyVersion)
            ?? throw Unreadable(record, field, keyVersion, EmployeeProtectedFieldUnreadableException.UnknownKeyVersion);

        var buffer = new byte[sealedValue.Length];
        if (!Convert.TryFromBase64String(sealedValue, buffer, out var length)
            || length < 1 + NonceLength + TagLength
            || buffer[0] != FormatByte)
        {
            throw Unreadable(record, field, keyVersion, EmployeeProtectedFieldUnreadableException.MalformedValue);
        }

        var stored = buffer.AsSpan(0, length);
        var plain = new byte[length - 1 - NonceLength - TagLength];
        try
        {
            using var aes = new AesGcm(key, TagLength);
            aes.Decrypt(
                stored.Slice(1, NonceLength),
                stored.Slice(1 + NonceLength, plain.Length),
                stored[^TagLength..],
                plain,
                AuthenticatedData(record, field, keyVersion));
            return StrictUtf8.GetString(plain);
        }
        catch (CryptographicException)
        {
            throw Unreadable(record, field, keyVersion, EmployeeProtectedFieldUnreadableException.AuthenticationFailed);
        }
        catch (DecoderFallbackException)
        {
            throw Unreadable(record, field, keyVersion, EmployeeProtectedFieldUnreadableException.MalformedValue);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(plain);
        }
    }

    private string Digest(Guid tenantId, EmployeeMatchKind kind, string value, string keyVersion)
    {
        var (name, normalized) = kind switch
        {
            EmployeeMatchKind.DateOfBirth => ("dob", value),
            EmployeeMatchKind.Email => ("email", value.Trim().Normalize(NormalizationForm.FormC).ToLowerInvariant()),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        var key = keyRing.Keys.FindDigestKey(keyVersion)!;
        var text = $"hcm.employee.match|1|{tenantId:N}|{name}|{normalized}";
        return Convert.ToBase64String(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(text)));
    }

    private static byte[] AuthenticatedData(EmployeeProtectedRecord record, string field, string? keyVersion)
        => Encoding.UTF8.GetBytes($"hcm.employee.field|1|{record.TenantId:N}|{record.Kind}|{record.RecordId:N}|{field}|{keyVersion}");

    private static string HistoryField(string field, EmployeeHistorySlot slot)
        => slot switch
        {
            EmployeeHistorySlot.Old => $"{field}|old",
            EmployeeHistorySlot.New => $"{field}|new",
            _ => throw new ArgumentOutOfRangeException(nameof(slot))
        };

    private DateOnly? OpenDate(EmployeeProtectedRecord record, string field, string? keyVersion, string? sealedValue)
        => OpenField(record, field, keyVersion, sealedValue) is not { } value
            ? null
            : DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : throw Unreadable(record, field, keyVersion, EmployeeProtectedFieldUnreadableException.MalformedValue);

    private static EmployeeProtectedFieldUnreadableException Unreadable(EmployeeProtectedRecord record, string field, string? keyVersion, string errorKind)
        => new(record, field, keyVersion, errorKind);

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;
}
