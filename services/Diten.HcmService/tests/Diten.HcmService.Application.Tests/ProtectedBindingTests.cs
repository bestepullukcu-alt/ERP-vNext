using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>AC-85 — an encrypted value that was moved or changed in the database stops the request instead of being shown as empty.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class ProtectedBindingTests(HcmReplicaSetFixture mongo)
{
    private const string Email = "yapay@example.test";

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();

    public static TheoryData<string> Tampers => new() { "record", "tenant", "field", "version", "no-version", "byte" };

    [Theory]
    [MemberData(nameof(Tampers))]
    public async Task A_moved_or_changed_value_is_500_and_nothing_is_returned_or_written(string tamper)
    {
        // One database for each case: a record left with an unknown key version would stop the next start.
        var database = $"hcm_protected_binding_{tamper.Replace('-', '_')}";
        await using var service = new HcmApiFactory(mongo.ConnectionString, database);
        var drafts = mongo.Client.GetDatabase(database).GetCollection<BsonDocument>(HcmCollections.DraftSessions);
        Task<BsonDocument> StoredAsync(Guid draft) => drafts.Find(new BsonDocument("_id", draft.ToString("D"))).SingleAsync();

        var id = await SaveAsync(service, "a");
        var own = await StoredAsync(id);
        var update = new BsonDocument();
        switch (tamper)
        {
            case "record":
                update["Protected.PersonalEmail"] = (await StoredAsync(await SaveAsync(service, "b")))["Protected"]["PersonalEmail"];
                break;
            case "tenant":
                // The whole record of another tenant under this one's id would differ in the id too; here only the tenant changes.
                update["TenantId"] = Guid.NewGuid().ToString("D");
                break;
            case "field":
                update["Protected.PersonalEmail"] = own["Protected"]["MobilePhone"];
                break;
            case "version":
                update["Protected.EncryptionKeyVersion"] = "k9";
                break;
            case "no-version":
                update["Protected.EncryptionKeyVersion"] = BsonNull.Value;
                break;
            case "byte":
                var bytes = Convert.FromBase64String(own["Protected"]["PersonalEmail"].AsString);
                bytes[20] ^= 1;
                update["Protected.PersonalEmail"] = Convert.ToBase64String(bytes);
                break;
        }

        await drafts.UpdateOneAsync(new BsonDocument("_id", id.ToString("D")), new BsonDocument("$set", update));
        var tampered = await StoredAsync(id);
        var caller = Caller(service, Guid.Parse(tampered["TenantId"].AsString));

        var read = await caller.GetAsync(HcmDrafts.PathOf(id));
        var edit = await caller.PatchAsync(id, "\"2\"", new { idempotencyKey = "e", legalFirstName = "Yapay" });

        foreach (var answer in new[] { read, edit })
        {
            Assert.True(answer.Status == HttpStatusCode.InternalServerError, answer.Body);
            Assert.Equal(["HCM_PROTECTED_FIELD_UNREADABLE"], answer.Errors);
            Assert.Equal(["eTag", "requestStatus"], answer.Data.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal));
            Assert.Equal("Draft", answer.Data.GetProperty("requestStatus").GetString());
            Assert.Equal("\"2\"", answer.Data.GetProperty("eTag").GetString());
            Assert.DoesNotContain(Email, answer.Body, StringComparison.Ordinal);
        }

        Assert.Equal(tampered, await StoredAsync(id));
        var log = service.Logs.Entries.First(entry => entry.Message.Contains("A protected field cannot be read", StringComparison.Ordinal));
        Assert.Contains(id.ToString("D"), log.Message, StringComparison.Ordinal);
        Assert.Contains("Field=", log.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(Email, service.Logs.Text, StringComparison.Ordinal);
        foreach (var (setting, value) in HcmTestKeys.OfThisRun.Where(setting => setting.Key.EndsWith(":k1", StringComparison.Ordinal)))
        {
            Assert.False(service.Logs.Text.Contains(value!, StringComparison.Ordinal), $"the log holds {setting}");
        }
    }

    private HcmCaller Caller(HcmApiFactory service, Guid tenant) => service.Caller(tenant, _user, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);

    private async Task<Guid> SaveAsync(HcmApiFactory service, string key)
    {
        var caller = Caller(service, _tenant);
        var (id, etag) = await caller.OpenAsync(key);
        var saved = await caller.PatchAsync(id, etag, new { idempotencyKey = "s", dateOfBirth = "1990-03-12", personalEmail = Email, mobilePhone = "+90 555 000 00 00" });
        Assert.True(saved.Status == HttpStatusCode.OK, saved.Body);
        return id;
    }
}
