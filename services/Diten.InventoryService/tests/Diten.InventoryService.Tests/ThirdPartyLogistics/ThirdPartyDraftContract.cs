using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Diten.InventoryService.Tests.TestInfrastructure;
using Json.Schema;

namespace Diten.InventoryService.Tests.ThirdPartyLogistics;

/// <summary>
/// Pack AC-1 — the 3PL-BUNDLE v1 DRAFT (<c>docs/analysis/contracts/drafts/3pl-bundle-v1-proposal.md</c>) turned into JSON Schema 2020-12 in
/// the test project (the MOD-0181 / MOD-0180 / MOD-0182 draft-contract pattern; the draft file itself is not changed by tests). Derived
/// member by member from draft §1 (unwrapped success body, the <c>Error</c> envelope, NO JSON null, uuid / date-time formats) and §3.1 –
/// §3.4. Every object is CLOSED and every enum is the draft's list: a member or a value the draft does not name — or a required member that
/// is missing — turns the call red. There is no schema member for a secret value, a reference, a stock figure, or a business partner's
/// address, contact or tax number: a production DTO that grew one is a contract violation.
/// </summary>
public static class ThirdPartyDraftContract
{
    public const string DraftPath = "docs/analysis/contracts/drafts/3pl-bundle-v1-proposal.md";

    public const string Error = "Error";
    public const string AuthError = "AuthError";
    public const string Partner = "ThirdPartyPartner";
    public const string PartnerPage = "ThirdPartyPartnerPage";
    public const string Channel = "ThirdPartyChannel";
    public const string ChannelPage = "ThirdPartyChannelPage";
    public const string Mapping = "ThirdPartyMapping";
    public const string MappingPage = "ThirdPartyMappingPage";

    private const string Defs = """
    {
      "Uuid": { "type": "string", "format": "uuid" },
      "Text": { "type": "string", "minLength": 1 },
      "DateTime": { "type": "string", "format": "date-time", "pattern": "Z$" },
      "Reason": { "type": "string", "minLength": 10, "maxLength": 500 },
      "ContractVersion": { "const": "v1" },
      "Error": {
        "type": "object", "additionalProperties": false, "required": ["error", "contractVersion"],
        "properties": {
          "error": {
            "type": "object", "additionalProperties": false, "required": ["code", "message", "correlationId"],
            "properties": {
              "code": { "type": "string", "pattern": "^[A-Z][A-Z0-9_]+$" }, "message": { "type": "string", "minLength": 1 },
              "details": { "type": "object" }, "correlationId": { "$ref": "#/$defs/Uuid" }
            }
          },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "AuthError": {
        "type": "object", "additionalProperties": false, "required": ["error", "contractVersion"],
        "properties": {
          "error": {
            "type": "object", "additionalProperties": false,
            "properties": { "code": { "type": "string" }, "message": { "type": "string" }, "details": { "type": "object" }, "correlationId": { "$ref": "#/$defs/Uuid" } }
          },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "ThirdPartyWarehouse": {
        "type": "object", "additionalProperties": false, "required": ["warehouseId", "locationRule"],
        "properties": {
          "warehouseId": { "$ref": "#/$defs/Uuid" }, "warehouseCode": { "$ref": "#/$defs/Text" }, "warehouseName": { "$ref": "#/$defs/Text" },
          "locationRule": { "enum": ["Valid", "NoStockLocation", "MultipleStockLocations"] }, "stockLocationId": { "$ref": "#/$defs/Uuid" }
        },
        "if": { "properties": { "locationRule": { "const": "Valid" } } },
        "then": { "required": ["stockLocationId"] },
        "else": { "not": { "required": ["stockLocationId"] } }
      },
      "ThirdPartyThresholds": {
        "type": "object", "additionalProperties": false,
        "required": ["shipmentConfirmMaxMinutes", "receiptConfirmMaxMinutes", "stockReportMaxAgeHours", "errorRateTargetPercent"],
        "properties": {
          "shipmentConfirmMaxMinutes": { "type": "integer", "minimum": 5, "maximum": 2880 },
          "receiptConfirmMaxMinutes": { "type": "integer", "minimum": 5, "maximum": 10080 },
          "stockReportMaxAgeHours": { "type": "integer", "minimum": 1, "maximum": 168 },
          "stockReportExpectedLocalTime": { "type": "string", "pattern": "^([01][0-9]|2[0-3]):[0-5][0-9]$" },
          "errorRateTargetPercent": { "type": "number", "minimum": 0, "maximum": 100 }
        }
      },
      "ThirdPartyPartnerBody": {
        "type": "object",
        "required": ["partnerId", "businessPartnerId", "partnerCode", "warehouses", "responsibleUserId", "status", "thresholds", "createdBy", "createdByName",
                     "createdAt", "version", "contractVersion"],
        "properties": {
          "partnerId": { "$ref": "#/$defs/Uuid" }, "businessPartnerId": { "$ref": "#/$defs/Uuid" }, "partnerCode": { "$ref": "#/$defs/Text" },
          "displayName": { "$ref": "#/$defs/Text" }, "masterData": { "enum": ["Available", "Unavailable"] },
          "warehouses": { "type": "array", "minItems": 1, "maxItems": 20, "items": { "$ref": "#/$defs/ThirdPartyWarehouse" } },
          "responsibleUserId": { "$ref": "#/$defs/Uuid" }, "responsibleUserName": { "type": "string", "minLength": 1, "maxLength": 120 },
          "contractNote": { "type": "string", "minLength": 1, "maxLength": 2000 },
          "status": { "enum": ["Active", "Suspended"] },
          "statusReason": { "$ref": "#/$defs/Reason" }, "statusChangedAt": { "$ref": "#/$defs/DateTime" }, "statusChangedBy": { "$ref": "#/$defs/Uuid" },
          "thresholds": { "$ref": "#/$defs/ThirdPartyThresholds" },
          "createdBy": { "$ref": "#/$defs/Uuid" }, "createdByName": { "$ref": "#/$defs/Text" }, "createdAt": { "$ref": "#/$defs/DateTime" },
          "updatedAt": { "$ref": "#/$defs/DateTime" },
          "version": { "type": "integer", "minimum": 1 }, "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "ThirdPartyPartner": { "$ref": "#/$defs/ThirdPartyPartnerBody", "unevaluatedProperties": false },
      "ThirdPartyPartnerInList": {
        "$ref": "#/$defs/ThirdPartyPartnerBody", "unevaluatedProperties": false,
        "allOf": [{ "not": { "required": ["displayName"] } }, { "not": { "required": ["masterData"] } }]
      },
      "ThirdPartyChannelSecret": {
        "type": "object", "additionalProperties": false, "required": ["name", "isSet"],
        "properties": {
          "name": { "enum": ["ApiKey", "OAuthClientSecret", "InboundSigningSecret"] }, "isSet": { "type": "boolean" }, "refSetAt": { "$ref": "#/$defs/DateTime" }
        }
      },
      "ThirdPartyChannel": {
        "type": "object", "additionalProperties": false,
        "required": ["channelId", "partnerId", "partnerCode", "type", "name", "warehouseIds", "status", "secrets", "createdBy", "createdByName", "createdAt",
                     "version", "contractVersion"],
        "properties": {
          "channelId": { "$ref": "#/$defs/Uuid" }, "partnerId": { "$ref": "#/$defs/Uuid" }, "partnerCode": { "$ref": "#/$defs/Text" },
          "type": { "enum": ["Api", "File", "Edi"] }, "name": { "type": "string", "minLength": 2, "maxLength": 80 },
          "warehouseIds": { "type": "array", "minItems": 1, "maxItems": 20, "items": { "$ref": "#/$defs/Uuid" } },
          "status": { "enum": ["Open", "Closed"] },
          "statusReason": { "$ref": "#/$defs/Reason" }, "statusChangedAt": { "$ref": "#/$defs/DateTime" }, "statusChangedBy": { "$ref": "#/$defs/Uuid" },
          "api": {
            "type": "object", "additionalProperties": false, "required": ["outboundBaseUrl", "authType", "inboundKeyId", "timeoutSeconds"],
            "properties": {
              "outboundBaseUrl": { "type": "string", "pattern": "^https://" }, "authType": { "enum": ["ApiKey", "OAuthClientCredentials"] },
              "inboundKeyId": { "type": "string", "pattern": "^[0-9A-HJKMNP-TV-Z]{26}$" }, "timeoutSeconds": { "type": "integer", "minimum": 5, "maximum": 120 }
            }
          },
          "secrets": { "type": "array", "items": { "$ref": "#/$defs/ThirdPartyChannelSecret" } },
          "lastSuccessAt": { "$ref": "#/$defs/DateTime" }, "lastErrorAt": { "$ref": "#/$defs/DateTime" }, "lastErrorCode": { "$ref": "#/$defs/Text" },
          "lastTestAt": { "$ref": "#/$defs/DateTime" }, "lastTestResult": { "$ref": "#/$defs/Text" },
          "createdBy": { "$ref": "#/$defs/Uuid" }, "createdByName": { "$ref": "#/$defs/Text" }, "createdAt": { "$ref": "#/$defs/DateTime" },
          "updatedAt": { "$ref": "#/$defs/DateTime" },
          "version": { "type": "integer", "minimum": 1 }, "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "ThirdPartyMapping": {
        "type": "object", "additionalProperties": false,
        "required": ["mappingId", "partnerId", "kind", "ourRef", "partnerValue", "status", "createdBy", "createdByName", "createdAt", "version", "contractVersion"],
        "properties": {
          "mappingId": { "$ref": "#/$defs/Uuid" }, "partnerId": { "$ref": "#/$defs/Uuid" },
          "kind": { "enum": ["Product", "Warehouse", "StockStatus"] },
          "ourRef": { "type": "string", "minLength": 1, "maxLength": 64 }, "ourDisplay": { "$ref": "#/$defs/Text" },
          "partnerValue": { "type": "string", "minLength": 1, "maxLength": 64 }, "status": { "enum": ["Active", "Inactive"] },
          "createdBy": { "$ref": "#/$defs/Uuid" }, "createdByName": { "$ref": "#/$defs/Text" }, "createdAt": { "$ref": "#/$defs/DateTime" },
          "updatedAt": { "$ref": "#/$defs/DateTime" },
          "version": { "type": "integer", "minimum": 1 }, "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      }
    }
    """;

    private static readonly object Gate = new();
    private static readonly ConcurrentDictionary<string, JsonSchema> Compiled = new();

    private static readonly Lazy<JsonObject> AllDefs = new(() =>
    {
        var defs = JsonNode.Parse(Defs)!.AsObject();
        defs[PartnerPage] = Page("ThirdPartyPartnerInList");
        defs[ChannelPage] = Page(Channel);
        defs[MappingPage] = Page(Mapping);
        return defs;
    });

    /// <summary>How many answers were validated per operation + status.</summary>
    public static readonly ConcurrentDictionary<string, int> Validated = new();

    private static JsonObject Page(string item) => new()
    {
        ["type"] = "object", ["additionalProperties"] = false, ["required"] = new JsonArray("items", "total", "page", "pageSize", "contractVersion"),
        ["properties"] = new JsonObject
        {
            ["items"] = new JsonObject { ["type"] = "array", ["items"] = new JsonObject { ["$ref"] = $"#/$defs/{item}" } },
            ["total"] = new JsonObject { ["type"] = "integer", ["minimum"] = 0 },
            ["page"] = new JsonObject { ["type"] = "integer", ["minimum"] = 1 },
            ["pageSize"] = new JsonObject { ["type"] = "integer", ["minimum"] = 1, ["maximum"] = 200 },
            ["contractVersion"] = new JsonObject { ["$ref"] = "#/$defs/ContractVersion" }
        }
    };

    private static JsonSchema Schema(string name)
        => Compiled.GetOrAdd(name, n => JsonSchema.FromText(new JsonObject
        {
            ["$schema"] = "https://json-schema.org/draft/2020-12/schema",
            ["$id"] = $"https://contracts.diten.test/3pl-bundle-draft/v1/{n}",
            ["$defs"] = AllDefs.Value.DeepClone(),
            ["$ref"] = $"#/$defs/{n}"
        }.ToJsonString()));

    /// <summary>The draft's verdict on one body (empty = valid).</summary>
    public static IReadOnlyList<string> Validate(string schemaName, string body)
    {
        JsonNode? instance;
        try
        {
            instance = JsonNode.Parse(body);
        }
        catch (Exception ex)
        {
            return [$"body is not JSON: {ex.Message}"];
        }

        EvaluationResults result;
        lock (Gate)
        {
            result = Schema(schemaName).Evaluate(instance, new EvaluationOptions { OutputFormat = OutputFormat.List, RequireFormatValidation = true });
        }

        return result.IsValid
            ? []
            : (result.Details ?? []).Where(d => d.Errors is { Count: > 0 })
                .SelectMany(d => d.Errors!.Select(e => $"{d.InstanceLocation}: {e.Key} — {e.Value}"))
                .DefaultIfEmpty("invalid (no detail)").ToList();
    }

    internal sealed record Operation(string Method, string Template, string OperationId, Regex Path, string Success);

    private static Operation Op(string method, string template, string operationId, string success)
        => new(method, template, operationId,
            new Regex("^/api/warehouse/" + Regex.Replace(Regex.Escape(template), @"\\\{[a-zA-Z]+}", "[^/]+") + "/?$", RegexOptions.Compiled), success);

    /// <summary>Draft §4.1 — the 17 DL-1 operations.</summary>
    internal static readonly Operation[] Operations =
    [
        Op("GET", "third-party-logistics/partners", "listThirdPartyPartners", PartnerPage),
        Op("POST", "third-party-logistics/partners", "createThirdPartyPartner", Partner),
        Op("GET", "third-party-logistics/partners/{partnerId}", "getThirdPartyPartner", Partner),
        Op("POST", "third-party-logistics/partners/{partnerId}/update", "updateThirdPartyPartner", Partner),
        Op("POST", "third-party-logistics/partners/{partnerId}/suspend", "suspendThirdPartyPartner", Partner),
        Op("POST", "third-party-logistics/partners/{partnerId}/activate", "activateThirdPartyPartner", Partner),
        Op("POST", "third-party-logistics/partners/{partnerId}/thresholds", "updateThirdPartyThresholds", Partner),
        Op("GET", "third-party-logistics/channels", "listThirdPartyChannels", ChannelPage),
        Op("POST", "third-party-logistics/channels", "createThirdPartyChannel", Channel),
        Op("GET", "third-party-logistics/channels/{channelId}", "getThirdPartyChannel", Channel),
        Op("POST", "third-party-logistics/channels/{channelId}/update", "updateThirdPartyChannel", Channel),
        Op("POST", "third-party-logistics/channels/{channelId}/close", "closeThirdPartyChannel", Channel),
        Op("POST", "third-party-logistics/channels/{channelId}/open", "openThirdPartyChannel", Channel),
        Op("GET", "third-party-logistics/mappings", "listThirdPartyMappings", MappingPage),
        Op("POST", "third-party-logistics/mappings", "createThirdPartyMapping", Mapping),
        Op("POST", "third-party-logistics/mappings/{mappingId}/update", "updateThirdPartyMapping", Mapping),
        Op("POST", "third-party-logistics/mappings/{mappingId}/deactivate", "deactivateThirdPartyMapping", Mapping)
    ];

    private static string DraftText() => File.ReadAllText(System.IO.Path.Combine(RepoPaths.Root, DraftPath.Replace('/', System.IO.Path.DirectorySeparatorChar)));

    /// <summary>The management operation rows of the draft FILE: (method, path, operationId, x-permission, binding table) — read, never hand-copied.</summary>
    internal static IReadOnlyList<(string Method, string Path, string OperationId, string Permission, bool Dl1)> DraftRows()
    {
        var text = DraftText();
        var binding = text.IndexOf("### 4.1", StringComparison.Ordinal);
        var preliminary = text.IndexOf("### 4.2", StringComparison.Ordinal);
        var end = text.IndexOf("### 4.3", StringComparison.Ordinal);
        return Regex.Matches(text, @"^\| `(GET|POST|PUT|DELETE|PATCH) (/[^`]+)` \| `([A-Za-z]+)` \| `([a-z.\-]+)` \|", RegexOptions.Multiline)
            .Where(m => m.Index > binding && m.Index < end)
            .Select(m => (m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value, m.Groups[4].Value, m.Index < preliminary)).ToList();
    }

    /// <summary>The inbound row(s) of draft §4.3: (method, path, operationId) — no permission key (signature).</summary>
    internal static IReadOnlyList<(string Method, string Path, string OperationId)> InboundRows()
    {
        var text = DraftText();
        var start = text.IndexOf("### 4.3", StringComparison.Ordinal);
        var end = text.IndexOf("### 4.4", StringComparison.Ordinal);
        return Regex.Matches(text, @"^\| `(GET|POST|PUT|DELETE|PATCH) (/[^`]+)` \| `([A-Za-z]+)` \| imza", RegexOptions.Multiline)
            .Where(m => m.Index > start && m.Index < end).Select(m => (m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value)).ToList();
    }
}

/// <summary>
/// Every <c>/api/warehouse/third-party-logistics/*</c> answer a 3PL test receives is checked against <see cref="ThirdPartyDraftContract"/>:
/// the success body against its operation's schema, every other status against <c>Error</c>, plus the <c>X-Correlation-Id</c> header. A
/// violation throws (the test turns red). Every body is also handed to the caller's collector (the secret scan).
/// </summary>
public sealed class ThirdPartyDraftContractHandler(ConcurrentQueue<string>? bodies = null) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);
        var path = request.RequestUri!.AbsolutePath;
        var operation = ThirdPartyDraftContract.Operations.FirstOrDefault(o => o.Method == request.Method.Method && o.Path.IsMatch(path));
        if (operation is null) return response;

        var status = (int)response.StatusCode;
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        bodies?.Enqueue(body);
        foreach (var header in response.Headers) bodies?.Enqueue(header.Key + ": " + string.Join(",", header.Value));

        // 401 / 500 and the permission 403 come from the service-wide auth and exception middleware (no MOD-0179 code there)
        var schema = status is 200 or 201 ? operation.Success : status is 401 or 403 or 500 ? ThirdPartyDraftContract.AuthError : ThirdPartyDraftContract.Error;
        var key = operation.OperationId;
        // an EMPTY 404 is the router's: a path id that is not a uuid matches no operation (draft §1 rule 10) — no MOD-0179 code ran
        if (status == 404 && body.Length == 0) return response;
        if (status != 401 || body.Length > 0)
        {
            var errors = ThirdPartyDraftContract.Validate(schema, body);
            if (errors.Count > 0)
                throw new ContractViolationException($"{key} {status} body does not match the 3PL-BUNDLE draft '{schema}':\n  {string.Join("\n  ", errors)}\nBody: {body}");
        }

        if (!response.Headers.TryGetValues("X-Correlation-Id", out var correlation) || !Guid.TryParse(correlation.Single(), out _))
            throw new ContractViolationException($"{key} {status} carries no UUID X-Correlation-Id header.");

        ThirdPartyDraftContract.Validated.AddOrUpdate($"{key} {status}", 1, (_, n) => n + 1);
        var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
        foreach (var header in response.Content.Headers)
        {
            content.Headers.Remove(header.Key);
            content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        response.Content = content;
        return response;
    }
}
