using System.Net;
using Diten.Platform.Application.Features.Leave;
using Diten.Platform.Application.Tests.TimeEntry;
using Diten.Platform.Domain.Enums.Leave;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>MOD-0280-FU02 — the leave type endpoints on the real wire: rules, permissions and tenant isolation.</summary>
[Collection(LeaveMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class LeaveTypeHttpMongoTests(LeaveMongoFixture fixture) : LeaveScenario(fixture)
{
    // ── The happy path ──────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_type_is_created_edited_deactivated_and_activated()
    {
        var created = await Host.PostAsync(TypesPath, HrToken(),
            CreateBody("ANNUAL", ("labelText", "  Annual leave "), ("maxDaysPerRequest", 20.5m), ("carryOverLimitDays", 5m)));
        Assert.Equal(HttpStatusCode.Created, created.Status);
        var id = created.Data.GetProperty("id").GetGuid();
        var stored = await ReadAsync(id);
        Assert.Equal(
            (Tenant, "ANNUAL", "Annual leave", LeaveCategory.Annual, true, true, 20.5m, 5m, true, false, 1, Hr.ToString()),
            (stored.TenantId, stored.Code, stored.LabelText, stored.Category, stored.ReducesBalance, stored.RequiresApproval,
                stored.MaxDaysPerRequest, stored.CarryOverLimitDays, stored.IsActive, stored.HasEntitlements, stored.Version, stored.CreatedBy));

        var updated = await Host.PutAsync($"{TypesPath}/{id}", HrToken(), UpdateBody(("reducesBalance", false), ("requiresApproval", false)));
        Assert.Equal(HttpStatusCode.OK, updated.Status);
        stored = await ReadAsync(id);
        Assert.Equal(
            ("New label", false, false, null, null, 2, Hr.ToString()),
            (stored.LabelText, stored.ReducesBalance, stored.RequiresApproval, stored.MaxDaysPerRequest, stored.CarryOverLimitDays,
                stored.Version, stored.UpdatedBy));

        var deactivated = await Host.PostAsync($"{TypesPath}/{id}/deactivate", HrToken(), new { expectedVersion = 2 });
        Assert.Equal(HttpStatusCode.OK, deactivated.Status);
        Assert.False(deactivated.Data.GetProperty("isActive").GetBoolean());

        var activated = await Host.PostAsync($"{TypesPath}/{id}/activate", HrToken(), new { expectedVersion = 3 });
        Assert.Equal(HttpStatusCode.OK, activated.Status);
        Assert.Equal((true, 4), ((await ReadAsync(id)).IsActive, activated.Data.GetProperty("version").GetInt32()));
    }

    [Theory]
    [InlineData("activate", true)]
    [InlineData("deactivate", false)]
    public async Task A_type_already_in_the_wanted_state_answers_200_and_writes_nothing(string action, bool active)
    {
        var type = await SeedAsync("SAME_STATE", active: active);

        var answer = await Host.PostAsync($"{TypesPath}/{type.Id}/{action}", HrToken(), new { expectedVersion = 1 });
        Assert.Equal(HttpStatusCode.OK, answer.Status);

        // The version is checked before the shortcut.
        AssertRefused(
            await Host.PostAsync($"{TypesPath}/{type.Id}/{action}", HrToken(), new { expectedVersion = 7 }),
            HttpStatusCode.Conflict, LeaveReasonCodes.ConcurrencyConflict);

        Assert.Equal(1, (await ReadAsync(type.Id)).Version);
        Assert.DoesNotContain(Host.Audit.Requests, r => r.Metadata.ContainsKey(LeaveModule.EventKey));
    }

    // ── Category and unit ───────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("health")]
    [InlineData("Health")]
    [InlineData("4")]
    public async Task Health_category_is_refused_on_create_and_on_update(string category)
    {
        AssertRefused(
            await Host.PostAsync(TypesPath, HrToken(), CreateBody("HEALTHY", ("category", category))),
            HttpStatusCode.BadRequest, LeaveReasonCodes.TypeCategoryLocked);
        Assert.Empty(await RowsAsync());

        var type = await SeedAsync("SEEDED");
        AssertRefused(
            await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody(("category", category))),
            HttpStatusCode.BadRequest, LeaveReasonCodes.TypeCategoryLocked);
        Assert.Equal((LeaveCategory.Annual, 1), ((await ReadAsync(type.Id)).Category, (await ReadAsync(type.Id)).Version));
    }

    [Fact]
    public async Task A_stored_health_type_cannot_be_edited()
    {
        var type = await SeedAsync("SEEDED");
        // No code path writes one; this row is changed by hand.
        await Fixture.Database.GetCollection<BsonDocument>(PlatformCollections.LeaveTypes).UpdateOneAsync(
            Builders<BsonDocument>.Filter.Eq("_id", new BsonBinaryData(type.Id, GuidRepresentation.Standard)),
            Builders<BsonDocument>.Update.Set("Category", (int)LeaveCategory.Health));

        AssertRefused(
            await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody(("category", "health"))),
            HttpStatusCode.BadRequest, LeaveReasonCodes.TypeCategoryLocked);
        Assert.Equal((LeaveCategory.Health, "Label", 1),
            ((await ReadAsync(type.Id)).Category, (await ReadAsync(type.Id)).LabelText, (await ReadAsync(type.Id)).Version));
    }

    [Theory]
    [InlineData("day")]
    [InlineData("hour")]
    public async Task A_stored_hour_type_cannot_be_edited(string unit)
    {
        var type = await SeedAsync("SEEDED");
        await Fixture.Database.GetCollection<BsonDocument>(PlatformCollections.LeaveTypes).UpdateOneAsync(
            Builders<BsonDocument>.Filter.Eq("_id", new BsonBinaryData(type.Id, GuidRepresentation.Standard)),
            Builders<BsonDocument>.Update.Set("Unit", (int)LeaveUnit.Hour));

        AssertRefused(
            await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody(("unit", unit))),
            HttpStatusCode.BadRequest, LeaveReasonCodes.TypeUnitUnsupported);
        var stored = await ReadAsync(type.Id);
        Assert.Equal((LeaveUnit.Hour, "Label", 1), (stored.Unit, stored.LabelText, stored.Version));
    }

    [Theory]
    [InlineData("annual", LeaveCategory.Annual)]
    [InlineData("excuse", LeaveCategory.Excuse)]
    [InlineData("unpaid", LeaveCategory.Unpaid)]
    [InlineData("other", LeaveCategory.Other)]
    public async Task The_four_open_categories_are_accepted(string category, LeaveCategory expected)
    {
        var created = await Host.PostAsync(TypesPath, HrToken(), CreateBody("OPEN", ("category", category), ("reducesBalance", false)));

        Assert.Equal(HttpStatusCode.Created, created.Status);
        Assert.Equal(category, created.Data.GetProperty("category").GetString());
        Assert.Equal(expected, Assert.Single(await RowsAsync()).Category);
    }

    [Fact]
    public async Task Category_cannot_change()
    {
        var type = await SeedAsync("SEEDED");
        var bodies = new[]
        {
            UpdateBody(("category", "excuse")), UpdateBody(("category", "")), UpdateBody(("category", null)),
            UpdateBody(("category", "vacation")), Without(UpdateBody(), "category")
        };

        foreach (var body in bodies)
        {
            AssertRefused(
                await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), body),
                HttpStatusCode.BadRequest, LeaveReasonCodes.TypeCategoryLocked);
        }

        Assert.Equal(("Label", 1), ((await ReadAsync(type.Id)).LabelText, (await ReadAsync(type.Id)).Version));
    }

    [Fact]
    public async Task Unit_is_stored_as_day_and_hour_or_a_changed_unit_is_refused()
    {
        foreach (var unit in new[] { "hour", "Day", "", null })
        {
            AssertRefused(
                await Host.PostAsync(TypesPath, HrToken(), CreateBody("UNIT", ("unit", unit))),
                HttpStatusCode.BadRequest, LeaveReasonCodes.TypeUnitUnsupported);
        }

        AssertRefused(
            await Host.PostAsync(TypesPath, HrToken(), Without(CreateBody("UNIT"), "unit")),
            HttpStatusCode.BadRequest, LeaveReasonCodes.TypeUnitUnsupported);
        Assert.Empty(await RowsAsync());

        var created = await Host.PostAsync(TypesPath, HrToken(), CreateBody("UNIT"));
        var id = created.Data.GetProperty("id").GetGuid();
        Assert.Equal("day", created.Data.GetProperty("unit").GetString());

        // The document itself, not what the entity makes of it.
        var raw = await Fixture.Database.GetCollection<BsonDocument>(PlatformCollections.LeaveTypes)
            .Find(Builders<BsonDocument>.Filter.Eq("_id", new BsonBinaryData(id, GuidRepresentation.Standard))).SingleAsync();
        Assert.Equal((int)LeaveUnit.Day, raw["Unit"].AsInt32);

        foreach (var body in new[] { UpdateBody(("unit", "hour")), UpdateBody(("unit", null)), Without(UpdateBody(), "unit") })
        {
            AssertRefused(
                await Host.PutAsync($"{TypesPath}/{id}", HrToken(), body),
                HttpStatusCode.BadRequest, LeaveReasonCodes.TypeUnitUnsupported);
        }

        Assert.Equal(1, (await ReadAsync(id)).Version);
    }

    // ── Limits and labels ───────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Max_days_accepts_empty_half_and_365_and_refuses_0_0_3_14_3_and_365_5()
    {
        var number = 0;
        foreach (var days in new decimal?[] { null, 0.5m, 365m })
        {
            var created = await Host.PostAsync(TypesPath, HrToken(), CreateBody($"MAX_{++number}", ("maxDaysPerRequest", days)));
            Assert.Equal(HttpStatusCode.Created, created.Status);
            Assert.Equal(days, (await ReadAsync(created.Data.GetProperty("id").GetGuid())).MaxDaysPerRequest);
        }

        var type = await SeedAsync("SEEDED");
        foreach (var days in new[] { 0m, 0.3m, 14.3m, 365.5m, -1m })
        {
            AssertRefused(
                await Host.PostAsync(TypesPath, HrToken(), CreateBody("REFUSED", ("maxDaysPerRequest", days))),
                HttpStatusCode.BadRequest, LeaveReasonCodes.TypeMaxDaysInvalid);
            AssertRefused(
                await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody(("maxDaysPerRequest", days))),
                HttpStatusCode.BadRequest, LeaveReasonCodes.TypeMaxDaysInvalid);
        }

        Assert.Equal(4, (await RowsAsync()).Count);
        Assert.Equal(1, (await ReadAsync(type.Id)).Version);
    }

    [Fact]
    public async Task Unpaid_type_cannot_reduce_the_balance()
    {
        AssertRefused(
            await Host.PostAsync(TypesPath, HrToken(), CreateBody("UNPAID", ("category", "unpaid"))),
            HttpStatusCode.BadRequest, LeaveReasonCodes.TypeUnpaidReducesBalance);

        var type = await SeedAsync("SEEDED", category: LeaveCategory.Unpaid);
        AssertRefused(
            await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody(("category", "unpaid"))),
            HttpStatusCode.BadRequest, LeaveReasonCodes.TypeUnpaidReducesBalance);
        Assert.False(Assert.Single(await RowsAsync()).ReducesBalance);
    }

    [Theory]
    [InlineData("annual")]
    [InlineData("unpaid")]
    public async Task Reduces_balance_left_out_or_null_is_refused_and_never_read_as_false(string category)
    {
        var type = await SeedAsync("SEEDED", category: category == "annual" ? LeaveCategory.Annual : LeaveCategory.Unpaid);
        var was = type.ReducesBalance;
        foreach (var body in new Func<Dictionary<string, object?>, Dictionary<string, object?>>[]
                 {
                     body => Without(body, "reducesBalance"), body => { body["reducesBalance"] = null; return body; }
                 })
        {
            foreach (var answer in new[]
                     {
                         await Host.PostAsync(TypesPath, HrToken(), body(CreateBody("REFUSED", ("category", category)))),
                         await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), body(UpdateBody(("category", category))))
                     })
            {
                AssertRefused(answer, HttpStatusCode.BadRequest, LeaveReasonCodes.TypeUnpaidReducesBalance);
            }
        }

        var stored = Assert.Single(await RowsAsync());
        Assert.Equal(("Label", was, 1), (stored.LabelText, stored.ReducesBalance, stored.Version));
        Assert.DoesNotContain(Host.Audit.Requests, r => r.Metadata.ContainsKey(LeaveModule.EventKey));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task The_answer_to_a_missing_reduces_balance_names_the_field_and_is_not_the_unpaid_sentence(bool leftOut)
    {
        var body = CreateBody("REFUSED", ("reducesBalance", null));
        var missing = await Host.PostAsync(TypesPath, HrToken(), leftOut ? Without(body, "reducesBalance") : body);
        var unpaid = await Host.PostAsync(TypesPath, HrToken(), CreateBody("REFUSED", ("category", "unpaid")));

        // One code for both, so the rest of the answer has to tell them apart.
        AssertRefused(missing, HttpStatusCode.BadRequest, LeaveReasonCodes.TypeUnpaidReducesBalance);
        AssertRefused(unpaid, HttpStatusCode.BadRequest, LeaveReasonCodes.TypeUnpaidReducesBalance);
        // The platform's answer has no field of its own for the property name; the sentence carries it.
        Assert.StartsWith("reducesBalance is required", DetailOf(missing));
        Assert.NotEqual(DetailOf(unpaid), DetailOf(missing));
        Assert.DoesNotContain("unpaid", DetailOf(missing), StringComparison.OrdinalIgnoreCase);
    }

    private static string DetailOf(ApiResult answer)
        => System.Text.Json.JsonDocument.Parse(answer.Body).RootElement.GetProperty("detail").GetString()!;

    [Fact]
    public async Task Requires_approval_left_out_means_true_on_create_and_on_update()
    {
        var created = await Host.PostAsync(TypesPath, HrToken(), CreateBody("APPROVED"));
        var id = created.Data.GetProperty("id").GetGuid();
        Assert.True((await ReadAsync(id)).RequiresApproval);

        await Host.PutAsync($"{TypesPath}/{id}", HrToken(), UpdateBody(("requiresApproval", false)));
        Assert.False((await ReadAsync(id)).RequiresApproval);

        await Host.PutAsync($"{TypesPath}/{id}", HrToken(), UpdateBody(("expectedVersion", 2)));
        Assert.True((await ReadAsync(id)).RequiresApproval); // not the stored false
    }

    [Fact]
    public async Task A_carry_over_limit_needs_a_type_that_reduces_the_balance()
    {
        var type = await SeedAsync("SEEDED");
        foreach (var (days, reduces) in new[] { (5m, false), (0.3m, true), (365.5m, true), (-0.5m, true) })
        {
            AssertRefused(
                await Host.PostAsync(TypesPath, HrToken(),
                    CreateBody("REFUSED", ("carryOverLimitDays", days), ("reducesBalance", reduces))),
                HttpStatusCode.BadRequest, LeaveReasonCodes.TypeCarryOverLimitInvalid);
            AssertRefused(
                await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(),
                    UpdateBody(("carryOverLimitDays", days), ("reducesBalance", reduces))),
                HttpStatusCode.BadRequest, LeaveReasonCodes.TypeCarryOverLimitInvalid);
        }

        Assert.Equal(1, Assert.Single(await RowsAsync()).Version);
    }

    [Fact]
    public async Task A_label_is_required_and_at_most_200_characters()
    {
        var type = await SeedAsync("SEEDED");
        foreach (var (label, code) in new[]
                 {
                     ((string?)null, LeaveReasonCodes.TypeLabelRequired),
                     ("   ", LeaveReasonCodes.TypeLabelRequired),
                     (new string('x', 201), LeaveReasonCodes.TypeLabelTooLong)
                 })
        {
            AssertRefused(
                await Host.PostAsync(TypesPath, HrToken(), CreateBody("REFUSED", ("labelText", label))), HttpStatusCode.BadRequest, code);
            AssertRefused(
                await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody(("labelText", label))), HttpStatusCode.BadRequest, code);
        }

        Assert.Equal("Label", Assert.Single(await RowsAsync()).LabelText);
    }

    // ── The code ────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_code_outside_the_pattern_is_refused_and_never_raised_to_capitals()
    {
        foreach (var code in new[] { "annual", "A", "A-B", "" })
        {
            AssertRefused(
                await Host.PostAsync(TypesPath, HrToken(), CreateBody(code)), HttpStatusCode.BadRequest, LeaveReasonCodes.TypeCodeInvalid);
        }

        Assert.Empty(await RowsAsync());
    }

    [Fact]
    public async Task A_used_code_is_409_and_writes_nothing_and_is_free_in_another_tenant()
    {
        await SeedAsync("USED");

        AssertRefused(
            await Host.PostAsync(TypesPath, HrToken(), CreateBody("USED", ("labelText", "Second"))),
            HttpStatusCode.Conflict, LeaveReasonCodes.TypeCodeDuplicate);
        Assert.Equal("Label", Assert.Single(await RowsAsync()).LabelText);

        Assert.Equal(HttpStatusCode.Created, (await Host.PostAsync(TypesPath, HrToken(OtherTenant), CreateBody("USED"))).Status);
    }

    [Fact]
    public async Task Of_two_creates_at_once_with_one_code_exactly_one_is_stored()
    {
        var answers = await Task.WhenAll(Enumerable.Range(0, 4)
            .Select(_ => Host.PostAsync(TypesPath, HrToken(), CreateBody("RACED"))));

        Assert.Single(answers, a => a.Status == HttpStatusCode.Created);
        // A loser either met the index or lost the write itself; no other answer is right.
        Assert.All(answers.Where(a => a.Status != HttpStatusCode.Created), a =>
        {
            Assert.Equal(HttpStatusCode.Conflict, a.Status);
            Assert.True(a.ReasonCode is LeaveReasonCodes.TypeCodeDuplicate or LeaveReasonCodes.ConcurrencyConflict, a.ToString());
        });
        Assert.Single(await RowsAsync());
    }

    [Fact]
    public async Task A_code_cannot_change_but_may_be_left_out_or_repeated()
    {
        var type = await SeedAsync("SEEDED");

        AssertRefused(
            await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody(("code", "OTHER"))),
            HttpStatusCode.BadRequest, LeaveReasonCodes.TypeCodeImmutable);
        Assert.Equal(1, (await ReadAsync(type.Id)).Version);

        Assert.Equal(HttpStatusCode.OK, (await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody())).Status);
        Assert.Equal(HttpStatusCode.OK,
            (await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody(("code", "SEEDED"), ("expectedVersion", 2)))).Status);
        Assert.Equal("SEEDED", (await ReadAsync(type.Id)).Code);
    }

    // ── The version and the body ────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("update")]
    [InlineData("activate")]
    [InlineData("deactivate")]
    public async Task An_old_an_empty_and_a_missing_version_are_409(string command)
    {
        var type = await SeedAsync("SEEDED", active: command != "activate");

        foreach (var body in new[]
                 {
                     UpdateBody(("expectedVersion", 0)), UpdateBody(("expectedVersion", 2)),
                     UpdateBody(("expectedVersion", null)), Without(UpdateBody(), "expectedVersion")
                 })
        {
            var answer = command == "update"
                ? await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), body)
                : await Host.PostAsync($"{TypesPath}/{type.Id}/{command}", HrToken(),
                    body.Where(p => p.Key == "expectedVersion").ToDictionary(p => p.Key, p => p.Value));
            AssertRefused(answer, HttpStatusCode.Conflict, LeaveReasonCodes.ConcurrencyConflict);
        }

        Assert.False(await WasWrittenAsync(command));
    }

    [Theory]
    [MemberData(nameof(WriteCommands))]
    public async Task An_empty_a_null_and_a_missing_body_are_refused_and_never_500(string command)
    {
        var type = await SeedAsync("SEEDED", active: command != "activate");
        var (method, path) = command switch
        {
            "create" => (HttpMethod.Post, TypesPath),
            "update" => (HttpMethod.Put, $"{TypesPath}/{type.Id}"),
            _ => (HttpMethod.Post, $"{TypesPath}/{type.Id}/{command}")
        };

        var empty = await Host.SendAsync(method, path, HrToken(), "{}");
        if (command is "create" or "update")
        {
            AssertRefused(empty, HttpStatusCode.BadRequest,
                command == "create" ? LeaveReasonCodes.TypeCodeInvalid : LeaveReasonCodes.TypeLabelRequired);
        }
        else
        {
            AssertRefused(empty, HttpStatusCode.Conflict, LeaveReasonCodes.ConcurrencyConflict);
        }

        // The framework's own answers, before any leave code runs: no leave reason code. A request with neither a body nor a
        // content type is refused for the missing type.
        foreach (var (json, status) in new[]
                 {
                     ("null", HttpStatusCode.BadRequest), ("", HttpStatusCode.BadRequest),
                     ((string?)null, HttpStatusCode.UnsupportedMediaType)
                 })
        {
            var answer = await Host.SendAsync(method, path, HrToken(), json);
            Assert.True(answer.Status == status, answer.ToString());
            Assert.Null(answer.ReasonCode);
        }

        Assert.Equal(1, Assert.Single(await RowsAsync()).Version);
    }

    // ── Permissions ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Read_and_create_keys_list_active_types_and_get_403_on_every_manage_endpoint()
    {
        var active = await SeedAsync("ACTIVE");
        var inactive = await SeedAsync("INACTIVE", active: false);
        var token = EmployeeToken();

        var list = await Host.GetAsync(TypesPath, token);
        Assert.Equal(HttpStatusCode.OK, list.Status);
        Assert.Equal(["ACTIVE"], Codes(list));
        Assert.Equal(1, list.Data.GetProperty("totalCount").GetInt32());
        Assert.Equal(HttpStatusCode.OK, (await Host.GetAsync($"{TypesPath}/{active.Id}", token)).Status);
        AssertRefused(await Host.GetAsync($"{TypesPath}/{inactive.Id}", token), HttpStatusCode.NotFound, LeaveReasonCodes.TypeNotFound);

        var manage = new[]
        {
            await Host.PostAsync(TypesPath, token, CreateBody("CREATED")),
            await Host.PutAsync($"{TypesPath}/{active.Id}", token, UpdateBody()),
            await Host.PostAsync($"{TypesPath}/{inactive.Id}/activate", token, new { expectedVersion = 1 }),
            await Host.PostAsync($"{TypesPath}/{active.Id}/deactivate", token, new { expectedVersion = 1 })
        };
        Assert.All(manage, answer => Assert.Equal(HttpStatusCode.Forbidden, answer.Status));
        Assert.All(await RowsAsync(), row => Assert.Equal(1, row.Version));
        Assert.Equal(2, (await RowsAsync()).Count);
    }

    [Fact]
    public async Task The_manage_key_shows_inactive_types_in_pages_by_code()
    {
        await SeedAsync("C_TYPE");
        var inactive = await SeedAsync("B_TYPE", active: false);
        await SeedAsync("A_TYPE");

        Assert.Equal(["A_TYPE", "B_TYPE", "C_TYPE"], Codes(await Host.GetAsync(TypesPath, HrToken())));
        Assert.Equal(["C_TYPE"], Codes(await Host.GetAsync($"{TypesPath}?page=2&pageSize=2", HrToken())));
        Assert.Equal(HttpStatusCode.OK, (await Host.GetAsync($"{TypesPath}/{inactive.Id}", HrToken())).Status);

        var tooMany = await Host.GetAsync($"{TypesPath}?page=0&pageSize=5000", HrToken());
        Assert.Equal((1, 100), (tooMany.Data.GetProperty("page").GetInt32(), tooMany.Data.GetProperty("pageSize").GetInt32()));
        Assert.Empty(Codes(await Host.GetAsync($"{TypesPath}?page={int.MaxValue}&pageSize=100", HrToken())));
    }

    [Fact]
    public async Task Without_a_token_no_tenant_is_known_and_without_the_endpoints_key_it_is_403()
    {
        // The platform resolves the tenant before it authorizes, so an anonymous request already stops there.
        var anonymous = await Host.SendAsync(HttpMethod.Get, TypesPath, null, null);
        Assert.Equal(HttpStatusCode.BadRequest, anonymous.Status);
        Assert.Contains("Missing Tenant", anonymous.Body);
        Assert.Equal(HttpStatusCode.Forbidden, (await Host.GetAsync(TypesPath, Host.Token(Hr, Tenant, "leave.requests.create"))).Status);
        // The manage key alone does not open the read endpoints: each endpoint asks for its own key.
        Assert.Equal(HttpStatusCode.Forbidden, (await Host.GetAsync(TypesPath, Host.Token(Hr, Tenant, LeavePermissions.TypesManage))).Status);
    }

    // ── Tenants ─────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Another_tenants_type_is_404_with_the_same_body_as_an_unknown_one()
    {
        var foreign = await SeedAsync("FOREIGN", OtherTenant);
        var calls = new Func<Guid, Task<ApiResult>>[]
        {
            id => Host.GetAsync($"{TypesPath}/{id}", HrToken()),
            id => Host.PutAsync($"{TypesPath}/{id}", HrToken(), UpdateBody()),
            id => Host.PostAsync($"{TypesPath}/{id}/activate", HrToken(), new { expectedVersion = 1 }),
            id => Host.PostAsync($"{TypesPath}/{id}/deactivate", HrToken(), new { expectedVersion = 1 })
        };

        foreach (var call in calls)
        {
            var other = await call(foreign.Id);
            var unknown = await call(Guid.NewGuid());
            AssertRefused(other, HttpStatusCode.NotFound, LeaveReasonCodes.TypeNotFound);
            Assert.Equal(WithoutCorrelation(unknown), WithoutCorrelation(other));
        }

        var stored = await ReadAsync(foreign.Id);
        Assert.Equal(("Label", true, 1), (stored.LabelText, stored.IsActive, stored.Version));
    }

    [Fact]
    public async Task Each_tenant_lists_its_own_types_and_a_tenant_id_in_the_body_is_ignored()
    {
        await SeedAsync("FOREIGN", OtherTenant);

        var created = await Host.PostAsync(TypesPath, HrToken(), CreateBody("OWN", ("tenantId", OtherTenant)));
        Assert.Equal(HttpStatusCode.Created, created.Status);

        Assert.Equal(Tenant, (await ReadAsync(created.Data.GetProperty("id").GetGuid())).TenantId);
        Assert.Equal(["OWN"], Codes(await Host.GetAsync(TypesPath, HrToken())));
        Assert.Equal(["FOREIGN"], Codes(await Host.GetAsync(TypesPath, HrToken(OtherTenant))));
    }

    private static List<string?> Codes(ApiResult list)
        => list.Data.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("code").GetString()).ToList();

    /// <summary>The answer without the one value that differs in every request.</summary>
    private static string WithoutCorrelation(ApiResult answer)
        => System.Text.RegularExpressions.Regex.Replace(answer.Body, @"[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}", "id");
}
