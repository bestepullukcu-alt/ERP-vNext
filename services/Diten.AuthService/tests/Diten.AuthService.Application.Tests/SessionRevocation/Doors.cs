using System.Net.Http.Json;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>The three doors that switch an account off (pack AC-2): the list's key, the edit form, the delete.</summary>
public enum Door
{
    List,
    Form,
    Delete
}

public static class Doors
{
    /// <summary>The reason a door's record and its ended keys carry (literal: a renamed constant must show).</summary>
    public static string Reason(Door door) => door == Door.Delete ? "deleted" : "deactivated";

    /// <summary>The door's success answer: the edit form returns the updated user (200), the other two 204.</summary>
    public static System.Net.HttpStatusCode Success(Door door) => door == Door.Form ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.NoContent;

    /// <summary>The existing user event the door writes on path b (literal).</summary>
    public static string UserEvent(Door door) => door switch
    {
        Door.List => "user_deactivated",
        Door.Form => "user_updated",
        _ => "user_deleted"
    };

    /// <summary>The account-store member the door's business write goes through (for fault injection).</summary>
    public static string BusinessWrite(Door door) =>
        door == Door.Delete ? "IUserRepository.SoftDeleteAsync" : "IUserRepository.TryWriteChangesAsync";

    public static Task<HttpResponseMessage> CloseAsync(HttpClient admin, Guid userId, Door door) => door switch
    {
        Door.List => admin.PostAsync($"api/users/{userId}/disable", null),
        Door.Form => admin.PutAsJsonAsync($"api/users/{userId}", new { firstName = "Sess", lastName = "Ion", isActive = false }),
        _ => admin.DeleteAsync($"api/users/{userId}")
    };

    /// <summary>The stored account as it is (raw document, so a soft-deleted one is seen too).</summary>
    public static async Task<(bool Active, bool Deleted)> StateAsync(SessionRevocationTestHost host, Guid userId)
    {
        var document = await host.Database.GetCollection<BsonDocument>("users")
            .Find(new BsonDocument("_id", new BsonBinaryData(userId, GuidRepresentation.Standard))).FirstAsync();
        return (document.GetValue("IsActive", true).ToBoolean(), document.GetValue("IsDeleted", false).ToBoolean());
    }

    /// <summary>The account as the door left it: switched off (list, form) or soft-deleted (delete).</summary>
    public static bool Closed((bool Active, bool Deleted) state, Door door) => door == Door.Delete ? state.Deleted : !state.Active;
}
