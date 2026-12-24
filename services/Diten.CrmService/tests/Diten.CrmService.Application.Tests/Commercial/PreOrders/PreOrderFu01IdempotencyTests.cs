using System.Reflection;
using Diten.CrmService.Api.Controllers.Commercial;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Tests.CentralAudit;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;
using Diten.CrmService.Persistence.Repositories.Commercial;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>MOD-0168-FU01 DL-3 (K-FC-10, K-PO-4, K-PO-5) — the <c>Idempotency-Key</c> through the real controller, gate, handlers
/// and central-audit recorder (the stores in memory): AC-15…AC-21, AC-23, AC-42, AC-43.</summary>
public sealed class PreOrderFu01IdempotencyTests : PreOrderTestBase
{
    private const string Key = "6f9d3c1e-0a51-4b0e-9d5c-2f1f6f2c7a10";
    private const string ReplayedHeader = "Idempotency-Replayed";

    // ── AC-15 / AC-16 / AC-17: create ────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task C1_the_same_key_and_body_answers_the_first_order_and_leaves_one_order_one_number_and_one_audit_row()
    {
        var first = await Post(Key, Input());
        var second = await Post(Key, Input());

        Assert.Equal((201, false), (first.Status, first.Replayed));
        Assert.Equal((201, true), (second.Status, second.Replayed));
        Assert.Equal((first.Order!.Id, "MG-ORD-000001"), (second.Order!.Id, second.Order.Code));
        Assert.Single(W.Orders.Store);
        Assert.Equal(nameof(CreatePreOrderCommand), Assert.Single(W.Audit.RequestTypes));
        Assert.Equal(2, await NextNumber());                                         // one number was spent
        var stored = W.Orders.Store.Single().Idempotency!;
        Assert.Equal((Key, "create", PreOrderWorld.Rep), (stored.Key, stored.Endpoint, stored.UserId));
        Assert.DoesNotContain(W.Audit.Bodies, b => b.Contains(Key));                 // the key is not in the central record
    }

    [Fact]
    public async Task C2_the_same_key_with_another_quantity_is_422_and_writes_nothing()
    {
        await Post(Key, Input(lines: Line("TUT", 20)));

        var second = await Post(Key, Input(lines: Line("TUT", 21)));

        Assert.Equal((422, PreOrderErrors.IdempotencyKeyReused, false), (second.Status, second.Code, second.Replayed));
        Assert.Single(W.Orders.Store);
        Assert.Single(W.Audit.Rows);
        Assert.Equal(2, await NextNumber());
    }

    [Fact]
    public async Task C3_a_replay_answers_the_order_as_it_is_now()
    {
        var first = await Post(Key, Input());
        Ok(await W.Send(new UpdatePreOrderCommand(first.Order!.Id, Input() with { Note = "yeni not" }), PreOrderWorld.Rep));

        var second = await Post(Key, Input());

        Assert.Equal((first.Order.Id, "yeni not", true), (second.Order!.Id, second.Order.Note, second.Replayed));
    }

    [Fact]
    public async Task C4_a_refused_request_does_not_use_the_key_up()
    {
        var unknownSku = await Post(Key, Input(lines: new PreOrderLineInput(Guid.NewGuid(), 5)));
        var corrected = await Post(Key, Input());

        Assert.Equal((400, PreOrderErrors.SkuNotFound), (unknownSku.Status, unknownSku.Code));
        Assert.Equal((201, false), (corrected.Status, corrected.Replayed));
        Assert.Single(W.Orders.Store);
    }

    // ── AC-18: copy ──────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task K1_the_same_key_and_source_answers_the_first_copy()
    {
        var source = await Rejected();

        var first = await PostCopy(Key, source);
        var second = await PostCopy(Key, source);

        Assert.Equal((201, false), (first.Status, first.Replayed));
        Assert.Equal((201, true, first.Order!.Id), (second.Status, second.Replayed, second.Order!.Id));
        Assert.Equal(source, second.Order.CopiedFromPreOrderId);
        Assert.Equal(2, W.Orders.Store.Count);
        Assert.Equal("copy", W.Orders.Peek(first.Order.Id).Idempotency!.Endpoint);   // the second save kept it
    }

    [Fact]
    public async Task K2_the_same_key_with_another_source_is_422()
    {
        var (one, two) = (await Rejected(), await Rejected());
        await PostCopy(Key, one);

        var second = await PostCopy(Key, two);

        Assert.Equal((422, PreOrderErrors.IdempotencyKeyReused), (second.Status, second.Code));
        Assert.Equal(3, W.Orders.Store.Count);
    }

    [Fact]
    public async Task K3_a_key_used_by_create_is_free_for_copy()
    {
        var source = await Rejected();
        var created = await Post(Key, Input());

        var copied = await PostCopy(Key, source);

        Assert.Equal((201, false), (copied.Status, copied.Replayed));
        Assert.NotEqual(created.Order!.Id, copied.Order!.Id);
    }

    // ── AC-19 / AC-20: the scope ─────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task O1_two_reps_with_one_key_get_two_orders()
    {
        var mine = await Post(Key, Input());
        var theirs = await Post(Key, Input(), PreOrderWorld.OtherRep);

        Assert.Equal((201, false), (theirs.Status, theirs.Replayed));
        Assert.NotEqual(mine.Order!.Id, theirs.Order!.Id);
        Assert.Equal(2, W.Orders.Store.Count);
    }

    [Fact]
    public async Task O2_a_key_used_in_another_tenant_is_free_and_that_order_is_never_answered()
    {
        var foreign = await Post(Key, Input());
        W.Orders.Store.Single().TenantId = PreOrderWorld.OtherTenant;                 // the same user id and key, tenant B

        var mine = await Post(Key, Input());
        var again = await Post(Key, Input());

        Assert.Equal((201, false), (mine.Status, mine.Replayed));
        Assert.NotEqual(foreign.Order!.Id, mine.Order!.Id);
        Assert.Equal((mine.Order.Id, true), (again.Order!.Id, again.Replayed));
        Assert.Equal(2, W.Orders.Store.Count);
    }

    // ── AC-21: no key / a malformed key ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task N1_without_the_header_every_request_is_a_new_order_without_a_key()
    {
        var first = await Post(null, Input());
        var second = await Post(null, Input());

        Assert.Equal((201, 201, false, false), (first.Status, second.Status, first.Replayed, second.Replayed));
        Assert.Equal(2, W.Orders.Store.Count);
        Assert.All(W.Orders.Store, o => Assert.Null(o.Idempotency));
        Assert.All(W.Orders.Store, o => Assert.DoesNotContain("Idempotency", Document(o).Names));   // stored as before
    }

    [Theory]
    [InlineData("empty")]
    [InlineData("129")]
    [InlineData("space")]
    [InlineData("newline")]
    public async Task N2_a_malformed_key_is_400_and_spends_no_number(string what)
    {
        var key = what switch { "empty" => "", "129" => new string('a', 129), "space" => "a b", _ => "a\n" };

        var refused = await Post(key, Input());

        Assert.Equal((400, PreOrderErrors.IdempotencyKeyInvalid), (refused.Status, refused.Code));
        Assert.Empty(W.Orders.Store);
        Assert.Equal(1, await NextNumber());
        Assert.Equal(201, (await Post(new string('a', 128), Input())).Status);        // the longest valid key
    }

    // ── AC-42: the controller over a scripted mediator ───────────────────────────────────────────────────────────

    [Fact]
    public async Task M1_a_replay_is_201_with_the_header_and_no_command_is_sent()
    {
        var known = Response<PreOrderDto>.Success(await Draft(), 201);
        var mediator = new ScriptedMediator(_ => known);

        var (result, headers) = await Call(mediator, Key, c => c.Create(Input(), default));

        Assert.Equal(201, Assert.IsType<CreatedResult>(result).StatusCode);
        Assert.Equal("true", headers[ReplayedHeader]);
        Assert.IsType<FindPreOrderIdempotentReplayQuery>(Assert.Single(mediator.Sent));
    }

    [Fact]
    public async Task M2_a_new_key_sends_the_stamped_command_and_answers_201_without_the_header()
    {
        var made = Response<PreOrderDto>.Success(await Draft(), 201);
        var mediator = new ScriptedMediator(r => r is FindPreOrderIdempotentReplayQuery ? PreOrderNotFound() : made);

        var (result, headers) = await Call(mediator, Key, c => c.Create(Input(), default));

        Assert.IsType<CreatedResult>(result);
        Assert.False(headers.ContainsKey(ReplayedHeader));
        Assert.Equal((Key, "create"), mediator.Sent.OfType<CreatePreOrderCommand>().Select(c => (c.Idempotency!.Key, c.Idempotency.Endpoint)).Single());

        var copyMediator = new ScriptedMediator(r => r is FindPreOrderIdempotentReplayQuery ? PreOrderNotFound() : made);
        await Call(copyMediator, Key, c => c.Copy(Guid.NewGuid(), default));
        Assert.Equal(Key, Assert.Single(copyMediator.Sent.OfType<CopyPreOrderCommand>()).IdempotencyKey);
        Assert.Equal("copy", Assert.Single(copyMediator.Sent.OfType<FindPreOrderIdempotentReplayQuery>()).Endpoint);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a b")]
    [InlineData("a,b")]
    public async Task M3_a_malformed_key_is_400_and_nothing_is_sent(string key)
    {
        var mediator = new ScriptedMediator(_ => throw new InvalidOperationException("nothing may be sent"));

        var (result, headers) = await Call(mediator, key, c => c.Create(Input(), default));
        var (copy, _) = await Call(mediator, key, c => c.Copy(Guid.NewGuid(), default));

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.IsType<BadRequestObjectResult>(copy);
        Assert.False(headers.ContainsKey(ReplayedHeader));
        Assert.Empty(mediator.Sent);
    }

    [Fact]
    public async Task M4_the_loser_of_a_race_is_409_while_the_winner_is_not_readable_and_201_replayed_once_it_is()
    {
        var made = Response<PreOrderDto>.Success(await Draft(), 201);
        var busy = PreOrderResultsBusy();
        var unseen = new ScriptedMediator(r => r is FindPreOrderIdempotentReplayQuery ? PreOrderNotFound() : busy);
        var reads = 0;
        var seen = new ScriptedMediator(r => r is not FindPreOrderIdempotentReplayQuery ? busy : reads++ == 0 ? PreOrderNotFound() : made);

        var (lost, _) = await Call(unseen, Key, c => c.Create(Input(), default));
        var (won, headers) = await Call(seen, Key, c => c.Create(Input(), default));

        Assert.IsType<ConflictObjectResult>(lost);
        Assert.Equal(3, unseen.Sent.Count);                                           // read, command, ONE more read
        Assert.IsType<CreatedResult>(won);
        Assert.Equal("true", headers[ReplayedHeader]);
    }

    // ── AC-43: the fingerprint ───────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task F1_a_null_field_and_a_missing_field_are_the_same_request_and_every_real_field_counts()
    {
        var options = new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web);
        var pharmacy = PreOrderWorld.Pharmacy;
        var without = System.Text.Json.JsonSerializer.Deserialize<PreOrderInput>($$"""{"pharmacyAccountId":"{{pharmacy}}"}""", options)!;
        var withNulls = System.Text.Json.JsonSerializer.Deserialize<PreOrderInput>(
            $$"""{"visitId":null,"note":null,"lines":null,"depotAccountId":null,"pharmacyAccountId":"{{pharmacy}}"}""", options)!;
        var print = PreOrderIdempotencyKeys.FingerprintOf(without);

        Assert.Equal(print, PreOrderIdempotencyKeys.FingerprintOf(withNulls));
        // the exact text that is hashed: a null field is not in it (a field added later does not change old requests)
        Assert.Equal("v1:" + Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes($$"""{"pharmacyAccountId":"{{pharmacy:D}}"}"""))).ToLowerInvariant(), print);
        var full = Input();
        foreach (var other in new[]
                 {
                     full with { PharmacyAccountId = PreOrderWorld.Pharmacy2 }, full with { DepotAccountId = null }, full with { Note = "x" },
                     full with { VisitId = Guid.NewGuid() }, full with { RequestedDeliveryDate = new DateOnly(2026, 12, 1) },
                     full with { Lines = [Line("TUT", 20, (10, 3), 5m)] }, full with { Lines = [Line("TUT", 20, (10, 2), 6m)] }
                 })
        {
            Assert.NotEqual(PreOrderIdempotencyKeys.FingerprintOf(full), PreOrderIdempotencyKeys.FingerprintOf(other));
        }

        await Task.CompletedTask;
    }

    [Fact]
    public async Task F2_a_fingerprint_of_another_version_is_not_compared_and_counts_as_a_replay()
    {
        var first = await Post(Key, Input());
        W.Orders.Store.Single().Idempotency!.Fingerprint = "v0:whatever";

        var second = await Post(Key, Input(lines: Line("TUT", 21)));

        Assert.Equal((201, true, first.Order!.Id), (second.Status, second.Replayed, second.Order!.Id));
    }

    // ── AC-45: the class map (no mongod) ─────────────────────────────────────────────────────────────────────────

    [Fact]
    public void B1_the_key_s_user_id_is_stored_as_text()
    {
        var order = new PreOrder { Idempotency = new PreOrderIdempotency { Key = Key, Endpoint = "create", UserId = PreOrderWorld.Rep, Fingerprint = "v1:x" } };

        var stored = Document(order)["Idempotency"].AsBsonDocument;

        Assert.Equal(BsonType.String, stored["UserId"].BsonType);
        Assert.Equal(PreOrderWorld.Rep.ToString("D"), stored["UserId"].AsString);
        Assert.Equal(new[] { "Key", "Endpoint", "UserId", "Fingerprint" }, stored.Names);
    }

    private static BsonDocument Document(PreOrder order)
    {
        Diten.CrmService.Persistence.DependencyInjection.EnsureClassMapsForTests();
        return order.ToBsonDocument();
    }

    private async Task<Guid> Rejected()
    {
        var pending = await Pending();
        return Ok(await Decide(pending.Id, PreOrderDecisions.Reject, "fazla iskonto")).Id;
    }

    /// <summary>The number the next order would get.</summary>
    private Task<long> NextNumber() => W.Sequences.NextAsync(PreOrderWorld.Tenant, "MG", default);

    private static Response<PreOrderDto> PreOrderNotFound() => Response<PreOrderDto>.Fail(new[] { PreOrderErrors.NotFound, "-" }, 404);

    private static Response<PreOrderDto> PreOrderResultsBusy() => Response<PreOrderDto>.Fail(new[] { PreOrderErrors.IdempotencyInProgress, "-" }, 409);

    private Task<Answer> Post(string? key, PreOrderInput input, Guid? user = null) => Answered(key, user, c => c.Create(input, default));

    private Task<Answer> PostCopy(string? key, Guid source) => Answered(key, null, c => c.Copy(source, default));

    private async Task<Answer> Answered(string? key, Guid? user, Func<PreOrdersController, Task<IActionResult>> call)
    {
        W.As(user ?? PreOrderWorld.Rep);
        var (result, headers) = await Call(W.Get<IMediator>(), key, call);
        var body = Assert.IsType<Response<PreOrderDto>>(Assert.IsAssignableFrom<ObjectResult>(result).Value);
        Assert.Equal(body.StatusCode, ((ObjectResult)result).StatusCode);
        return new Answer(body.StatusCode, Code(body), body.Data, headers.TryGetValue(ReplayedHeader, out var v) && v == "true");
    }

    private static async Task<(IActionResult Result, IHeaderDictionary Headers)> Call(IMediator mediator, string? key,
        Func<PreOrdersController, Task<IActionResult>> call)
    {
        var http = new DefaultHttpContext();
        if (key is not null)
        {
            http.Request.Headers["Idempotency-Key"] = key;
        }

        var result = await call(new PreOrdersController(mediator) { ControllerContext = new ControllerContext { HttpContext = http } });
        return (result, http.Response.Headers);
    }

    private sealed record Answer(int Status, string Code, PreOrderDto? Order, bool Replayed);

    private sealed class ScriptedMediator(Func<object, Response<PreOrderDto>> answer) : IMediator
    {
        public List<object> Sent { get; } = new();

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            Sent.Add(request);
            return Task.FromResult((TResponse)(object)answer(request));
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest => throw new NotSupportedException();
        public Task<object?> Send(object request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task Publish(object notification, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default) where TNotification : INotification => throw new NotSupportedException();
    }
}

/// <summary>MOD-0168-FU01 — the real mongod of the retry-key tests: the lane's own (<c>CRM_TEST_MONGO_URI</c>, never
/// 27017–27021) or, without it, a test-owned one. Never a silent skip (F-24).</summary>
public sealed class PreOrderFu01Mongo : IDisposable
{
    private readonly DisposableCrmMongod? _own;

    public PreOrderFu01Mongo()
    {
        var given = Environment.GetEnvironmentVariable("CRM_TEST_MONGO_URI");
        var usable = !string.IsNullOrWhiteSpace(given) && !Enumerable.Range(27017, 5).Any(p => given.Contains($":{p}", StringComparison.Ordinal));
        _own = usable ? null : new DisposableCrmMongod();
        Client = new MongoClient(usable ? given : _own!.ConnectionString);
        Diten.CrmService.Persistence.DependencyInjection.EnsureClassMapsForTests();
        Database = Client.GetDatabase("MOD0168_FU01_" + Guid.NewGuid().ToString("N"));
        typeof(Diten.CrmService.Persistence.DependencyInjection).GetMethod("TryEnsureIndexes", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, [Database]);
    }

    public MongoClient Client { get; }
    public IMongoDatabase Database { get; }

    public void Dispose()
    {
        Client.DropDatabase(Database.DatabaseNamespace.DatabaseName);
        _own?.Dispose();
    }
}

/// <summary>MOD-0168-FU01 DL-3 on a real mongod with the production indexes and class maps: AC-22, AC-38, AC-40, AC-45.</summary>
public sealed class PreOrderFu01IdempotencyMongoTests : PreOrderTestBase, IClassFixture<PreOrderFu01Mongo>
{
    private readonly PreOrderFu01Mongo _mongo;
    private readonly RacingOrders _orders;
    private readonly string _key = Guid.NewGuid().ToString("D");

    public PreOrderFu01IdempotencyMongoTests(PreOrderFu01Mongo mongo) : this(mongo, new RacingOrders(new PreOrderRepository(mongo.Database))) { }

    private PreOrderFu01IdempotencyMongoTests(PreOrderFu01Mongo mongo, RacingOrders orders) : base(s =>
    {
        s.AddSingleton<IPreOrderRepository>(orders);
        s.AddSingleton<IPreOrderCodeSequenceRepository>(new PreOrderCodeSequenceRepository(mongo.Database));
    })
    {
        _mongo = mongo;
        _orders = orders;
    }

    [Fact]
    public async Task R1_two_creates_at_once_with_one_key_leave_one_order_and_one_audit_row()
    {
        _orders.HoldTheFirstTwoLookups();
        var answers = await Task.WhenAll(Gate().CreateAsync(_key, Input(), default), Gate().CreateAsync(_key, Input(), default));

        await AssertOneWinnerAsync(answers);
        Assert.Single(W.Audit.RequestTypes, t => t == nameof(CreatePreOrderCommand));
    }

    [Fact]
    public async Task R2_the_loser_s_command_itself_is_409_in_progress_and_writes_nothing()
    {
        var command = new CreatePreOrderCommand(Input(), PreOrderIdempotencyStamp.ForCreate(_key, Input()));
        Ok(await W.Send(command, PreOrderWorld.Rep));

        var twin = await W.Send(command, PreOrderWorld.Rep);

        Assert.Equal((409, PreOrderErrors.IdempotencyInProgress), (twin.StatusCode, Code(twin)));
        Assert.Equal(1, await CountAsync());
        Assert.Single(W.Audit.Rows);                                                  // a refused command leaves no record
    }

    [Fact]
    public async Task R3_two_copies_at_once_with_one_key_leave_one_copy_and_none_without_the_key()
    {
        var source = await Pending();
        Ok(await Decide(source.Id, PreOrderDecisions.Reject, "x"));
        W.As(PreOrderWorld.Rep);
        _orders.HoldTheFirstTwoLookups();

        var answers = await Task.WhenAll(Gate().CopyAsync(_key, source.Id, default), Gate().CopyAsync(_key, source.Id, default));

        await AssertOneWinnerAsync(answers);
        var copies = (await _orders.ListAsync(PreOrderWorld.Tenant, new PreOrderFilter(RepUserIds: [PreOrderWorld.Rep], CreatedFrom: W.Clock.Now), 0, 100, default))
            .Items.Where(o => o.Id != source.Id && o.CopiedFromPreOrderId == source.Id).ToList();
        Assert.Equal(_key, Assert.Single(copies).Idempotency!.Key);
    }

    [Fact]
    public async Task R4_two_orders_without_a_key_do_not_meet_in_the_index()
    {
        var one = Ok(await W.Send(new CreatePreOrderCommand(Input()), PreOrderWorld.Rep));
        var two = Ok(await W.Send(new CreatePreOrderCommand(Input()), PreOrderWorld.Rep));

        Assert.NotEqual(one.Id, two.Id);
        Assert.Null((await _orders.GetByIdAsync(PreOrderWorld.Tenant, two.Id, default))!.Idempotency);
    }

    [Fact]
    public async Task R5_the_key_round_trips_as_text_is_found_by_its_full_scope_and_the_index_refuses_a_second_one()
    {
        PreOrder Order(string code, string endpoint = "create", Guid? user = null, Guid? tenant = null) => new()
        {
            TenantId = tenant ?? PreOrderWorld.Tenant, Code = code + _key, Rep = new PreOrderRep { UserId = user ?? PreOrderWorld.Rep },
            Idempotency = new PreOrderIdempotency { Key = _key, Endpoint = endpoint, UserId = user ?? PreOrderWorld.Rep, Fingerprint = "v1:abc" }
        };
        var first = Order("A");
        Assert.True(await _orders.InsertAsync(first, default));

        var raw = await _mongo.Database.GetCollection<BsonDocument>(PreOrderRepository.CollectionName).Find(new BsonDocument("Idempotency.Key", _key)).SingleAsync();
        Assert.Equal((BsonType.String, PreOrderWorld.Rep.ToString("D")), (raw["Idempotency"]["UserId"].BsonType, raw["Idempotency"]["UserId"].ToString()));
        var back = (await _orders.FindByIdempotencyKeyAsync(PreOrderWorld.Tenant, PreOrderWorld.Rep, "create", _key, default))!;
        Assert.Equal((first.Id, _key, "create", PreOrderWorld.Rep, "v1:abc"),
            (back.Id, back.Idempotency!.Key, back.Idempotency.Endpoint, back.Idempotency.UserId, back.Idempotency.Fingerprint));

        Assert.False(await _orders.InsertAsync(Order("B"), default));                 // the same key again
        Assert.True(await _orders.InsertAsync(Order("C", endpoint: "copy"), default)); // the endpoint, the user and the tenant are the scope
        Assert.True(await _orders.InsertAsync(Order("D", user: PreOrderWorld.OtherRep), default));
        Assert.True(await _orders.InsertAsync(Order("E", tenant: PreOrderWorld.OtherTenant), default));
        Assert.Null(await _orders.FindByIdempotencyKeyAsync(PreOrderWorld.Tenant, PreOrderWorld.Rep, "create", _key.ToUpperInvariant() + "x", default));
        var duplicateCode = new PreOrder { TenantId = PreOrderWorld.Tenant, Code = first.Code };
        await Assert.ThrowsAnyAsync<MongoException>(() => _orders.InsertAsync(duplicateCode, default)); // another duplicate is not "in progress"
    }

    [Fact]
    public async Task R6_the_lookup_never_finds_another_tenant_s_user_s_or_endpoint_s_key()
    {
        PreOrder Order(string code, Guid tenant, Guid user, string endpoint) => new()
        {
            TenantId = tenant, Code = code + _key, Idempotency = new PreOrderIdempotency { Key = _key, Endpoint = endpoint, UserId = user, Fingerprint = "v1:abc" }
        };
        Assert.True(await _orders.InsertAsync(Order("A", PreOrderWorld.OtherTenant, PreOrderWorld.Rep, "create"), default));
        Assert.True(await _orders.InsertAsync(Order("B", PreOrderWorld.Tenant, PreOrderWorld.OtherRep, "create"), default));
        Assert.True(await _orders.InsertAsync(Order("C", PreOrderWorld.Tenant, PreOrderWorld.Rep, "copy"), default));

        Assert.Null(await _orders.FindByIdempotencyKeyAsync(PreOrderWorld.Tenant, PreOrderWorld.Rep, "create", _key, default));
    }

    private PreOrderIdempotencyGate Gate() => new(W.Get<IMediator>());

    /// <summary>One answer made the order (201); the other found it (201 replayed, same id) or is told to try again (409).</summary>
    private async Task AssertOneWinnerAsync(PreOrderIdempotentResult[] answers)
    {
        var winner = Assert.Single(answers, a => a.Response.StatusCode == 201 && !a.Replayed);
        var other = Assert.Single(answers, a => a != winner);
        Assert.True(other.Replayed ? other.Response.Data!.Id == winner.Response.Data!.Id : Code(other.Response) == PreOrderErrors.IdempotencyInProgress,
            $"{other.Response.StatusCode} {Code(other.Response)}");
        Assert.Equal(1, await CountAsync());
    }

    private Task<long> CountAsync()
        => _mongo.Database.GetCollection<BsonDocument>(PreOrderRepository.CollectionName).CountDocumentsAsync(new BsonDocument("Idempotency.Key", _key));

    /// <summary>The production store; on demand the first two key lookups wait for each other, so both requests pass the "is the
    /// key known?" step before either inserts (the race the index must decide).</summary>
    private sealed class RacingOrders(PreOrderRepository inner) : IPreOrderRepository
    {
        private TaskCompletionSource? _both;
        private int _arrived;

        public void HoldTheFirstTwoLookups() => _both = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        public async Task<PreOrder?> FindByIdempotencyKeyAsync(Guid tenantId, Guid userId, string endpoint, string key, CancellationToken ct)
        {
            var found = await inner.FindByIdempotencyKeyAsync(tenantId, userId, endpoint, key, ct);
            if (_both is { } both)
            {
                if (Interlocked.Increment(ref _arrived) == 2)
                {
                    both.SetResult();
                }

                await both.Task.WaitAsync(TimeSpan.FromSeconds(20), ct);
            }

            return found;
        }

        public Task<bool> InsertAsync(PreOrder order, CancellationToken ct) => inner.InsertAsync(order, ct);
        public Task<PreOrder?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct) => inner.GetByIdAsync(tenantId, id, ct);
        public Task<bool> ReplaceAsync(PreOrder order, int expectedVersion, CancellationToken ct) => inner.ReplaceAsync(order, expectedVersion, ct);
        public Task<(IReadOnlyList<PreOrder> Items, long Total)> ListAsync(Guid tenantId, PreOrderFilter filter, int skip, int take, CancellationToken ct)
            => inner.ListAsync(tenantId, filter, skip, take, ct);
        public Task<IReadOnlyList<(Guid TenantId, Guid Id)>> ListDueTransmissionRetriesAsync(long nowTicks, int take, CancellationToken ct)
            => inner.ListDueTransmissionRetriesAsync(nowTicks, take, ct);
        public Task<IReadOnlyList<(Guid TenantId, Guid Id)>> ListApprovedUntransmittedAsync(DateTimeOffset decidedBefore, int take, CancellationToken ct)
            => inner.ListApprovedUntransmittedAsync(decidedBefore, take, ct);
    }
}
