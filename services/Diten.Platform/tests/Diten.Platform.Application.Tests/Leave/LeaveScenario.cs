using System.Net;
using Diten.Platform.Application.Features.Leave;
using Diten.Platform.Application.Tests.TimeEntry;
using Diten.Platform.Domain.Entities.Leave;
using Diten.Platform.Domain.Enums.Leave;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>
/// What every MOD-0280-FU02 HTTP test starts from: fresh ids for two tenants, an HR user and an employee, so tests share
/// one server and never see each other's rows. Rows a test needs "as found" are written straight into the collection.
/// </summary>
public abstract class LeaveScenario : IDisposable
{
    protected const string TypesPath = "/api/v1/leave/types";

    protected readonly LeaveMongoFixture Fixture;
    protected readonly LeaveHost Host;
    protected readonly Guid Tenant = Guid.NewGuid();
    protected readonly Guid OtherTenant = Guid.NewGuid();
    protected readonly Guid Hr = Guid.NewGuid();

    protected LeaveScenario(LeaveMongoFixture fixture, bool realAudit = false)
    {
        Fixture = fixture;
        Host = new LeaveHost(fixture.DbContext, realAudit);
    }

    /// <summary>The four write commands, for the rules that hold for every one of them.</summary>
    public static TheoryData<string> WriteCommands => new() { "create", "update", "activate", "deactivate" };

    protected IMongoCollection<LeaveType> Stored => Fixture.Database.GetCollection<LeaveType>(PlatformCollections.LeaveTypes);

    public void Dispose()
    {
        Host.Dispose();
        GC.SuppressFinalize(this);
    }

    protected string HrToken(Guid? tenant = null)
        => Host.Token(Hr, tenant ?? Tenant, LeavePermissions.TypesRead, LeavePermissions.TypesManage);

    /// <summary>What an employee who may ask for leave holds: no HR key.</summary>
    protected string EmployeeToken() => Host.Token(Guid.NewGuid(), Tenant, LeavePermissions.TypesRead, "leave.requests.create");

    /// <summary>A valid create body; a test changes the one field it is about.</summary>
    protected static Dictionary<string, object?> CreateBody(string code, params (string Field, object? Value)[] changes)
        => Changed(new Dictionary<string, object?>
        {
            ["code"] = code,
            ["labelText"] = "Label",
            ["category"] = "annual",
            ["unit"] = "day",
            ["reducesBalance"] = true
        }, changes);

    /// <summary>A valid update body for a type seeded by <see cref="SeedAsync"/>.</summary>
    protected static Dictionary<string, object?> UpdateBody(params (string Field, object? Value)[] changes)
        => Changed(new Dictionary<string, object?>
        {
            ["expectedVersion"] = 1,
            ["labelText"] = "New label",
            ["category"] = "annual",
            ["unit"] = "day",
            ["reducesBalance"] = true
        }, changes);

    protected static Dictionary<string, object?> Without(Dictionary<string, object?> body, string field)
    {
        body.Remove(field);
        return body;
    }

    protected async Task<LeaveType> SeedAsync(
        string code, Guid? tenant = null, bool active = true, LeaveCategory category = LeaveCategory.Annual,
        decimal? maxDays = null, decimal? carryOver = null)
    {
        var type = LeaveType.Create(
            Guid.NewGuid(), tenant ?? Tenant, code, "Label", category, reducesBalance: category != LeaveCategory.Unpaid,
            requiresApproval: true, maxDays, carryOver, "seed");
        type.IsActive = active;
        await Stored.InsertOneAsync(type);
        return type;
    }

    protected Task<LeaveType> ReadAsync(Guid id) => Stored.Find(x => x.Id == id).SingleAsync();

    protected Task<List<LeaveType>> RowsAsync(Guid? tenant = null)
    {
        var id = tenant ?? Tenant;
        return Stored.Find(x => x.TenantId == id).ToListAsync();
    }

    /// <summary>Seeds what <paramref name="command"/> needs and returns the call that runs it.</summary>
    protected async Task<Func<Task<ApiResult>>> PrepareAsync(string command)
    {
        if (command == "create")
        {
            return () => Host.PostAsync(TypesPath, HrToken(), CreateBody("CREATED"));
        }

        var type = await SeedAsync("SEEDED", active: command != "activate");
        return command == "update"
            ? () => Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody())
            : () => Host.PostAsync($"{TypesPath}/{type.Id}/{command}", HrToken(), new { expectedVersion = 1 });
    }

    /// <summary>Whether the tenant's rows show the effect of the call <see cref="PrepareAsync"/> returned.</summary>
    protected async Task<bool> WasWrittenAsync(string command)
    {
        var rows = await RowsAsync();
        if (command == "create")
        {
            return rows.Count == 1;
        }

        var type = Assert.Single(rows);
        var changed = command == "update" ? type.LabelText == "New label" : type.IsActive == (command == "activate");
        Assert.Equal(changed ? 2 : 1, type.Version); // the version moves with the change, never alone
        return changed;
    }

    protected static void AssertRefused(ApiResult answer, HttpStatusCode status, string reasonCode)
        => Assert.True(answer.Status == status && answer.ReasonCode == reasonCode, $"Expected {(int)status} {reasonCode}, got {answer}");

    private static Dictionary<string, object?> Changed(
        Dictionary<string, object?> body, (string Field, object? Value)[] changes)
    {
        foreach (var (field, value) in changes)
        {
            body[field] = value;
        }

        return body;
    }
}
