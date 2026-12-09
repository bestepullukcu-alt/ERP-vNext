using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Diten.Platform.API.Controllers.Internal;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Features.TenantSecrets;
using Diten.Platform.Application.Features.TenantSecrets.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;

namespace Diten.Platform.Application.Tests.TenantSecrets;

/// <summary>
/// MOD-0012-FU01 AC-19 — <c>TENANT-SECRET-VAULT 1.0.0</c> (the contract file) says what the production code serves: the
/// five operations (the controller's route templates and HTTP methods, by reflection), the request members (the
/// controller's accepted-member sets), the answer members (the DTOs' properties as the serialiser names them), every
/// reason code with its HTTP status (<see cref="TenantSecretErrorCodes"/> and the status each code is answered with in
/// the production sources), the two request headers and the limits. Emsal: <c>ESignatureContractTests</c>.
/// <para>The file is FOUND BY NAME under the repository's docs folder (DocsPathGuard: a code file does not name a docs
/// sub-folder). If it is missing the test fails; it never skips.</para>
/// </summary>
public sealed class TenantSecretVaultContractTests
{
    private const string ContractFile = "tenant-secret-vault.openapi.yaml";

    private static readonly string Yaml = Read();
    private static readonly IReadOnlyDictionary<string, string[]> Operations = ReadOperations();

    private static readonly string[] WritingOperations =
    [
        "POST /api/internal/v1/tenant-secrets",
        "POST /api/internal/v1/tenant-secrets/{vaultRef}/rotate",
        "POST /api/internal/v1/tenant-secrets/{vaultRef}/revoke"
    ];

    private const string MetadataOperation = "GET /api/internal/v1/tenant-secrets/{vaultRef}/metadata";
    private const string ResolveOperation = "POST /api/internal/v1/tenant-secrets/{vaultRef}/resolve";

    [Fact]
    public void The_contract_is_TENANT_SECRET_VAULT_1_0_0_owned_by_MOD_0012_FU01_and_not_routed_by_the_Gateway()
    {
        Assert.Matches(@"(?m)^  title: TENANT-SECRET-VAULT$", Yaml);
        Assert.Matches(@"(?m)^  version: 1\.0\.0$", Yaml);
        Assert.Matches(@"(?m)^  x-status: FROZEN$", Yaml);                   // frozen by the Control Tower (owner decision h)
        Assert.Matches(@"(?m)^  x-owner: MOD-0012-FU01$", Yaml);
        Assert.Matches(@"(?m)^  x-gateway: none$", Yaml);
    }

    [Fact]
    public void The_limits_in_the_contract_are_the_ones_the_code_enforces()
    {
        Assert.Matches(@"(?m)^  x-consumer-cache-max-seconds: 300$", Yaml);
        Assert.Matches($@"(?m)^  x-value-max-bytes: {TenantSecretFieldRules.MaxValueBytes}$", Yaml);
        Assert.Contains($"1..{TenantSecretFieldRules.MaxValueBytes} bytes", Yaml, StringComparison.Ordinal);
        Assert.Contains($"a body over {TrustedSecretVaultConsumerRequestExecutor.MaximumRequestBodyBytes} bytes", Yaml, StringComparison.Ordinal);
        Assert.Contains($"a body over {InternalTenantSecretsController.MaximumResolveBodyBytes} bytes", Yaml, StringComparison.Ordinal);
        Assert.Contains(
            $"previousValidForHours: {{ type: [integer, \"null\"], minimum: 0, maximum: {TenantSecretFieldRules.MaxGraceHours},", Yaml, StringComparison.Ordinal);
        Assert.Contains($"audience {TrustedServiceTokenValidationExtensions.SecretVaultRequiredAudience},", Yaml, StringComparison.Ordinal);
    }

    [Fact]
    public void The_controller_serves_exactly_the_five_operations_of_the_contract()
    {
        var served = Routes(typeof(InternalTenantSecretsController)).Order(StringComparer.Ordinal).ToArray();

        Assert.Equal(WritingOperations.Append(MetadataOperation).Append(ResolveOperation).Order(StringComparer.Ordinal), served);
        Assert.Equal(served, Operations.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void The_request_members_are_the_ones_the_controller_accepts()
    {
        var schemas = new Dictionary<string, (string Schema, string Field)>
        {
            [WritingOperations[0]] = ("WriteRequest", "WriteMembers"),
            [WritingOperations[1]] = ("RotateRequest", "RotateMembers"),
            [WritingOperations[2]] = ("RevokeRequest", "RevokeMembers"),
            [ResolveOperation] = ("ResolveRequest", "ResolveMembers")
        };

        foreach (var (operation, (schema, field)) in schemas)
        {
            var accepted = (HashSet<string>)typeof(InternalTenantSecretsController)
                .GetField(field, BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;

            Assert.Contains(Operations[operation], line => line.Contains($"schema: {{ $ref: \"#/components/schemas/{schema}\" }}", StringComparison.Ordinal));
            Assert.Equal(accepted.Order(StringComparer.Ordinal), SchemaProperties(schema));
            Assert.Contains(SchemaBlock(schema), line => line == "      additionalProperties: false");   // an unknown member is refused
        }

        Assert.DoesNotContain(Operations[MetadataOperation], line => line.Contains("requestBody", StringComparison.Ordinal));
        Assert.Contains(Operations[ResolveOperation], line => line == "        required: false");            // the resolve body is optional
    }

    [Fact]
    public void The_answer_members_are_the_DTOs_properties()
    {
        var answers = new Dictionary<string, Type>
        {
            ["WriteResult"] = typeof(TenantSecretWriteResult),
            ["RevokeResult"] = typeof(TenantSecretRevokeResult),
            ["Metadata"] = typeof(TenantSecretMetadataDto),
            ["ResolveResult"] = typeof(TenantSecretResolveResult),
            ["ResolvePrevious"] = typeof(TenantSecretResolvePreviousResult)
        };

        foreach (var (schema, dto) in answers)
        {
            var members = dto.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(property => JsonNamingPolicy.CamelCase.ConvertName(property.Name))
                .Order(StringComparer.Ordinal);

            Assert.Equal(members, SchemaProperties(schema));
        }

        // Which answer an operation gives, and that the value is in the resolve answer only.
        Assert.Contains(Operations[WritingOperations[0]], line => line.Contains("\"201\":", StringComparison.Ordinal) && line.Contains("WriteResultEnvelope", StringComparison.Ordinal));
        Assert.Contains(Operations[WritingOperations[1]], line => line.Contains("\"200\":", StringComparison.Ordinal) && line.Contains("WriteResultEnvelope", StringComparison.Ordinal));
        Assert.Contains(Operations[WritingOperations[2]], line => line.Contains("\"200\":", StringComparison.Ordinal) && line.Contains("RevokeResultEnvelope", StringComparison.Ordinal));
        Assert.Contains(Operations[MetadataOperation], line => line.Contains("\"200\":", StringComparison.Ordinal) && line.Contains("MetadataEnvelope", StringComparison.Ordinal));
        Assert.Contains(Operations[ResolveOperation], line => line.Contains("ResolveResultEnvelope", StringComparison.Ordinal));
        Assert.All(new[] { "WriteResult", "RevokeResult", "Metadata" }, schema => Assert.DoesNotContain("value", SchemaProperties(schema)));
        Assert.Equal(
            new[] { "correlation_id", "errors", "isSuccessful", "reason_code", "statusCode" },
            SchemaProperties("Envelope"));
    }

    [Fact]
    public void Every_reason_code_is_in_the_contract_with_the_status_the_code_answers_it_with()
    {
        var constants = typeof(TenantSecretErrorCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral && Regex.IsMatch((string)field.GetRawConstantValue()!, "^[A-Z_]+$"))
            .ToDictionary(field => field.Name, field => (string)field.GetRawConstantValue()!);
        Assert.Equal(17, constants.Count);

        var errorCode = SchemaBlock("ErrorCode");
        var listed = errorCode.Select(line => Regex.Match(line, @"^        - ([A-Z_]+)$")).Where(m => m.Success).Select(m => m.Groups[1].Value).ToArray();
        var statuses = Between(errorCode, "      x-http:", "      x-when:")
            .Select(line => Regex.Match(line, @"^        ([A-Z_]+): (\d{3})$")).Where(m => m.Success)
            .ToDictionary(m => m.Groups[1].Value, m => int.Parse(m.Groups[2].Value));
        var explained = errorCode.SkipWhile(line => line != "      x-when:")
            .Select(line => Regex.Match(line, @"^        ([A-Z_]+): "".+""$")).Where(m => m.Success).Select(m => m.Groups[1].Value).ToArray();

        Assert.Equal(constants.Values.Order(StringComparer.Ordinal), listed.Order(StringComparer.Ordinal));
        Assert.Equal(listed.Order(StringComparer.Ordinal), statuses.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(listed.Order(StringComparer.Ordinal), explained.Order(StringComparer.Ordinal));

        // The status each code is answered with, read from the production sources: "<status>, TenantSecretErrorCodes.<Name>".
        var answered = new Dictionary<string, HashSet<int>>();
        foreach (var file in ProductionSources())
        {
            foreach (Match match in Regex.Matches(File.ReadAllText(file), @"(?:StatusCodes\.Status(\d{3})\w+|\b(\d{3}))\s*,\s*TenantSecretErrorCodes\.(\w+)\b"))
            {
                var status = int.Parse(match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value);
                if (constants.TryGetValue(match.Groups[3].Value, out var code))
                {
                    (answered.TryGetValue(code, out var set) ? set : answered[code] = []).Add(status);
                }
            }
        }

        foreach (var code in constants.Values)
        {
            Assert.True(answered.TryGetValue(code, out var found), $"{code}: no production line answers it with a status");
            Assert.True(found!.Count == 1 && found.Single() == statuses[code],
                $"{code}: the code answers it with {string.Join("/", found)}, the contract says {statuses[code]}");
        }
    }

    [Fact]
    public void Each_operation_lists_its_reason_codes_and_exactly_the_statuses_they_give()
    {
        var statuses = Between(SchemaBlock("ErrorCode"), "      x-http:", "      x-when:")
            .Select(line => Regex.Match(line, @"^        ([A-Z_]+): (\d{3})$")).Where(m => m.Success)
            .ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value);

        foreach (var (operation, lines) in Operations)
        {
            var codes = Regex.Match(lines.Single(line => line.StartsWith("      x-error-codes: [", StringComparison.Ordinal)), @"\[(.*)\]").Groups[1].Value
                .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var responses = lines.Select(line => Regex.Match(line, @"^        ""(\d{3})"":")).Where(m => m.Success).Select(m => m.Groups[1].Value).ToArray();
            var success = operation == WritingOperations[0] ? "201" : "200";

            Assert.All(codes, code => Assert.True(statuses.ContainsKey(code), $"{operation}: {code} is not a reason code"));
            Assert.Equal(
                codes.Select(code => statuses[code]).Append(success).Append("401").Distinct().Order(StringComparer.Ordinal),
                responses.Order(StringComparer.Ordinal));
            Assert.Contains(lines, line => line == "        \"401\": { $ref: \"#/components/responses/Unauthenticated\" }");
        }

        // What resolve can answer (pack §8.7, WP §1.1 item 2) — and no code of a writing operation.
        Assert.Contains(
            "      x-error-codes: [SECRET_VALIDATION_FAILED, SECRET_CONSUMER_NOT_ALLOWED, SECRET_NOT_FOUND, SECRET_REVOKED, SECRET_EXPIRED, SECRET_INTEGRITY_FAILED, SECRET_KEY_UNAVAILABLE]",
            Operations[ResolveOperation]);
        Assert.Contains("      x-error-codes: [SECRET_CONSUMER_NOT_ALLOWED, SECRET_NOT_FOUND]", Operations[MetadataOperation]);

        // The 401 has no body: its response has a description and nothing else.
        var unauthenticated = Between(Yaml.Split('\n'), "    Unauthenticated:", "    Error:").ToArray();
        Assert.DoesNotContain(unauthenticated, line => line.Contains("content:", StringComparison.Ordinal) || line.Contains("schema", StringComparison.Ordinal));
        Assert.Contains(unauthenticated, line => line.Contains("NO body", StringComparison.Ordinal));
    }

    [Fact]
    public void The_headers_are_the_ones_the_gate_reads_and_resolve_answers_no_store()
    {
        var parameters = Between(Yaml.Split('\n'), "  parameters:", "  responses:").ToArray();
        Assert.Contains(parameters, line => line == $"      name: {TrustedSecretVaultConsumerRequestExecutor.IdempotencyKeyHeader}");
        Assert.Contains(parameters, line => line == $"      name: {TrustedServiceTokenValidationExtensions.DelegatedAuthorizationHeader}");

        const string idempotency = "        - $ref: \"#/components/parameters/IdempotencyKey\"";
        const string delegated = "        - $ref: \"#/components/parameters/DelegatedAuthorization\"";
        foreach (var operation in WritingOperations)
        {
            Assert.Contains(idempotency, Operations[operation]);
            Assert.Contains(delegated, Operations[operation]);
        }

        // The reading operations take the service token only.
        foreach (var operation in new[] { MetadataOperation, ResolveOperation })
        {
            Assert.DoesNotContain(idempotency, Operations[operation]);
            Assert.DoesNotContain(delegated, Operations[operation]);
        }

        // 200 of resolve — and only of resolve — carries Cache-Control: no-store (measured over HTTP by
        // TenantSecretsResolveHttpMongoTests.Resolve_ReturnsExactBytes_NoStore).
        var resolve = Operations[ResolveOperation];
        var ok = Array.IndexOf(resolve, "        \"200\":");
        Assert.True(ok >= 0, "resolve has no 200 block");
        Assert.Equal("            Cache-Control:", resolve[ok + 3]);
        Assert.Contains(resolve, line => line == "              schema: { type: string, const: no-store }");
        Assert.All(Operations.Where(o => o.Key != ResolveOperation), o => Assert.DoesNotContain(o.Value, line => line.Contains("Cache-Control", StringComparison.Ordinal)));
    }

    // ── scanning ─────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>"METHOD /path" → the lines of that operation, for each operation of the paths section.</summary>
    private static IReadOnlyDictionary<string, string[]> ReadOperations()
    {
        var result = new Dictionary<string, List<string>>();
        string? path = null;
        List<string>? current = null;
        foreach (var line in Between(Yaml.Split('\n'), "paths:", "components:"))
        {
            var pathMatch = Regex.Match(line, @"^  (/\S+):$");
            if (pathMatch.Success)
            {
                path = pathMatch.Groups[1].Value;
                current = null;
                continue;
            }

            var methodMatch = Regex.Match(line, @"^    (get|post|put|patch|delete):$");
            if (methodMatch.Success && path is not null)
            {
                current = result[$"{methodMatch.Groups[1].Value.ToUpperInvariant()} {path}"] = [];
                continue;
            }

            current?.Add(line);
        }

        return result.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray());
    }

    /// <summary>The lines of one schema of <c>components.schemas</c> (indent 4), up to the next one.</summary>
    private static string[] SchemaBlock(string name)
    {
        var lines = Yaml.Split('\n');
        var schemas = Array.IndexOf(lines, "  schemas:");
        var start = Array.IndexOf(lines, $"    {name}:", schemas);
        Assert.True(schemas >= 0 && start > schemas, $"schema {name} not found");
        return lines.Skip(start + 1).TakeWhile(line => line.Length == 0 || line.StartsWith("      ", StringComparison.Ordinal)).ToArray();
    }

    /// <summary>The property names of a schema, sorted.</summary>
    private static string[] SchemaProperties(string name) =>
        SchemaBlock(name)
            .SkipWhile(line => line != "      properties:").Skip(1)
            .TakeWhile(line => line.StartsWith("        ", StringComparison.Ordinal))
            .Select(line => Regex.Match(line, @"^        ([A-Za-z_]+): \{"))
            .Where(match => match.Success)
            .Select(match => match.Groups[1].Value)
            .Order(StringComparer.Ordinal)
            .ToArray();

    private static IEnumerable<string> Between(IEnumerable<string> lines, string from, string to) =>
        lines.SkipWhile(line => line != from).Skip(1).TakeWhile(line => line != to);

    private static IEnumerable<string> Routes(Type controller)
    {
        var prefix = controller.GetCustomAttribute<RouteAttribute>()!.Template.Trim('/');
        foreach (var action in controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            foreach (var http in action.GetCustomAttributes<HttpMethodAttribute>())
            {
                var template = string.IsNullOrEmpty(http.Template) ? prefix : $"{prefix}/{http.Template}";
                foreach (var method in http.HttpMethods)
                {
                    yield return $"{method} /{template}";
                }
            }
        }
    }

    /// <summary>The production sources that answer with a reason code: the feature folder and the API's gate and controller.</summary>
    private static IEnumerable<string> ProductionSources()
    {
        var source = Path.Combine(RepoPaths.Root(), "services", "Diten.Platform", "src");
        var feature = Directory.GetFiles(
            Path.Combine(source, "Diten.Platform.Application", "Features", "TenantSecrets"), "*.cs", SearchOption.AllDirectories);
        Assert.True(feature.Length >= 20, $"the feature scan found only {feature.Length} files");
        return feature
            .Append(Path.Combine(source, "Diten.Platform.API", "Security", "TrustedSecretVaultConsumerRequestExecutor.cs"))
            .Append(Path.Combine(source, "Diten.Platform.API", "Controllers", "Internal", "InternalTenantSecretsController.cs"));
    }

    private static string Read()
    {
        var docs = Path.Combine(RepoPaths.Root(), "docs");
        var matches = Directory.EnumerateFiles(docs, ContractFile, SearchOption.AllDirectories).ToList();
        Assert.True(matches.Count == 1, $"expected exactly one {ContractFile} under the docs folder, found {matches.Count}");
        // Line endings normalised: a checkout with core.autocrlf=true has CRLF and every pattern here is per LF line.
        return File.ReadAllText(matches[0]).Replace("\r\n", "\n", StringComparison.Ordinal);
    }
}
