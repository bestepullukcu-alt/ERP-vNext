using System.Net;
using System.Text;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Infrastructure;
using Diten.HcmService.Persistence;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-12 and AC-16 — stored text, deleted records, the order and the indexes of the list, and what surrounds it.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class EmployeeRegistryRulesTests(HcmReplicaSetFixture mongo)
{
    [Fact]
    public async Task A_control_character_in_any_text_of_a_draft_or_a_search_is_400()
    {
        await using var world = new RegistryWorld(mongo, "hcm_control");
        var owner = world.Service.Caller(world.Tenant, world.User, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        foreach (var body in new object[]
                 {
                     new { idempotencyKey = "a\u0000b" },
                     new { idempotencyKey = "c", sourceContext = "a\u0001b" },
                     new { idempotencyKey = "d", clientReference = "a\tb" }
                 })
        {
            var created = await owner.SendAsync(HttpMethod.Post, HcmDrafts.Path, body);
            Assert.True(created.Status == HttpStatusCode.BadRequest, created.Body);
        }

        var (id, etag) = await owner.OpenAsync();
        const string Marked = "\u0000hcm-not-text:!!!";
        foreach (var body in new object[]
                 {
                     new { idempotencyKey = "p\u0000" },
                     new { idempotencyKey = "p1", legalFirstName = Marked },
                     new { idempotencyKey = "p2", legalMiddleName = "a\u0007b" },
                     new { idempotencyKey = "p3", legalLastName = "a\nb" },
                     new { idempotencyKey = "p4", workEmail = "a\u0000@example.test" },
                     new { idempotencyKey = "p5", personalEmail = "a\u0000@example.test" },
                     new { idempotencyKey = "p6", mobilePhone = "5\t5" }
                 })
        {
            var patched = await owner.PatchAsync(id, etag, body);
            Assert.True(patched.Status == HttpStatusCode.BadRequest, patched.Body);
        }

        foreach (var search in new[] { "%00", "a%00b", "%01", "a%09b" })
        {
            var answer = await world.Caller().GetAsync($"{Employees}?search={search}");
            Assert.True(answer.Status == HttpStatusCode.BadRequest, $"{search}: {answer.Status} {answer.Body}");
        }
    }

    /// <summary>A text that only looks like the marker of a damaged value stays the text it is, when read and when written again.</summary>
    [Fact]
    public async Task A_stored_text_that_looks_like_the_marker_is_read_and_written_as_text()
    {
        await using var world = new RegistryWorld(mongo, "hcm_marker");
        var owner = world.Service.Caller(world.Tenant, world.User, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, etag) = await owner.OpenAsync();
        const string Marked = "\u0000hcm-not-text:!!!bozuk-base64";
        await world.SetRawAsync(HcmCollections.DraftSessions, id, "LegalFirstName", Marked);

        var patched = await owner.PatchAsync(id, etag, new { idempotencyKey = "p", legalFirstName = "Yeni" });
        Assert.True(patched.Status == HttpStatusCode.OK, patched.Body);

        var history = await world.Caller().GetAsync($"{Employees}/drafts/{id:D}/history");
        Assert.True(history.Status == HttpStatusCode.OK, history.Body);
        var change = history.Data.GetProperty("items").EnumerateArray()
            .SelectMany(item => item.GetProperty("changes").EnumerateArray())
            .Single(item => item.GetProperty("field").GetString() == "LegalFirstName");
        Assert.Equal(Marked, change.GetProperty("oldValue").GetString());
    }

    [Fact]
    public async Task Deleted_employees_employments_and_requests_are_not_listed_or_counted()
    {
        await using var world = new RegistryWorld(mongo, "hcm_deleted");
        await world.AddEmployeeAsync("E-1", "Kalan", "Kişi");
        var (gone, _) = await world.AddEmployeeAsync("E-2", "Silinmiş", "Çalışan");
        var (_, ended) = await world.AddEmployeeAsync("E-3", "İstihdamı", "Silinmiş");
        var removed = await world.AddDraftAsync("Silinmiş", "Talep");
        await world.AddDraftAsync("Kalan", "Talep");
        var deleted = BsonBoolean.True;
        await world.SetRawAsync(HcmCollections.Employees, gone.Id, "IsDeleted", deleted);
        await world.SetRawAsync(HcmCollections.EmploymentRecords, ended.Id, "IsDeleted", deleted);
        await world.SetRawAsync(HcmCollections.DraftSessions, removed.Id, "IsDeleted", deleted);

        var answer = await world.Caller().GetAsync($"{Employees}?length=100");

        var rows = answer.Data.GetProperty("items").EnumerateArray().ToArray();
        Assert.Equal(
            new[] { "Kalan Kişi", "Kalan Talep", "İstihdamı Silinmiş" }.Order(StringComparer.Ordinal),
            rows.Select(row => row.GetProperty("fullName").GetString()!).Order(StringComparer.Ordinal));
        Assert.Equal(3, answer.Data.GetProperty("total").GetInt64());
        Assert.Equal(3, answer.Data.GetProperty("filteredTotal").GetInt64());
        // The employment of the third one is deleted, so nothing of it shows.
        var without = rows.Single(row => row.GetProperty("employeeNumber").GetString() == "E-3");
        Assert.Equal(string.Empty, without.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Names_sort_in_Turkish_letter_order_and_dates_and_states_in_their_own_both_ways()
    {
        await using var world = new RegistryWorld(mongo, "hcm_order");
        // In the Turkish alphabet; the binary order of the same names is another.
        string[] byName = ["Cem A", "Çağ A", "Ilgın A", "İpek A", "Oya A", "Öz A", "Sema A", "Şule A", "Umut A", "Ümit A"];
        // The place of each name in the order of the start dates.
        int[] startOf = [4, 9, 1, 7, 0, 8, 2, 6, 3, 5];
        for (var index = byName.Length - 1; index >= 0; index--)
        {
            var name = byName[index].Split(' ');
            await world.AddEmployeeAsync($"E-{index}", name[0], name[1], start: new DateOnly(2026, 1, 1).AddDays(startOf[index]));
        }

        var byStart = startOf.Select((place, index) => (place, index)).OrderBy(item => item.place).Select(item => byName[item.index]).ToArray();
        Assert.Equal(byName, await NamesAsync(world, "orderBy=fullName&orderDir=asc"));
        Assert.Equal(byName.Reverse(), await NamesAsync(world, "orderBy=fullName&orderDir=desc"));
        Assert.Equal(byName, await NamesAsync(world, string.Empty));
        Assert.Equal(byStart, await NamesAsync(world, "orderBy=startDate&orderDir=asc"));
        Assert.Equal(byStart.Reverse(), await NamesAsync(world, "orderBy=startDate&orderDir=desc"));
    }

    [Fact]
    public async Task States_sort_in_the_order_of_the_list_both_ways()
    {
        await using var world = new RegistryWorld(mongo, "hcm_order_state");
        await world.AddEmployeeAsync("E-1", "Aktif", "A", status: EmploymentStatuses.Active);
        await world.AddEmployeeAsync("E-2", "İptal", "A", status: EmploymentStatuses.Cancelled);
        await world.AddDraftAsync("Onayda", "A", EmployeeDraftRequestStatus.PendingApproval);
        await world.AddEmployeeAsync("E-3", "Bekleyen", "A", status: EmploymentStatuses.Pending);
        await world.AddDraftAsync("Taslak", "A");
        string[] expected = ["Taslak A", "Onayda A", "Bekleyen A", "Aktif A", "İptal A"];

        Assert.Equal(expected, await NamesAsync(world, "orderBy=status&orderDir=asc"));
        Assert.Equal(expected.Reverse(), await NamesAsync(world, "orderBy=status&orderDir=desc"));
    }

    private static async Task<string[]> NamesAsync(RegistryWorld world, string query)
    {
        var answer = await world.Caller().GetAsync($"{Employees}?length=100&{query}");
        Assert.True(answer.Status == HttpStatusCode.OK, answer.Body);
        return answer.Data.GetProperty("items").EnumerateArray().Select(row => row.GetProperty("fullName").GetString()!).ToArray();
    }

    /// <summary>The list sorted by name reads all three collections through an index and only the caller's own records.</summary>
    [Fact]
    public async Task The_list_by_name_reads_only_the_tenants_records_through_an_index()
    {
        await using var world = new RegistryWorld(mongo, "hcm_index");
        for (var index = 0; index < 3; index++)
        {
            await world.AddEmployeeAsync($"E-{index}", "Benim", $"{index}");
            await world.AddDraftAsync("Benim", $"Talep{index}");
        }

        var other = Guid.NewGuid();
        for (var index = 0; index < 20; index++)
        {
            await world.AddEmployeeAsync($"D-{index}", "Başka", $"{index}", tenant: other);
            await world.AddDraftAsync("Başka", $"Talep{index}", tenant: other);
        }

        var criteria = new EmployeeRegistryCriteria(null, [], [], [], EmployeeRegistryView.All, world.User, 0, 10, EmployeeRegistryOrder.FullName, false);
        var explained = await world.Db.RunCommandAsync<BsonDocument>(new BsonDocument
        {
            { "explain", new BsonDocument
                {
                    { "aggregate", HcmCollections.Employees },
                    { "pipeline", new BsonArray(EmployeeRegistryPipeline.Build(world.Tenant, criteria)) },
                    { "cursor", new BsonDocument() },
                    { "collation", new BsonDocument("locale", "tr") }
                }
            },
            { "verbosity", "executionStats" }
        });

        var plans = Documents(explained).ToArray();
        Assert.DoesNotContain(plans, plan => plan.TryGetValue("stage", out var stage) && stage == "COLLSCAN");
        var used = plans.Where(plan => plan.TryGetValue("stage", out var stage) && stage == "IXSCAN")
            .Select(plan => plan["indexName"].AsString).ToHashSet(StringComparer.Ordinal);
        Assert.Superset(new HashSet<string> { "ix_employee_list_tr", "ix_employment_list_tr", "ix_draft_list_tr" }, used);
        var read = plans.Where(plan => plan.Contains("totalDocsExamined")).Select(plan => plan["totalDocsExamined"].ToInt64()).ToArray();
        Assert.NotEmpty(read);
        Assert.All(read, documents => Assert.True(documents <= 3, $"{documents} records were read; the tenant has 3 of each."));
    }

    private static IEnumerable<BsonDocument> Documents(BsonValue value)
    {
        if (value is BsonDocument document)
        {
            yield return document;
            foreach (var child in document.Elements.Where(element => element.Name != "rejectedPlans").SelectMany(element => Documents(element.Value)))
            {
                yield return child;
            }
        }
        else if (value is BsonArray array)
        {
            foreach (var child in array.SelectMany(Documents))
            {
                yield return child;
            }
        }
    }

    [Fact]
    public async Task A_managers_name_is_read_without_the_rest_of_the_record()
    {
        await using var world = new RegistryWorld(mongo, "hcm_manager_read");
        var (boss, own) = (Guid.NewGuid(), Guid.NewGuid());
        world.Upstream.Returns(FakeUpstream.Positions, new[] { Position(boss, "Müdür"), Position(own, "Uzman", boss) });
        await world.AddEmployeeAsync("E-1", "Yapay", "Müdür", position: boss);
        var (employee, _) = await world.AddEmployeeAsync("E-2", "Yapay", "Uzman", position: own);
        await world.Db.RunCommandAsync<BsonDocument>(new BsonDocument("profile", 2));

        var answer = await world.Caller().GetAsync($"{Employees}/{employee.Id:D}");

        Assert.Equal("Yapay Müdür", answer.Data.GetProperty("manager").GetProperty("name").GetString());
        var reads = await world.Db.GetCollection<BsonDocument>("system.profile")
            .Find(new BsonDocument { { "command.find", HcmCollections.Employees }, { "command.filter._id.$in", new BsonDocument("$exists", true) } })
            .ToListAsync();
        var projection = Assert.Single(reads)["command"]["projection"].AsBsonDocument;
        Assert.Equal(["LegalFirstName", "LegalLastName", "LegalMiddleName", "_id"], projection.Names.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task The_directories_are_asked_at_the_same_time()
    {
        await using var world = new RegistryWorld(mongo, "hcm_together");
        var (employee, _) = await world.AddEmployeeAsync("E-1", "Yapay", "Bir");
        var draft = await world.AddDraftAsync("Yapay", "Taslak", legalEntity: Guid.NewGuid());

        foreach (var address in new[] { Employees, $"{Employees}/{employee.Id:D}", $"{Employees}/drafts/{draft.Id:D}/summary" })
        {
            // Each directory answers only when both have been asked; asked one after the other, the first waits alone.
            var both = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var asked = 0;
            world.Upstream.Before = async path =>
            {
                if (path is not (FakeUpstream.Units or FakeUpstream.Positions))
                {
                    return;
                }

                if (Interlocked.Increment(ref asked) == 2)
                {
                    both.SetResult();
                }

                await both.Task.WaitAsync(TimeSpan.FromSeconds(3));
            };

            var answer = await world.Caller().GetAsync(address);

            Assert.True(answer.Status == HttpStatusCode.OK, $"{address}: {answer.Status} {answer.Body}");
        }
    }

    [Fact]
    public async Task Only_the_health_addresses_answer_outside_the_controllers()
    {
        await using var world = new RegistryWorld(mongo, "hcm_endpoints");
        _ = world.Service.CreateClient();

        var outside = world.Service.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .Where(endpoint => endpoint.Metadata.GetMetadata<ControllerActionDescriptor>() is null)
            .Select(endpoint => (endpoint as RouteEndpoint)?.RoutePattern.RawText ?? endpoint.DisplayName)
            .Order(StringComparer.Ordinal);

        // The tenant-wide check is a filter of the controllers: an address added another way would be outside it.
        Assert.Equal(["/health", "/health/central-audit"], outside);
    }

    [Fact]
    public async Task The_internal_key_does_not_follow_a_redirect()
    {
        using var server = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        server.Start();
        var address = $"http://127.0.0.1:{((IPEndPoint)server.LocalEndpoint).Port}";
        var requests = new List<string>();
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var serving = Task.Run(async () =>
        {
            while (!stop.IsCancellationRequested)
            {
                using var client = await server.AcceptTcpClientAsync(stop.Token);
                await using var stream = client.GetStream();
                var buffer = new byte[4096];
                var read = await stream.ReadAsync(buffer, stop.Token);
                requests.Add(Encoding.ASCII.GetString(buffer, 0, read));
                var answer = $"HTTP/1.1 302 Found\r\nLocation: {address}/elsewhere\r\nContent-Length: 0\r\nConnection: close\r\n\r\n";
                await stream.WriteAsync(Encoding.ASCII.GetBytes(answer), stop.Token);
            }
        });
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["AuthService:BaseUrl"] = address,
            ["AuthService:InternalApiKey"] = "test-internal-key"
        }).Build());
        services.AddInfrastructure();
        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        ((TenantContext)scope.ServiceProvider.GetRequiredService<Diten.HcmService.Application.Common.ITenantContext>()).SetTenant(Guid.NewGuid());

        var names = await scope.ServiceProvider.GetRequiredService<IUserNameClient>().ResolveAsync([Guid.NewGuid()], stop.Token);

        await stop.CancelAsync();
        await serving.ContinueWith(_ => { }, TaskScheduler.Default);
        Assert.Empty(names);
        Assert.Contains("test-internal-key", Assert.Single(requests), StringComparison.Ordinal);
    }
}
