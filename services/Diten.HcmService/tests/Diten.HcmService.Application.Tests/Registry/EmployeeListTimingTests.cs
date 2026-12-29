using System.Diagnostics;
using System.Globalization;
using System.Net;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using MongoDB.Driver;
using Xunit;
using Xunit.Abstractions;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>
/// AC-112 — with 5,000 employees at least 95 of 100 requests of the list are answered in under two seconds once the service is
/// warm. Started by hand, alone on the machine; the times and the machine go to the output. All records are artificial.
/// </summary>
[Collection(HcmHostCollection.Name)]
public sealed class EmployeeListTimingTests(HcmReplicaSetFixture mongo, ITestOutputHelper output)
{
    private const int People = 5000;
    private const int Requests = 500;
    private const int Others = 1000;
    private const int Rounds = 30;
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(2);
    private static readonly string[] Reader = [Search, View, Wide, DecisionDesk.LegalEntities];

    [ManualFact]
    public async Task The_list_of_five_thousand_employees_is_answered_in_under_two_seconds()
    {
        await using var world = new RegistryWorld(mongo, "hcm_list_timing");
        var companies = Enumerable.Range(0, 5).Select(_ => Guid.NewGuid()).ToArray();
        world.Upstream.Returns("/api/legal-entities", companies.Select((id, i) => new { legalEntityId = id, displayName = $"Şirket {i}" }).ToArray());
        await FillAsync(world, world.Tenant, companies, People, Requests);
        await FillAsync(world, Guid.NewGuid(), companies, Others, Others / 10);
        output.WriteLine($"machine: {Environment.ProcessorCount} processors, {GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / (1024 * 1024)} MB, "
            + $"{Environment.OSVersion.Platform}, .NET {Environment.Version}; {People} employees and {Requests} requests, {Others} employees of another tenant");

        var queries = new (string Name, string Query)[]
        {
            ("plain", "length=25"),
            ("search", $"length=25&search={Uri.EscapeDataString("Soyad12")}"),
            ("company", $"length=25&legalEntityId={companies[1]:D}")
        };
        // The host starts here, so the first request is that of a service that was just started.
        output.WriteLine($"first request after the start: {Text(await TimeAsync(world, queries[0].Query))}");

        var slowest = new List<(string Name, TimeSpan P95)>();
        foreach (var (name, query) in queries)
        {
            var times = new List<TimeSpan>();
            for (var round = 0; round < Rounds; round++)
            {
                times.Add(await TimeAsync(world, query));
            }

            output.WriteLine($"{name}: {string.Join(' ', times.Select(Text))}");
            var ordered = times.Order().ToArray();
            var p95 = ordered[(int)Math.Ceiling(Rounds * 0.95) - 1];
            output.WriteLine($"{name}: median {Text(ordered[Rounds / 2])}, 95% {Text(p95)}, longest {Text(ordered[^1])}");
            slowest.Add((name, p95));
        }

        Assert.All(slowest, item => Assert.True(item.P95 < Limit, $"{item.Name}: {Text(item.P95)}"));
    }

    private static string Text(TimeSpan time) => time.TotalMilliseconds.ToString("0", CultureInfo.InvariantCulture) + " ms";

    private static async Task<TimeSpan> TimeAsync(RegistryWorld world, string query)
    {
        var caller = world.Caller(Reader);
        var clock = Stopwatch.StartNew();
        var answer = await caller.GetAsync($"{Employees}?{query}");
        clock.Stop();
        Assert.True(answer.Status == HttpStatusCode.OK, answer.Body);
        Assert.NotEmpty(answer.Data.GetProperty("items").EnumerateArray());
        Assert.NotEmpty(answer.Data.GetProperty("legalEntityOptions").EnumerateArray());
        return clock.Elapsed;
    }

    /// <summary>Written straight into the store, as the service stores them, encrypted values included.</summary>
    private static async Task FillAsync(RegistryWorld world, Guid tenant, Guid[] companies, int people, int requests)
    {
        var protector = world.ServiceProtector;
        var employees = new List<Employee>();
        var employments = new List<EmploymentRecord>();
        for (var i = 0; i < people; i++)
        {
            var employee = new Employee
            {
                TenantId = tenant, PersonId = Guid.NewGuid(), EmployeeNumber = $"E-{i:D5}", LegalFirstName = $"Ad{i % 700}", LegalLastName = $"Soyad{i}"
            };
            var values = new EmployeeSensitiveValues(new DateOnly(1980, 1, 1).AddDays(i % 7000), $"yapay.{i}@example.test", "+90 555 000 00 00");
            employee.ReplaceSensitiveValues(values, protector.Seal(EmployeeProtectedRecord.Employee(tenant, employee.Id), values));
            employees.Add(employee);
            // Every tenth person was employed once before.
            for (var term = i % 10 == 0 ? 0 : 1; term < 2; term++)
            {
                var record = new EmploymentRecord
                {
                    TenantId = tenant, EmployeeId = employee.Id, LegalEntityId = companies[i % companies.Length], OrganizationUnitId = Guid.NewGuid(),
                    PositionId = Guid.NewGuid(), StartDate = new DateOnly(2018 + (term * 4), 1, 1).AddDays(i % 300),
                    WorkerType = "permanent", ContractType = "indefinite", WorkMode = "full-time"
                };
                record.ChangeStatus(term == 0 ? EmploymentStatuses.Cancelled : EmploymentStatuses.Active);
                employments.Add(record);
            }
        }

        var drafts = Enumerable.Range(0, requests).Select(i => new EmployeeDraftSession
        {
            TenantId = tenant, OwnerUserId = i % 2 == 0 ? world.User : Guid.NewGuid(), CreateIdempotencyKeyHash = Guid.NewGuid().ToString("N"),
            LegalFirstName = $"İstek{i}", LegalLastName = "Soyad", LegalEntityId = companies[i % companies.Length], PlannedStartDate = new DateOnly(2027, 3, 1)
        });
        await world.Db.GetCollection<Employee>(HcmCollections.Employees).InsertManyAsync(employees);
        await world.Db.GetCollection<EmploymentRecord>(HcmCollections.EmploymentRecords).InsertManyAsync(employments);
        await world.Db.GetCollection<EmployeeDraftSession>(HcmCollections.DraftSessions).InsertManyAsync(drafts);
    }
}
