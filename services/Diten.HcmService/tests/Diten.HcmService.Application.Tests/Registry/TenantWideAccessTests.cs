using System.Net;
using Diten.HcmService.Api.Controllers.Hcm;
using Diten.HcmService.Api.Security;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-11 — every read needs tenant-wide access next to its own permission.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class TenantWideAccessTests(HcmReplicaSetFixture mongo)
{
    [Fact]
    public async Task Without_tenant_wide_access_the_list_is_empty_and_a_record_is_not_found()
    {
        await using var world = new RegistryWorld(mongo, "hcm_wide");
        var (first, _) = await world.AddEmployeeAsync("E-1", "Yapay", "Bir", unit: Guid.NewGuid());
        var (second, _) = await world.AddEmployeeAsync("E-2", "Yapay", "İki", unit: Guid.NewGuid());
        var draft = await world.AddDraftAsync("Yapay", "Taslak");

        var narrow = world.Caller(Search, View, History, Sensitive);
        var empty = await narrow.GetAsync(Employees);
        Assert.Equal(HttpStatusCode.OK, empty.Status);
        Assert.Equal(0, empty.Data.GetProperty("total").GetInt64());
        Assert.Equal(0, empty.Data.GetProperty("items").GetArrayLength());

        var nothing = await narrow.GetAsync($"{Employees}/{Guid.NewGuid():D}");
        foreach (var address in new[]
                 {
                     $"{Employees}/{first.Id:D}", $"{Employees}/{second.Id:D}", $"{Employees}/{first.Id:D}/history",
                     $"{Employees}/drafts/{draft.Id:D}/summary", $"{Employees}/drafts/{draft.Id:D}/history"
                 })
        {
            var refused = await narrow.GetAsync(address);
            Assert.True(refused.Status == HttpStatusCode.NotFound, $"{address}: {refused.Status}");
        }

        // The answer is the one for a record that does not exist.
        Assert.Equal(nothing.Body, (await narrow.GetAsync($"{Employees}/{first.Id:D}")).Body);
        var missingDraft = await world.Caller().GetAsync($"{Employees}/drafts/{Guid.NewGuid():D}/summary");
        Assert.Equal(missingDraft.Body, (await narrow.GetAsync($"{Employees}/drafts/{draft.Id:D}/summary")).Body);

        // A request that cannot be read says nothing more: access is asked before the request is read.
        Assert.Equal(HttpStatusCode.OK, (await narrow.GetAsync($"{Employees}?length=5000&orderBy=nothing")).Status);
        Assert.Equal(HttpStatusCode.NotFound, (await narrow.GetAsync($"{Employees}/{first.Id:D}/history?start=abc")).Status);

        var wide = world.Caller();
        Assert.Equal(3, (await wide.GetAsync(Employees)).Data.GetProperty("total").GetInt64());
        Assert.Equal(HttpStatusCode.OK, (await wide.GetAsync($"{Employees}/{first.Id:D}")).Status);
        Assert.Equal(HttpStatusCode.OK, (await wide.GetAsync($"{Employees}/{second.Id:D}")).Status);
    }

    [Fact]
    public async Task Without_the_permission_of_the_function_the_answer_is_403_even_with_tenant_wide_access()
    {
        await using var world = new RegistryWorld(mongo, "hcm_wide_function");
        var (employee, _) = await world.AddEmployeeAsync("E-1", "Yapay", "Bir");
        var draft = await world.AddDraftAsync("Yapay", "Taslak");
        var wideOnly = world.Caller(Wide);

        foreach (var address in new[]
                 {
                     Employees, $"{Employees}/{employee.Id:D}", $"{Employees}/{employee.Id:D}/history",
                     $"{Employees}/drafts/{draft.Id:D}/summary", $"{Employees}/drafts/{draft.Id:D}/history"
                 })
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await wideOnly.GetAsync(address)).Status);
        }
    }

    [Fact]
    public void Only_the_four_draft_actions_of_the_owner_do_not_ask_for_it()
        => Assert.Equal(
            [
                (nameof(EmployeeDraftsController), "Create"),
                (nameof(EmployeeDraftsController), "Get"),
                (nameof(EmployeeDraftsController), "Patch"),
                (nameof(EmployeeDraftsController), "Submit")
            ],
            TenantWideAccessFilter.Exempt.Select(item => (item.Controller.Name, item.Action)).OrderBy(item => item.Action, StringComparer.Ordinal));
}
