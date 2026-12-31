using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.Platform.McpServer.Tests;

/// <summary>
/// MOD-0024-FU04 — the tools over real JSON-RPC bodies, against Platform's contract samples. AC-5, AC-6, AC-9, AC-12, AC-14,
/// AC-15 (unknown argument), AC-16, AC-41 and AC-65, each on the MCP side.
/// </summary>
public sealed class WorkCenterReadToolsTests
{
    /// <summary>§3.1 — tool → the one Platform path it may ask (GET). The tests read the REGISTERED tools and look them up here.</summary>
    private static readonly Dictionary<string, Func<string, bool>> PathOfTool = new()
    {
        ["workcenter_get_reference"] = path => path == FakePlatform.Root + "/reference",
        ["workitem_search"] = path => path == FakePlatform.Root,
        ["workitem_get"] = path => path.StartsWith(FakePlatform.Root + "/", StringComparison.Ordinal)
            && Guid.TryParseExact(path[(FakePlatform.Root.Length + 1)..], "D", out _)
    };

    // ---- AC-5 ----

    [Fact]
    public async Task The_tool_list_is_exactly_the_snapshot_every_time()
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var first = (await server.RpcAsync("tools/list"))["tools"]!;
        var second = (await server.RpcAsync("tools/list"))["tools"]!;

        Assert.Equal(first.ToJsonString(), second.ToJsonString());
        var actual = first.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
        var snapshot = Path.Combine(AppContext.BaseDirectory, "Snapshots", "tools.json");
        var expected = File.Exists(snapshot) ? JsonNode.Parse(await File.ReadAllTextAsync(snapshot)) : null;
        var received = Path.Combine(AppContext.BaseDirectory, "tools.received.json");
        await File.WriteAllTextAsync(received, actual);
        Assert.True(JsonNode.DeepEquals(expected, first), $"The tool list changed. What was served is in {received}");
        Assert.Equal(
            ["workcenter_get_reference", "workitem_search", "workitem_get"],
            first.AsArray().Select(tool => (string)tool!["name"]!));
    }

    // ---- AC-6 ----

    [Fact]
    public async Task Every_registered_tool_with_every_combination_of_arguments_asks_only_its_own_path_with_GET()
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);
        var tools = (await server.RpcAsync("tools/list"))["tools"]!.AsArray();
        Assert.NotEmpty(tools);

        foreach (var tool in tools)
        {
            var name = (string)tool!["name"]!;
            Assert.True(PathOfTool.TryGetValue(name, out var isItsPath), $"§3.1 has no path for {name}.");
            foreach (var arguments in Combinations(tool["inputSchema"]!))
            {
                var before = platform.DataCalls.Count;
                var answer = await server.CallAsync(name, arguments);

                Assert.False(answer.IsError, answer.Text);
                var call = Assert.Single(platform.DataCalls.Skip(before));
                Assert.Equal("GET", call.Method);
                Assert.True(isItsPath(call.Path), $"{name} asked {call.Path}");
                Assert.Equal(
                    arguments.Where(pair => pair.Key != "id").ToDictionary(pair => pair.Key, pair => pair.Value is string[] several ? string.Join(',', several) : pair.Value.ToString()!),
                    call.Query);
            }
        }
    }

    private static IEnumerable<Dictionary<string, object>> Combinations(JsonNode schema)
    {
        var properties = schema["properties"]?.AsObject().ToList() ?? [];
        var required = schema["required"]?.AsArray().Select(item => (string)item!).ToHashSet() ?? [];
        for (var bits = 0; bits < 1 << properties.Count; bits++)
        {
            var chosen = properties.Where((_, index) => (bits & (1 << index)) != 0).ToList();
            if (required.All(name => chosen.Any(pair => pair.Key == name)))
            {
                yield return chosen.ToDictionary(pair => pair.Key, pair => Value(pair.Value!));
            }
        }
    }

    private static object Value(JsonNode property)
    {
        var kinds = property["type"] is JsonArray several ? several.Select(kind => (string)kind!) : [(string)property["type"]!];
        return (kinds.First(kind => kind != "null"), (string?)property["format"]) switch
        {
            ("integer", _) => 7,
            ("string", "uuid") => Guid.NewGuid(),
            ("string", _) => "deger",
            ("array", _) => new[] { "bir", "iki" },
            var other => throw new InvalidOperationException($"No value for {other}.")
        };
    }

    // ---- AC-65: the contract samples, both halves ----

    public static TheoryData<string, string, string> SampleCalls() => new()
    {
        { "reference", "workcenter_get_reference", "{}" },
        { "search", "workitem_search", """{"page_size":2,"cursor":"Ag8EAAAAAEAAgAAAAAAAAAGpoDJDZnF3uw","states":["pending_acceptance","in_progress"],"changed_since":"2026-12-05T10:00:00+03:00"}""" },
        { "get-done", "workitem_get", """{"id":"0f040000-0000-4000-8000-000000000005"}""" },
        { "get-cancelled", "workitem_get", """{"id":"0f040000-0000-4000-8000-000000000006"}""" }
    };

    [Theory]
    [MemberData(nameof(SampleCalls))]
    public async Task The_request_is_the_samples_request_and_the_answer_is_read_completely(string sampleName, string tool, string arguments)
    {
        var sample = ContractSample.Read(sampleName);
        await using var platform = await FakePlatform.StartAsync();
        platform.Data = context => FakePlatform.AnswerAsync(context, sample);
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var answer = await server.CallAsync(tool, JsonNode.Parse(arguments));

        var call = Assert.Single(platform.DataCalls);
        Assert.Equal((sample.Method, sample.Path), (call.Method, call.Path));
        Assert.Equal(sample.Query, call.Query);

        // Everything Platform said arrives in the tool's result; the cursors after each item stay inside.
        Assert.False(answer.IsError, answer.Text);
        var data = sample.Body["data"]!.DeepClone().AsObject();
        if (data["items"] is JsonArray entries)
        {
            data["items"] = new JsonArray([.. entries.Select(entry => entry!["item"]!.DeepClone())]);
        }

        var result = answer.Json.AsObject();
        Assert.True((bool)result["text_is_untrusted_data"]!);                                // AC-12
        Assert.True(JsonElement.DeepEquals(answer.Structured!.Value, JsonSerializer.Deserialize<JsonElement>(answer.Text)));
        result.Remove("text_is_untrusted_data");
        Assert.NotEmpty(result["text_fields"]!.AsArray());
        result.Remove("text_fields");
        Assert.True(JsonNode.DeepEquals(data, result), $"{data}\n---\n{result}");
    }

    [Fact]
    public async Task The_access_question_is_the_samples_request()
    {
        var sample = ContractSample.Read("access");
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        await server.RpcAsync("tools/list");

        var call = Assert.Single(platform.Calls);
        Assert.Equal((sample.Method, sample.Path), (call.Method, call.Path));
        Assert.Equal(sample.Query, call.Query);
    }

    public static TheoryData<string, string, bool> BrokenAnswers()
    {
        var rows = new TheoryData<string, string, bool>();
        foreach (var (tool, sample) in new[]
        {
            ("workcenter_get_reference", "reference"), ("workitem_search", "search"), ("workitem_get", "get-done")
        })
        {
            rows.Add(tool, sample, true);
            rows.Add(tool, sample, false);
        }

        return rows;
    }

    /// <summary>One more field, or one field less, at the deepest object that has one: an error, and the log names it.</summary>
    [Theory]
    [MemberData(nameof(BrokenAnswers))]
    public async Task A_field_that_is_unknown_or_missing_is_INTERNAL_ERROR_and_its_name_is_in_the_log(string tool, string sampleName, bool unknown)
    {
        var sample = ContractSample.Read(sampleName);
        var fields = Objects(sample.Body["data"]!).SelectMany(place => place.Fields.Select(field => (place.Path, field))).Distinct().ToList();
        Assert.NotEmpty(fields);
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);
        object arguments = tool == "workitem_get" ? new { id = Guid.NewGuid() } : new { };

        foreach (var (path, field) in fields)
        {
            var name = unknown ? "beklenmeyen_alan" : field;
            platform.Data = context => FakePlatform.AnswerAsync(context, sample.With(body =>
            {
                var place = At(body["data"]!, path);
                if (unknown)
                {
                    place[name] = "x";
                }
                else
                {
                    place.Remove(name);
                }
            }));

            var linesBefore = server.Logs.Lines.Count;
            var answer = await server.CallAsync(tool, arguments);

            Assert.True(answer.IsError, $"{path}/{name}: {answer.Text}");
            Assert.Equal("INTERNAL_ERROR", answer.Code);
            Assert.Contains(server.Logs.Lines.Skip(linesBefore), line => line.Contains($"'{name}'", StringComparison.Ordinal));
        }
    }

    private static IEnumerable<(string Path, IReadOnlyList<string> Fields)> Objects(JsonNode node, string path = "")
    {
        if (node is JsonObject branch)
        {
            yield return (path, [.. branch.Select(pair => pair.Key)]);
            foreach (var inner in branch.Where(pair => pair.Value is JsonObject or JsonArray)
                         .SelectMany(pair => Objects(pair.Value!, $"{path}/{pair.Key}")))
            {
                yield return inner;
            }
        }
        else if (node is JsonArray { Count: > 0 } list && list[0] is JsonObject first)
        {
            foreach (var inner in Objects(first, path + "/0"))
            {
                yield return inner;
            }
        }
    }

    private static JsonObject At(JsonNode node, string path)
        => path.Split('/', StringSplitOptions.RemoveEmptyEntries)
            .Aggregate(node, (place, step) => place is JsonArray list ? list[int.Parse(step, CultureInfo.InvariantCulture)]! : place[step]!)
            .AsObject();

    // ---- AC-9, AC-41, §4: error codes ----

    [Fact]
    public async Task Without_the_read_permission_every_registered_tool_answers_FORBIDDEN()
    {
        await using var platform = await FakePlatform.StartAsync();
        platform.Data = context => FakePlatform.AnswerAsync(context, ContractSample.Read("search-permission-denied"));
        await using var server = await McpServerHost.StartAsync(platform.Url);

        foreach (var tool in (await server.RpcAsync("tools/list"))["tools"]!.AsArray())
        {
            var answer = await server.CallAsync((string)tool!["name"]!, Combinations(tool["inputSchema"]!).First());
            Assert.True(answer.IsError);
            Assert.Equal("FORBIDDEN", answer.Code);
        }
    }

    [Fact]
    public async Task Not_found_is_the_same_text_byte_for_byte()
    {
        await using var platform = await FakePlatform.StartAsync();
        platform.Data = context => FakePlatform.AnswerAsync(context, ContractSample.Read("get-not-found"));
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var texts = new List<string>();
        for (var i = 0; i < 3; i++)
        {
            var answer = await server.CallAsync("workitem_get", new { id = Guid.NewGuid() });
            Assert.True(answer.IsError);
            Assert.Equal("NOT_FOUND", answer.Code);
            texts.Add(answer.Text);
        }

        Assert.Single(texts.Distinct());
    }

    [Theory]
    [InlineData("search-argument-invalid", "INVALID_ARGUMENT")]
    [InlineData("search-cursor-invalid", "INVALID_CURSOR")]
    public async Task Platforms_input_errors_keep_their_field_and_rule(string sampleName, string code)
    {
        var sample = ContractSample.Read(sampleName);
        await using var platform = await FakePlatform.StartAsync();
        platform.Data = context => FakePlatform.AnswerAsync(context, sample);
        await using var server = await McpServerHost.StartAsync(platform.Url);

        // The sample's own request: the value Platform refuses is passed on, not refused or corrected here.
        var arguments = sample.Query.ToDictionary(
            pair => pair.Key, pair => pair.Key == "page_size" ? int.Parse(pair.Value, CultureInfo.InvariantCulture) : (object)pair.Value);
        var answer = await server.CallAsync("workitem_search", arguments);

        Assert.Equal(sample.Query, Assert.Single(platform.DataCalls).Query);
        Assert.True(answer.IsError);
        Assert.Equal(code, answer.Code);
        Assert.Equal((string?)sample.Body["data"]!["field"], answer.Field);
        Assert.Equal((string?)sample.Body["data"]!["rule"], answer.Rule);
        Assert.All(sample.Query.Values, value => Assert.DoesNotContain($"\"{value}\"", answer.Text));
    }

    [Theory]
    [InlineData(400, null)]
    [InlineData(400, "BASKA_KOD")]
    [InlineData(401, null)]
    [InlineData(403, "TENANT_NOT_ALLOWED")]
    [InlineData(404, null)]
    [InlineData(404, "BASKA_KOD")]
    [InlineData(409, "TASK_NOT_FOUND")]
    [InlineData(429, "RATE_LIMITED")]   // without the time to wait
    [InlineData(500, null)]
    [InlineData(503, "BASKA_KOD")]
    public async Task An_answer_without_a_known_reason_code_is_INTERNAL_ERROR_and_the_log_names_the_code(int status, string? reasonCode)
    {
        await using var platform = await FakePlatform.StartAsync();
        platform.Data = context => FakePlatform.AnswerAsync(context, ContractSample.Read("search-argument-invalid").With(body =>
        {
            body["statusCode"] = status;
            body["reason_code"] = reasonCode;
            body["errors"] = new JsonArray("gizli ayrinti http://127.0.0.1:1");
        }) with { Status = status });
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var answer = await server.CallAsync("workitem_search");

        Assert.True(answer.IsError);
        Assert.Equal("INTERNAL_ERROR", answer.Code);
        var number = platform.DataCalls[0].RequestNumber;
        Assert.Contains(number, (string)answer.Json["message"]!);
        Assert.Null(answer.Field);
        Assert.DoesNotContain("ayrinti", answer.Text);
        Assert.Contains(server.Logs.Lines, line =>
            line.StartsWith("Error", StringComparison.Ordinal) && line.Contains(number, StringComparison.Ordinal)
            && line.Contains(reasonCode ?? "(none)", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Too_many_calls_is_RATE_LIMITED_with_the_seconds_to_wait()
    {
        await using var platform = await FakePlatform.StartAsync();
        platform.Data = context =>
        {
            context.Response.Headers.RetryAfter = "42";
            return FakePlatform.AnswerAsync(context, ContractSample.Read("search-rate-limited"));
        };
        await using var server = await McpServerHost.StartAsync(platform.Url);

        foreach (var tool in (await server.RpcAsync("tools/list"))["tools"]!.AsArray())
        {
            var answer = await server.CallAsync((string)tool!["name"]!, Combinations(tool["inputSchema"]!).First());
            Assert.True(answer.IsError);
            Assert.Equal(("RATE_LIMITED", "wait 42 seconds"), (answer.Code, answer.Rule));
        }
    }

    [Fact]
    public async Task A_call_that_was_not_recorded_is_AUDIT_UNAVAILABLE()
    {
        await using var platform = await FakePlatform.StartAsync();
        platform.Data = context => FakePlatform.AnswerAsync(context, ContractSample.Read("search-audit-unavailable"));
        await using var server = await McpServerHost.StartAsync(platform.Url);

        foreach (var tool in (await server.RpcAsync("tools/list"))["tools"]!.AsArray())
        {
            var answer = await server.CallAsync((string)tool!["name"]!, Combinations(tool["inputSchema"]!).First());
            Assert.True(answer.IsError);
            Assert.Equal("AUDIT_UNAVAILABLE", answer.Code);
        }
    }

    /// <summary>An empty list goes to Platform as it is: Platform refuses it. It is not turned into "no filter" here.</summary>
    [Fact]
    public async Task An_empty_state_list_is_sent_as_an_empty_value()
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        await server.CallAsync("workitem_search", new { states = Array.Empty<string>() });

        Assert.Equal(("states", ""), (Assert.Single(platform.DataCalls[0].Query).Key, platform.DataCalls[0].Query["states"]));
    }

    // ---- AC-15: names and kinds ----

    [Theory]
    [InlineData("workcenter_get_reference", """{"tenant_id":"0f040000-0000-4000-8000-000000000001"}""", "tenant_id")]
    [InlineData("workitem_search", """{"tenant_id":"0f040000-0000-4000-8000-000000000001"}""", "tenant_id")]
    [InlineData("workitem_search", """{"user_id":"0f040000-0000-4000-8000-000000000001","page_size":5}""", "user_id")]
    [InlineData("workitem_search", """{"Page_Size":5}""", "Page_Size")]
    [InlineData("workitem_search", """{"page_size":"5"}""", "page_size")]
    [InlineData("workitem_search", """{"page_size":2.5}""", "page_size")]
    [InlineData("workitem_search", """{"cursor":5}""", "cursor")]
    [InlineData("workitem_search", """{"states":"done"}""", "states")]
    [InlineData("workitem_search", """{"states":["done",5]}""", "states")]
    [InlineData("workitem_search", """{"changed_since":5}""", "changed_since")]
    [InlineData("workitem_get", """{"id":"0f040000-0000-4000-8000-000000000005","tenant_id":"x"}""", "tenant_id")]
    [InlineData("workitem_get", "{}", "id")]
    [InlineData("workitem_get", """{"id":null}""", "id")]
    [InlineData("workitem_get", """{"id":"../access"}""", "id")]
    [InlineData("workitem_get", """{"id":"reference"}""", "id")]
    public async Task An_argument_the_tool_does_not_have_or_of_the_wrong_kind_is_refused_and_Platform_is_not_asked(
        string tool, string arguments, string field)
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var answer = await server.CallAsync(tool, JsonNode.Parse(arguments));

        Assert.True(answer.IsError);
        Assert.Equal("INVALID_ARGUMENT", answer.Code);
        Assert.Equal(field, answer.Field);
        Assert.False(string.IsNullOrEmpty(answer.Rule));
        Assert.Empty(platform.DataCalls);
    }

    // ---- AC-14: size ----

    private const string Turkish = "ığüşöçİĞÜŞÖÇ ";

    private static string Text(int length, string start = "")
        => start + string.Concat(Enumerable.Repeat(Turkish, length))[..(length - start.Length)];

    [Fact]
    public async Task Sixty_full_items_are_all_read_once_and_every_result_stays_under_the_limit()
    {
        var full = ContractSample.Read("search").Body["data"]!["items"]!.AsArray()[1]!["item"]!;
        var items = Enumerable.Range(1, 60).Select(number =>
        {
            var item = full.DeepClone();
            item["id"] = $"0f040000-0000-4000-8000-{number:D12}";
            item["title"] = Text(200, $"{number:D2} ");
            foreach (var empty in item.AsObject().Where(pair => pair.Value is null).Select(pair => pair.Key).ToList())
            {
                item[empty] = "0f040000-0000-4000-8000-0000000000a2";
            }

            return item;
        }).ToList();
        await using var platform = await FakePlatform.StartAsync();
        platform.Data = context =>
        {
            var size = int.Parse(context.Request.Query["page_size"]!, CultureInfo.InvariantCulture);
            var after = context.Request.Query.TryGetValue("cursor", out var cursor) ? int.Parse(cursor!, CultureInfo.InvariantCulture) : 0;
            var page = items.Skip(after).Take(size).ToList();
            var body = ContractSample.Read("search").With(json =>
            {
                json["data"]!["items"] = new JsonArray([.. page.Select((item, index) => new JsonObject
                {
                    ["item"] = item.DeepClone(), ["cursor_after"] = $"{after + index + 1}"
                })]);
                json["data"]!["next_cursor"] = after + page.Count < items.Count ? $"{after + page.Count}" : null;
            });
            return FakePlatform.AnswerAsync(context, body);
        };
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var seen = new List<string>();
        string? next = null;
        var calls = 0;
        do
        {
            var answer = await server.CallAsync("workitem_search",
                next is null ? new { page_size = 25 } : new { page_size = 25, cursor = next });
            Assert.False(answer.IsError, answer.Text);
            Assert.True(answer.Text.Length + Unescaped(answer.Structured!.Value).Length < 20_000, $"{answer.Text.Length}");
            Assert.Contains(Turkish, answer.Text);
            Assert.DoesNotContain("\\u", answer.Text);
            var page = answer.Json["items"]!.AsArray();
            Assert.InRange(page.Count, 1, 25);
            seen.AddRange(page.Select(item => (string)item!["id"]!));
            next = (string?)answer.Json["next_cursor"];
        }
        while (next is not null && ++calls < 60);

        Assert.True(calls > 2, "The page must not have fitted, or this test measured nothing.");
        Assert.Equal(items.Select(item => (string)item["id"]!), seen);
    }

    [Fact]
    public async Task The_fullest_single_item_with_a_4000_character_description_fits()
    {
        await using var platform = await FakePlatform.StartAsync();
        platform.Data = context => FakePlatform.AnswerAsync(context, ContractSample.Read("get-done").With(body =>
        {
            var item = body["data"]!["item"]!;
            item["title"] = Text(200);
            item["description"] = Text(4000);
            item["cancelled_at"] = "2026-12-12T13:45:00+00:00";
            item["proposed_assignee_key"] = "0f040000-0000-4000-8000-0000000000a2";
        }));
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var answer = await server.CallAsync("workitem_get", new { id = Guid.NewGuid() });

        Assert.False(answer.IsError, answer.Text);
        Assert.Equal(Text(4000), (string?)answer.Json["item"]!["description"]);
        Assert.True(answer.Text.Length + Unescaped(answer.Structured!.Value).Length < 20_000);
        Assert.DoesNotContain("\\u", answer.Text);
    }

    /// <summary>The longest description Platform takes, in the texts whose written form is longer than they are.</summary>
    public static TheoryData<string, string> DescriptionsThatGrowWhenWritten() => new()
    {
        { "3.000 letters and 500 emoji", Text(3000) + string.Concat(Enumerable.Repeat("\U0001F600", 500)) },
        { "2.000 emoji", string.Concat(Enumerable.Repeat("\U0001F4CC", 2000)) },
        { "4.000 quotation marks", new string('"', 4000) },
        { "typed backslashes next to an emoji", "\\uD83D\\uDE00 \\\U0001F600\\" }
    };

    [Theory]
    [MemberData(nameof(DescriptionsThatGrowWhenWritten))]
    public async Task A_4000_character_description_fits_whatever_it_is_made_of_and_arrives_unchanged(string name, string description)
    {
        Assert.InRange(description.Length, 1, 4000);
        await using var platform = await FakePlatform.StartAsync();
        platform.Data = context => FakePlatform.AnswerAsync(context, ContractSample.Read("get-done").With(body =>
        {
            body["data"]!["item"]!["title"] = Text(200);
            body["data"]!["item"]!["description"] = description;
        }));
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var answer = await server.CallAsync("workitem_get", new { id = Guid.NewGuid() });

        Assert.False(answer.IsError, $"{name}: {answer.Text}");
        Assert.Equal(description, (string?)answer.Json["item"]!["description"]);
        Assert.Equal(description, answer.Structured!.Value.GetProperty("item").GetProperty("description").GetString());
        Assert.True(answer.Text.Length * 2 < 20_000, $"{name}: {answer.Text.Length}");
    }

    private static string Unescaped(JsonElement json) => JsonSerializer.Serialize(json, new JsonSerializerOptions
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    });

    // ---- AC-16: errors and logs ----

    [Fact]
    public async Task An_unexpected_error_reaches_the_client_only_as_a_number_and_the_logs_hold_no_token_text_or_argument()
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url, builder => builder.Services
            .AddHttpClient<PlatformAgentWorkClient>().AddHttpMessageHandler(() => new FailsOnSearch()));

        var broken = await server.CallAsync("workitem_search", new { cursor = "gizli-arac-girdisi" });
        var refused = await server.CallAsync("workitem_search", new { gizli_ad = "gizli-arac-girdisi" });
        var read = await server.CallAsync("workitem_get", new { id = Guid.Parse("0f040000-0000-4000-8000-0000000000fe") });

        Assert.True(broken.IsError);
        Assert.Equal("INTERNAL_ERROR", broken.Code);
        Assert.DoesNotContain("ayrinti", broken.Text);
        Assert.Equal("INVALID_ARGUMENT", refused.Code);
        Assert.False(read.IsError, read.Text);

        var number = platform.AccessCalls[0].RequestNumber;
        Assert.Contains(number, (string)broken.Json["message"]!);
        Assert.Contains(server.Logs.Lines, line => line.StartsWith("Error", StringComparison.Ordinal) && line.Contains(number, StringComparison.Ordinal));

        var item = ContractSample.Read("get-done").Body["data"]!["item"]!;
        foreach (var secret in new[]
        {
            McpServerHost.Token, "gizli-arac-girdisi", "gizli_ad", "ayrinti", "0000000000fe", (string)item["title"]!, (string)item["description"]!
        })
        {
            Assert.DoesNotContain(server.Logs.Lines, line => line.Contains(secret, StringComparison.OrdinalIgnoreCase));
        }
    }

    private sealed class FailsOnSearch : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => request.RequestUri!.AbsolutePath == FakePlatform.Root
                ? throw new InvalidOperationException("ayrinti: " + request.RequestUri)
                : base.SendAsync(request, cancellationToken);
    }

    [Fact]
    public async Task A_tool_that_does_not_exist_is_a_protocol_error_and_Platform_is_not_asked()
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var answer = await server.SendAsync(HttpMethod.Post, "/mcp",
            McpServerHost.Message("tools/call", new { name = "workitem_delete", arguments = new { } }));

        Assert.Equal(HttpStatusCode.OK, answer.Status);
        Assert.Contains("\"error\"", answer.Body);
        Assert.Empty(platform.DataCalls);
        Assert.Contains(server.Logs.Lines, line => line.Contains("does not exist", StringComparison.Ordinal));
    }
}
