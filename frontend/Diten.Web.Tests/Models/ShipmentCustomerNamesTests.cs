using System.Net.Http;
using System.Text.Json;
using Diten.Web.Models.SupplyChain.Shipments;
using Xunit;

namespace Diten.Web.Tests.Models;

// WP-0187-PICK-01 §2.7 T-10 (CCC-16, K-AC-11): the shared customer-name part used by MOD-0186 Returns and MOD-0187 Claims,
// exercised directly with a fake Gateway read (the class sees no HttpClient, Request or User).
public sealed class ShipmentCustomerNamesTests
{
    private const string Known = "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa";
    private const string Missing = "bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb";
    private const string Down = "cccccccc-cccc-4ccc-8ccc-cccccccccccc";
    private const string Throws = "eeeeeeee-eeee-4eee-8eee-eeeeeeeeeeee";

    private sealed class FakeGateway
    {
        private readonly object _sync = new();
        public List<string> Paths { get; } = [];
        public int Active;
        public int MaxActive;
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public bool Hold { get; init; }

        public async Task<(int Status, string Body)> Get(string path, CancellationToken cancellationToken)
        {
            lock (_sync)
            {
                Paths.Add(path);
                Active++;
                MaxActive = Math.Max(MaxActive, Active);
            }
            try
            {
                if (Hold) await Release.Task;
                else await Task.Yield();
                return path switch
                {
                    "/api/crm/accounts/" + Known => (200, "{\"data\":{\"accountName\":\"Acme Ltd\",\"accountCode\":\"C-042\"}}"),
                    "/api/crm/accounts/" + Missing => (404, "{}"),
                    "/api/crm/accounts/" + Throws => throw new HttpRequestException("down"),
                    "/api/crm/accounts/" + Down => (503, "{}"),
                    _ => (200, "{\"data\":{\"accountName\":\"Other\",\"accountCode\":\"C-9\"}}")
                };
            }
            finally
            {
                lock (_sync) Active--;
            }
        }
    }

    private static string State(JsonObjectLike node) => node.State;

    private readonly record struct JsonObjectLike(string State, string? Name, string? Code);

    private static async Task<JsonObjectLike> Customer(ShipmentCustomerNames names, string? reference)
    {
        var node = await names.CustomerAsync(reference, CancellationToken.None);
        return new(node["state"]!.GetValue<string>(), node["name"]?.GetValue<string>(), node["code"]?.GetValue<string>());
    }

    [Fact]
    public async Task Maps_every_customer_state_and_calls_crm_only_for_a_lower_case_guid()
    {
        var gateway = new FakeGateway();
        var names = new ShipmentCustomerNames(gateway.Get);

        Assert.Equal("oldRecord", State(await Customer(names, null)));
        Assert.Equal("oldRecord", State(await Customer(names, string.Empty)));
        Assert.Equal("notFound", State(await Customer(names, Known.ToUpperInvariant())));
        Assert.Equal("notFound", State(await Customer(names, "broken")));
        Assert.Empty(gateway.Paths);

        Assert.Equal("notFound", State(await Customer(names, Missing)));
        Assert.Equal("unavailable", State(await Customer(names, Down)));
        Assert.Equal("unavailable", State(await Customer(names, Throws)));
        var resolved = await Customer(names, Known);
        Assert.Equal(("resolved", "Acme Ltd", "C-042"), (resolved.State, resolved.Name, resolved.Code));
        Assert.Equal(new[] { "/api/crm/accounts/" + Missing, "/api/crm/accounts/" + Down, "/api/crm/accounts/" + Throws, "/api/crm/accounts/" + Known },
            gateway.Paths);
    }

    [Fact]
    public async Task Reads_one_customer_once_per_request()
    {
        var gateway = new FakeGateway();
        var names = new ShipmentCustomerNames(gateway.Get);
        var reads = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => names.CustomerAsync(Known, CancellationToken.None)));
        Assert.Single(gateway.Paths);
        Assert.All(reads, read => Assert.Equal("resolved", read["state"]!.GetValue<string>()));

        // A new request (a new instance) reads again: no cache across requests.
        await new ShipmentCustomerNames(gateway.Get).CustomerAsync(Known, CancellationToken.None);
        Assert.Equal(2, gateway.Paths.Count);
    }

    [Fact]
    public async Task At_most_four_reads_run_at_once_without_a_caller_gate()
    {
        var gateway = new FakeGateway { Hold = true };
        var names = new ShipmentCustomerNames(gateway.Get);
        var references = Enumerable.Range(1, 10).Select(i => new Guid(i, 1, 1, new byte[8]).ToString("D")).ToArray();
        var reads = references.Select(reference => names.CustomerAsync(reference, CancellationToken.None)).ToArray();
        await WaitUntil(() => gateway.Paths.Count >= ShipmentCustomerNames.MaxConcurrentReads);
        await Task.Delay(50);
        Assert.Equal(ShipmentCustomerNames.MaxConcurrentReads, gateway.Paths.Count);
        gateway.Release.SetResult();
        await Task.WhenAll(reads);
        Assert.Equal(10, gateway.Paths.Count);
        Assert.Equal(ShipmentCustomerNames.MaxConcurrentReads, gateway.MaxActive);
    }

    [Fact]
    public async Task A_caller_gate_is_the_one_used_so_the_request_ceiling_stays_shared()
    {
        // Returns passes its own gate of four (shared with location and lot reads): a slot it already holds is not free here.
        using var gate = new SemaphoreSlim(1);
        await gate.WaitAsync(); // the caller's other read holds the only slot
        var gateway = new FakeGateway();
        var names = new ShipmentCustomerNames(gateway.Get, gate);
        var read = names.CustomerAsync(Known, CancellationToken.None);
        await Task.Delay(50);
        Assert.Empty(gateway.Paths);
        Assert.False(read.IsCompleted);
        gate.Release();
        Assert.Equal("resolved", (await read)["state"]!.GetValue<string>());
        Assert.Equal(1, gate.CurrentCount);
    }

    private static async Task WaitUntil(Func<bool> condition)
    {
        for (var i = 0; i < 200 && !condition(); i++) await Task.Delay(10);
        Assert.True(condition());
    }
}
