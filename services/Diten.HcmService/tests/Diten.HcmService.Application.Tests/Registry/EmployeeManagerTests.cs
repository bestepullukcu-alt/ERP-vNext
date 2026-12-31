using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-16 — a manager who could not be worked out is not the same as having no manager.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class EmployeeManagerTests(HcmReplicaSetFixture mongo)
{
    [Fact]
    public async Task A_position_the_directory_does_not_hold_makes_the_manager_unread_and_not_none()
    {
        await using var world = new RegistryWorld(mongo, "hcm_manager_missing");
        var (top, underTop) = (Guid.NewGuid(), Guid.NewGuid());
        var (missing, underMissing) = (Guid.NewGuid(), Guid.NewGuid());
        var (missingHeld, underMissingHeld) = (Guid.NewGuid(), Guid.NewGuid());
        var (held, underHeld) = (Guid.NewGuid(), Guid.NewGuid());
        var unknown = Guid.NewGuid();
        world.Upstream.Returns(FakeUpstream.Positions, new[]
        {
            Position(top, "Genel Müdür"),
            Position(underTop, "Uzman", top),
            Position(underMissing, "Uzman", missing),
            Position(underMissingHeld, "Uzman", missingHeld),
            Position(held, "Müdür", missing),
            Position(underHeld, "Uzman", held)
        });
        await world.AddEmployeeAsync("E-91", "Dizinsiz", "Yönetici", position: missingHeld);
        await world.AddEmployeeAsync("E-92", "Yakın", "Yönetici", position: held);

        var cases = new (string Number, Guid Position, string State, string? Name)[]
        {
            // No position was chosen.
            ("E-1", Guid.Empty, "none", null),
            // The position itself is not in the directory.
            ("E-2", unknown, "unavailable", null),
            // The one above is not in the directory and nobody holds it.
            ("E-3", underMissing, "unavailable", null),
            // The one above is not in the directory, but its holder is known.
            ("E-4", underMissingHeld, "ok", "Dizinsiz Yönetici"),
            // The chain really ends, and its last position is empty.
            ("E-5", underTop, "none", null),
            // Somebody is found before the missing one.
            ("E-6", underHeld, "ok", "Yakın Yönetici")
        };
        var ids = new Dictionary<string, Guid>();
        foreach (var item in cases)
        {
            var (employee, _) = await world.AddEmployeeAsync(item.Number, "Yapay", "Çalışan", position: item.Position);
            ids[item.Number] = employee.Id;
        }

        var caller = world.Caller();
        var list = await caller.GetAsync($"{Employees}?length=100");
        var rows = list.Data.GetProperty("items").EnumerateArray()
            .ToDictionary(row => row.GetProperty("employeeNumber").GetString()!, row => Manager(row));
        foreach (var item in cases)
        {
            var profile = await caller.GetAsync($"{Employees}/{ids[item.Number]:D}");
            Assert.Equal((item.Number, item.State, item.Name), (item.Number, rows[item.Number].State, rows[item.Number].Name));
            Assert.Equal((item.Number, item.State, item.Name), (item.Number, Manager(profile.Data).State, Manager(profile.Data).Name));
        }
    }

    [Fact]
    public async Task A_request_says_the_same_in_its_form_and_in_its_summary()
    {
        await using var world = new RegistryWorld(mongo, "hcm_manager_missing_draft");
        var (top, underTop, underMissing) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        world.Upstream.Returns(FakeUpstream.Positions, new[]
        {
            Position(top, "Genel Müdür"),
            Position(underTop, "Uzman", top),
            Position(underMissing, "Uzman", Guid.NewGuid())
        });

        foreach (var (position, state) in new (Guid?, string)[]
                 {
                     (null, "none"), (Guid.NewGuid(), "unavailable"), (underMissing, "unavailable"), (underTop, "none")
                 })
        {
            var draft = await world.AddDraftAsync("Yapay", "Taslak", position: position);
            foreach (var address in new[] { "options", "summary" })
            {
                var answer = await world.Caller([.. Everything, HcmDrafts.DraftPermission]).GetAsync($"{Employees}/drafts/{draft.Id:D}/{address}");
                Assert.Equal((address, position, state), (address, position, Manager(answer.Data).State));
            }
        }
    }

    private static (string State, string? Name) Manager(JsonElement source)
    {
        var manager = source.GetProperty("manager");
        return (manager.GetProperty("state").GetString()!, manager.TryGetProperty("name", out var name) ? name.GetString() : null);
    }
}
