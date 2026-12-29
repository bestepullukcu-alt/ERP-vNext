using System.Text.Json;
using Diten.CrmService.Api.Controllers.CRM;
using Diten.CrmService.Api.Models.CRM;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.PlannedVisit;
using Diten.CrmService.Application.Features.PlannedVisit.Commands;
using Diten.CrmService.Application.Features.PlannedVisit.Contract;
using Diten.CrmService.Application.Features.PlannedVisit.ExtraProducts;
using Diten.CrmService.Application.Features.PlannedVisit.Handlers.QueryHandlers;
using Diten.CrmService.Application.Features.PlannedVisit.Queries;
using Diten.CrmService.Application.Tests.VisitScope;
using Diten.CrmService.Domain.Entities;
using MediatR;
using Xunit;
using PlannedVisitEntity = Diten.CrmService.Domain.Entities.PlannedVisit;

namespace Diten.CrmService.Application.Tests.PlannedVisit;

/// <summary>
/// WP-VW-W4-FIX-g (AC-1, AC-2) — the visit depth on the PRODUCTION controller, create handler, reads and Mongo class map:
/// a light unplanned visit is stored light and the list and the detail say so, a visit without the field reads full; light
/// without <c>unplanned</c> and an unknown depth are 400 with their codes; the extra-products command never changes it.
/// </summary>
public sealed partial class VwW4FixEExtraProductsTests
{
    private static readonly JsonSerializerOptions DepthJson = new(JsonSerializerDefaults.Web); // = AddControllers()' default

    [Fact]
    public async Task FixG_AC1_a_light_unplanned_visit_is_stored_light_and_the_list_and_the_detail_read_light()
    {
        var w = new World();
        var doctor = w.SeedContact();
        // the body as the client sends it → the production controller → the production handler
        var request = JsonSerializer.Deserialize<CreatePlannedVisitRequest>($$"""
            { "visitCode": "UNP-G1", "targetType": "contact", "targetId": "{{doctor:D}}", "plannedDate": "{{TodayIso}}", "resourceId": "{{Rep}}",
              "resourceType": "person", "visitPurpose": "medical-visit", "visitType": "field-visit", "unplanned": true, "visitDepth": "light" }
            """, DepthJson)!;
        var send = new SendTo<Guid>(command => w.Create().Handle((CreatePlannedVisitCommand)command, default));
        await new PlannedVisitsController(send).Create(request, default);
        Assert.Equal(201, send.Response!.StatusCode);

        var light = Assert.Single(w.Plans.Items);
        Assert.Equal(PlannedVisitDepths.Light, light.VisitDepth);
        w.Plans.Items[0] = DepthThroughMongo(light);

        Assert.Equal(201, (await w.Create().Handle(Unplanned(w.SeedContact(), "contact"), default)).StatusCode); // no field = full
        Assert.Equal(201, (await w.Create().Handle(Unplanned(w.SeedContact(), "contact") with { VisitDepth = "full" }, default)).StatusCode);
        Assert.All(w.Plans.Items.Skip(1), full => Assert.Null(full.VisitDepth)); // F-1: full is stored as "no field"

        var tenant = new Diten.CrmService.Application.Common.TenantContext();
        tenant.SetTenant(TenantA);
        var names = new VisitTargetNameReader(w.Accounts, w.Contacts);
        var list = (await new ListPlannedVisitsHandler(tenant, w.Plans, new TestCallerScope(Rep), names)
            .Handle(new ListPlannedVisitsQuery(null, null, null, null, null, null, null, null, null, false), default)).Data!;
        Assert.Equal(new[] { "full", "full", "light" }, list.Items.Select(DepthOnTheWire).OrderBy(x => x));
        Assert.Equal("light", DepthOnTheWire(list.Items.Single(i => i.PlannedVisitId == light.Id)));
        var get = new GetPlannedVisitByIdHandler(tenant, w.Plans, new TestCallerScope(Rep), names);
        Assert.Equal("light", DepthOnTheWire((await get.Handle(new GetPlannedVisitByIdQuery(light.Id), default)).Data!));
        Assert.Equal("full", DepthOnTheWire((await get.Handle(new GetPlannedVisitByIdQuery(w.Plans.Items[1].Id), default)).Data!));
    }

    [Fact]
    public async Task FixG_AC2_light_needs_an_unplanned_visit_and_an_unknown_depth_is_refused()
    {
        var w = new World();
        var doctor = w.SeedContact();

        var planned = await w.Create().Handle(Unplanned(doctor, "contact") with { Unplanned = false, PlanStatus = "draft", VisitDepth = "light" }, default);
        AssertCode(planned, 400, "planned_visit_depth_unplanned_only");
        AssertCode(await w.Create().Handle(Unplanned(doctor, "contact") with { VisitDepth = "quick" }, default), 400, "planned_visit_depth_invalid");
        AssertCode(await w.Create().Handle(Unplanned(doctor, "contact") with { Unplanned = false, PlanStatus = "draft", VisitDepth = "quick" }, default),
            400, "planned_visit_depth_invalid");
        Assert.Empty(w.Plans.Items);
        Assert.Contains(PlannedVisitErrorCodes.DepthInvalid, PlannedVisitErrorCodes.All);
        Assert.Contains(PlannedVisitErrorCodes.DepthUnplannedOnly, PlannedVisitErrorCodes.All);

        // full is allowed on a planned create: nothing changes for it
        Assert.Equal(201, (await w.Create().Handle(Unplanned(doctor, "contact") with { Unplanned = false, PlanStatus = "draft", VisitDepth = "full" }, default)).StatusCode);
    }

    [Theory]
    [InlineData(" LIGHT ", "light", "light")]
    [InlineData(" Full ", null, "full")]
    public async Task FixG_F8b_the_depth_is_stored_trimmed_and_in_lower_case(string sent, string? stored, string read)
    {
        var w = new World();
        Assert.Equal(201, (await w.Create().Handle(Unplanned(w.SeedContact(), "contact") with { VisitDepth = sent }, default)).StatusCode);
        var plan = Assert.Single(w.Plans.Items);
        Assert.Equal((stored, read), (plan.VisitDepth, PlannedVisitDepths.Of(plan)));
    }

    /// <summary>F-1 — what the create command writes, as the RAW document of a real Mongo: only a short visit carries the field.</summary>
    [Fact]
    public async Task FixG_F1_on_a_real_mongo_only_a_short_visit_document_carries_the_depth()
    {
        var w = new World();
        foreach (var depth in new[] { null, "full", "light" })
        {
            Assert.Equal(201, (await w.Create().Handle(Unplanned(w.SeedContact(), "contact") with { VisitDepth = depth }, default)).StatusCode);
        }

        using var mongo = new FixGMongo();
        foreach (var plan in w.Plans.Items) await mongo.Plans.InsertAsync(plan, default);

        var raw = mongo.Raw("planned_visits");
        Assert.Equal(3, raw.Count);
        for (var i = 0; i < 3; i++)
        {
            var plan = w.Plans.Items[i];
            var document = raw.Single(d => d["VisitCode"] == plan.VisitCode && d["TargetId"] == plan.TargetId.ToString("D"));
            Assert.Equal(i == 2, document.Contains("VisitDepth"));
            var read = (await mongo.Plans.GetByIdAsync(TenantA, plan.Id, default))!;
            Assert.Equal(i == 2 ? "light" : "full", PlannedVisitDepths.Of(read));
            Assert.True(await mongo.Plans.ReplaceAsync(read, read.Version, default)); // a later write adds no field either
        }

        Assert.Equal("light", Assert.Single(mongo.Raw("planned_visits"), d => d.Contains("VisitDepth"))["VisitDepth"].AsString);
    }

    [Fact]
    public async Task FixG_K_g3_the_extra_products_command_keeps_the_depth()
    {
        var w = new World();
        Assert.Equal(201, (await w.Create().Handle(Unplanned(w.SeedContact(), "contact") with { VisitDepth = "light" }, default)).StatusCode);
        var plan = w.Plans.Items.Single();

        Assert.True((await w.Extra().Handle(Cmd(plan.Id, (Guid.NewGuid(), null)), default)).IsSuccessful);

        Assert.Equal(PlannedVisitDepths.Light, w.Plans.Items.Single().VisitDepth);
        Assert.Single(w.Plans.Items.Single().ContentItems);
    }

    /// <summary>The depth as the client sees it (<c>visitDepth</c>, always full or light).</summary>
    private static string DepthOnTheWire(object dto)
        => JsonSerializer.SerializeToElement(dto, dto.GetType(), DepthJson).GetProperty("visitDepth").GetString()!;

    /// <summary>Through the production Mongo class map; a document without the field (written before FIX-g) reads full.</summary>
    private static PlannedVisitEntity DepthThroughMongo(PlannedVisitEntity plan)
    {
        Diten.CrmService.Persistence.DependencyInjection.EnsureClassMapsForTests();
        var doc = MongoDB.Bson.BsonExtensionMethods.ToBsonDocument(plan);
        var old = doc.DeepClone().AsBsonDocument;
        Assert.True(old.Contains("VisitDepth"));
        old.Remove("VisitDepth");
        Assert.Equal(PlannedVisitDepths.Full, PlannedVisitDepths.Of(MongoDB.Bson.Serialization.BsonSerializer.Deserialize<PlannedVisitEntity>(old)));
        return MongoDB.Bson.Serialization.BsonSerializer.Deserialize<PlannedVisitEntity>(doc);
    }

    private sealed class SendTo<T>(Func<object, Task<Response<T>>> handle) : IMediator
    {
        public Response<T>? Response { get; private set; }

        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            Response = await handle(request);
            return (TResponse)(object)Response;
        }

        public Task<object?> Send(object request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest => throw new NotSupportedException();
        public Task Publish(object notification, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default) where TNotification : INotification => Task.CompletedTask;
        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
