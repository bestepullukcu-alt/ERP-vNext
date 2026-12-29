using System.Security.Cryptography;
using System.Text;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>The encryption itself: the stored form, what a value is bound to, and what a digest is made of.</summary>
public sealed class EmployeeFieldProtectorTests
{
    private static readonly EmployeeSensitiveValues Values = new(new DateOnly(1990, 3, 12), "yapay@example.test", "+90 555 000 00 00");

    private readonly HcmTestKeys.FixedKeyRing _ring = HcmTestKeys.Ring("k1", "k1");
    private readonly EmployeeProtectedRecord _draft = EmployeeProtectedRecord.Draft(Guid.NewGuid(), Guid.NewGuid());
    private readonly EmployeeFieldProtector _protector;

    public EmployeeFieldProtectorTests() => _protector = new EmployeeFieldProtector(_ring);

    [Fact]
    public void Sealed_values_open_to_what_was_sealed()
        => Assert.Equal(Values, _protector.Open(_draft, _protector.Seal(_draft, Values)));

    [Fact]
    public void Empty_values_have_no_encrypted_text_and_no_digest()
    {
        Assert.Null(_protector.Seal(_draft, EmployeeSensitiveValues.Empty));

        var onlyPhone = _protector.Seal(_draft, new EmployeeSensitiveValues(null, null, "123"))!;
        Assert.NotNull(onlyPhone.MobilePhone);
        Assert.Null(onlyPhone.DateOfBirth);
        Assert.Null(onlyPhone.PersonalEmail);
        Assert.Null(onlyPhone.DateOfBirthDigest);
        Assert.Null(onlyPhone.PersonalEmailDigest);
    }

    /// <summary>The stored form and the authenticated text are a contract with every record already written, so they are pinned here.</summary>
    [Fact]
    public void Stored_form_is_format_byte_nonce_text_and_tag_with_the_documented_authenticated_text()
    {
        var stored = Convert.FromBase64String(_protector.Seal(_draft, Values)!.DateOfBirth!);

        Assert.Equal(1 + 12 + "1990-03-12".Length + 16, stored.Length);
        Assert.Equal(0x01, stored[0]);

        var plain = new byte[10];
        using var aes = new AesGcm(_ring.Keys.FindEncryptionKey("k1")!, 16);
        aes.Decrypt(
            stored.AsSpan(1, 12),
            stored.AsSpan(13, 10),
            stored.AsSpan(23, 16),
            plain,
            Encoding.UTF8.GetBytes($"hcm.employee.field|1|{_draft.TenantId:N}|EmployeeDraftSession|{_draft.RecordId:N}|DateOfBirth|k1"));
        Assert.Equal("1990-03-12", Encoding.UTF8.GetString(plain));
    }

    /// <summary>The date a draft keeps besides its own: bound to its own name, without a digest, and kept when it is the only value.</summary>
    [Fact]
    public void The_kept_date_of_birth_is_sealed_under_its_own_name_and_has_no_digest()
    {
        var kept = EmployeeSensitiveValues.Empty with { EnteredDateOfBirth = new DateOnly(1991, 2, 3) };
        var fields = _protector.Seal(_draft, kept)!;

        Assert.Equal(kept, _protector.Open(_draft, fields));
        Assert.Null(fields.DateOfBirth);
        Assert.Null(fields.DateOfBirthDigest);
        Assert.DoesNotContain("1991", System.Text.Json.JsonSerializer.Serialize(fields), StringComparison.Ordinal);

        (fields.DateOfBirth, fields.EnteredDateOfBirth) = (fields.EnteredDateOfBirth, null);
        AssertUnreadable(() => _protector.Open(_draft, fields));

        fields = _protector.Seal(_draft, kept)!;
        fields.EnteredDateOfBirth = "not ours";
        Assert.Equal("entered-dob", Assert.Throws<EmployeeProtectedFieldUnreadableException>(() => _protector.Open(_draft, fields)).Field);
    }

    [Fact]
    public void Same_value_is_never_stored_twice_the_same_way()
        => Assert.NotEqual(_protector.Seal(_draft, Values)!.DateOfBirth, _protector.Seal(_draft, Values)!.DateOfBirth);

    [Fact]
    public void A_value_moved_to_another_tenant_record_kind_or_field_does_not_open()
    {
        var fields = _protector.Seal(_draft, Values)!;

        AssertUnreadable(() => _protector.Open(_draft with { TenantId = Guid.NewGuid() }, fields));
        AssertUnreadable(() => _protector.Open(_draft with { RecordId = Guid.NewGuid() }, fields));
        AssertUnreadable(() => _protector.Open(_draft with { Kind = EmployeeProtectedRecord.EmployeeKind }, fields));

        (fields.PersonalEmail, fields.MobilePhone) = (fields.MobilePhone, fields.PersonalEmail);
        AssertUnreadable(() => _protector.Open(_draft, fields));
    }

    [Fact]
    public void A_history_value_moved_from_old_to_new_does_not_open()
    {
        var history = EmployeeProtectedRecord.History(_draft.TenantId, Guid.NewGuid());
        var old = _protector.SealHistoryValue(history, "PersonalEmail", EmployeeHistorySlot.Old, "yapay@example.test");

        Assert.Equal("yapay@example.test", _protector.OpenHistoryValue(history, "PersonalEmail", EmployeeHistorySlot.Old, "k1", old));
        AssertUnreadable(() => _protector.OpenHistoryValue(history, "PersonalEmail", EmployeeHistorySlot.New, "k1", old));
    }

    [Fact]
    public void A_changed_byte_an_unknown_version_and_a_text_that_is_not_ours_do_not_open()
    {
        var changed = _protector.Seal(_draft, Values)!;
        var bytes = Convert.FromBase64String(changed.MobilePhone!);
        bytes[15] ^= 1;
        changed.MobilePhone = Convert.ToBase64String(bytes);
        Assert.Equal(EmployeeProtectedFieldUnreadableException.AuthenticationFailed, AssertUnreadable(() => _protector.Open(_draft, changed)).ErrorKind);

        var unknown = _protector.Seal(_draft, Values)!;
        unknown.EncryptionKeyVersion = "k9";
        Assert.Equal(EmployeeProtectedFieldUnreadableException.UnknownKeyVersion, AssertUnreadable(() => _protector.Open(_draft, unknown)).ErrorKind);

        var unnamed = _protector.Seal(_draft, Values)!;
        unnamed.EncryptionKeyVersion = null;
        Assert.Equal(EmployeeProtectedFieldUnreadableException.UnknownKeyVersion, AssertUnreadable(() => _protector.Open(_draft, unnamed)).ErrorKind);

        var plain = _protector.Seal(_draft, Values)!;
        plain.PersonalEmail = "yapay@example.test";
        Assert.Equal(EmployeeProtectedFieldUnreadableException.MalformedValue, AssertUnreadable(() => _protector.Open(_draft, plain)).ErrorKind);
    }

    /// <summary>A digest without its text is a lost value. It is found before any value is opened, whatever the others hold.</summary>
    [Theory]
    [InlineData("DateOfBirth")]
    [InlineData("PersonalEmail")]
    public void A_text_that_is_gone_while_its_digest_is_there_does_not_open_as_empty(string lost)
    {
        var fields = _protector.Seal(_draft, Values)!;
        fields.DateOfBirth = lost == "DateOfBirth" ? null : "not ours";
        fields.PersonalEmail = lost == "PersonalEmail" ? null : "not ours";
        fields.MobilePhone = "not ours";

        var error = AssertUnreadable(() => _protector.Open(_draft, fields));

        Assert.Equal((lost, "k1", EmployeeProtectedFieldUnreadableException.MissingValue), (error.Field, error.KeyVersion, error.ErrorKind));
    }

    [Fact]
    public void A_field_without_text_and_digest_is_empty_and_an_empty_text_is_not()
    {
        var fields = _protector.Seal(_draft, Values)!;
        (fields.DateOfBirth, fields.DateOfBirthDigest, fields.PersonalEmail, fields.PersonalEmailDigest) = (null, null, null, null);
        Assert.Equal(new EmployeeSensitiveValues(null, null, Values.MobilePhone), _protector.Open(_draft, fields));

        // The phone has no digest, so nothing tells whether it was there.
        fields.MobilePhone = null;
        Assert.Equal(EmployeeSensitiveValues.Empty, _protector.Open(_draft, fields));

        fields = _protector.Seal(_draft, Values)!;
        fields.PersonalEmail = string.Empty;
        Assert.Equal(EmployeeProtectedFieldUnreadableException.MalformedValue, AssertUnreadable(() => _protector.Open(_draft, fields)).ErrorKind);
    }

    /// <summary>The same value gives the same digest in one tenant only, and the digest key makes it, not the encryption key.</summary>
    [Fact]
    public void Digest_is_the_documented_text_under_the_digest_key()
    {
        var fields = _protector.Seal(_draft, Values with { PersonalEmail = " Ali@X.com " })!;
        var text = Encoding.UTF8.GetBytes($"hcm.employee.match|1|{_draft.TenantId:N}|email|ali@x.com");

        Assert.Equal(Convert.ToBase64String(HMACSHA256.HashData(_ring.Keys.FindDigestKey("k1")!, text)), fields.PersonalEmailDigest);
        Assert.NotEqual(Convert.ToBase64String(HMACSHA256.HashData(_ring.Keys.FindEncryptionKey("k1")!, text)), fields.PersonalEmailDigest);
        Assert.Equal([fields.PersonalEmailDigest!], _protector.MatchDigests(_draft.TenantId, EmployeeMatchKind.Email, "ali@x.com"));
        Assert.NotEqual([fields.PersonalEmailDigest!], _protector.MatchDigests(Guid.NewGuid(), EmployeeMatchKind.Email, "ali@x.com"));
        Assert.Equal([fields.DateOfBirthDigest!], _protector.MatchDigests(_draft.TenantId, EmployeeMatchKind.DateOfBirth, "1990-03-12"));
    }

    [Theory]
    [InlineData("", "k1", "holds no key")]
    [InlineData("K1", "K1", "lower-case letters and digits")]
    [InlineData("k1", null, "CurrentEncryptionKeyVersion' is missing")]
    [InlineData("k1", "k2", "CurrentEncryptionKeyVersion' names a version")]
    public void Settings_that_are_not_usable_are_refused_with_the_name_of_the_setting(string version, string? current, string reason)
    {
        var encryption = version.Length == 0 ? [] : new Dictionary<string, string> { [version] = HcmTestKeys.Random() };
        var refusal = Assert.Throws<HcmStartupException>(() => EmployeeProtectionKeys.Create(
            encryption, current, new Dictionary<string, string> { ["k1"] = HcmTestKeys.Random() }, "k1"));

        Assert.Contains("Hcm:EmployeeProtection:", refusal.Message, StringComparison.Ordinal);
        Assert.Contains(reason, refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_key_of_another_length_and_a_key_used_twice_are_refused_without_the_value()
    {
        var key = HcmTestKeys.Random();
        var shortKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(31));

        var length = Assert.Throws<HcmStartupException>(() => EmployeeProtectionKeys.Create(
            new Dictionary<string, string> { ["k1"] = shortKey }, "k1", new Dictionary<string, string> { ["k1"] = key }, "k1"));
        var shared = Assert.Throws<HcmStartupException>(() => EmployeeProtectionKeys.Create(
            new Dictionary<string, string> { ["k1"] = key }, "k1", new Dictionary<string, string> { ["k1"] = key }, "k1"));

        Assert.Contains("EncryptionKeys:k1", length.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(shortKey, length.Message, StringComparison.Ordinal);
        Assert.Contains("DigestKeys:k1", shared.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(key, shared.Message, StringComparison.Ordinal);
    }

    private static EmployeeProtectedFieldUnreadableException AssertUnreadable(Action open)
        => Assert.Throws<EmployeeProtectedFieldUnreadableException>(open);
}
