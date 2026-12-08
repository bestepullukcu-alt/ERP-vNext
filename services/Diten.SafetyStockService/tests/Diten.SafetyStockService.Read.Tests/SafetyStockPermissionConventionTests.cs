using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.SafetyStockService.Application;
using Diten.SafetyStockService.Application.Features.ManualQuantities;
using Diten.SafetyStockService.Application.Features.ManualQuantities.Commands;
using Diten.SafetyStockService.Domain;
using Diten.SafetyStockService.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>
/// MOD-0191 DL-2, AC-S40 (a) (O-R5-2): every new action carries exactly one action-level <c>[HasPermission]</c> with its
/// tabled key; the 13 r1 actions are a FROZEN list that keeps its single <c>[Authorize(Policy)]</c> until FU-0191-PERM.
/// Every controller action of the service is collected by reflection; an action in neither set is red.
/// </summary>
public sealed class SafetyStockPermissionConventionTests
{
    /// <summary>Frozen at DL-2 start (measured on 600d5ec27): r1 actions and their r1 policy keys. Never grows.</summary>
    private static readonly IReadOnlyDictionary<string, string> FrozenR1 = new Dictionary<string, string>
    {
        ["ManualQuantityController.Create"] = "safety-stock.policies.create",
        ["ManualQuantityController.Submit"] = "safety-stock.policies.submit",
        ["ManualQuantityController.Approve"] = "safety-stock.policies.review",
        ["ManualQuantityController.Effective"] = "safety-stock.policies.read",
        ["SafetyStockCommandController.Create"] = "safety-stock.policies.create",
        ["SafetyStockCommandController.Revise"] = "safety-stock.policies.update",
        ["SafetyStockCommandController.Submit"] = "safety-stock.policies.submit",
        ["SafetyStockCommandController.Approve"] = "safety-stock.policies.review",
        ["SafetyStockCommandController.Reject"] = "safety-stock.policies.review",
        ["SafetyStockReadController.List"] = "safety-stock.policies.read",
        ["SafetyStockReadController.Policy"] = "safety-stock.policies.read",
        ["SafetyStockReadController.Revision"] = "safety-stock.policies.read",
        ["SafetyStockReadController.Evaluation"] = "safety-stock.evaluations.read"
    };

    /// <summary>Action → key table for actions added from DL-2 on.</summary>
    private static readonly IReadOnlyDictionary<string, string> HasPermissionTable = new Dictionary<string, string>
    {
        ["ManualQuantityController.Activate"] = "safety-stock.quantities.activate"
    };

    private static readonly string Secret = TestJwtSecret.Value;
    private const string Route = "/api/v1/safety-stock/policies";

    static SafetyStockPermissionConventionTests() => Environment.SetEnvironmentVariable("JwtSettings__Secret", Secret);

    [Fact]
    public void AC_S40a_FrozenR1List_IsExactlyThirteenActions_EachWithOneR1AuthorizePolicy()
    {
        Assert.Equal(13, FrozenR1.Count);
        var actions = Actions();
        foreach (var (name, key) in FrozenR1)
        {
            Assert.True(actions.TryGetValue(name, out var method), $"{name} is frozen but missing from the code.");
            var authorize = method!.GetCustomAttributes<AuthorizeAttribute>(inherit: false).ToList();
            Assert.True(authorize.Count == 1, $"{name} must carry exactly one [Authorize(Policy)].");
            Assert.IsNotType<HasPermissionAttribute>(authorize[0]);
            Assert.Equal(key, authorize[0].Policy);
        }
    }

    [Fact]
    public void AC_S40a_EveryNewAction_CarriesExactlyItsTabledHasPermission_AtActionLevel()
    {
        var actions = Actions();
        foreach (var (name, key) in HasPermissionTable)
        {
            Assert.True(actions.TryGetValue(name, out var method), $"{name} is tabled but missing from the code.");
            var attributes = method!.GetCustomAttributes<AuthorizeAttribute>(inherit: false).ToList();
            var permission = Assert.Single(attributes);
            var has = Assert.IsType<HasPermissionAttribute>(permission);
            Assert.Equal(new[] { key }, has.Permissions);
        }
        foreach (var controller in Controllers())
            Assert.Empty(controller.GetCustomAttributes<HasPermissionAttribute>(inherit: true));
    }

    [Fact]
    public void AC_S40a_EveryControllerAction_IsInExactlyOneSet()
    {
        var actions = Actions();
        var untabled = actions.Keys.Where(name => FrozenR1.ContainsKey(name) == HasPermissionTable.ContainsKey(name)).ToList();
        Assert.True(untabled.Count == 0, $"Actions in neither or both sets: {string.Join(", ", untabled)}");
        foreach (var (name, method) in actions.Where(a => FrozenR1.ContainsKey(a.Key)))
            Assert.Empty(method.GetCustomAttributes<HasPermissionAttribute>(inherit: false));
    }

    public static IEnumerable<object[]> Endpoints() => EndpointCases.Select(e => new object[] { e.Name });

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task AC_S40_EveryEndpoint_Anonymous401_WithoutItsKey403_WithItsKeySuccess(string name)
    {
        var endpoint = EndpointCases.Single(e => e.Name == name);
        var quantities = new CountingQuantityStore();
        using var factory = Factory(quantities);
        using var client = factory.CreateClient();

        using var anonymous = endpoint.Request(null);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.SendAsync(anonymous)).StatusCode);

        var others = AllKeys.Where(key => key != endpoint.Key).ToArray();
        using var withoutKey = endpoint.Request(Token(others));
        Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(withoutKey)).StatusCode);
        Assert.Equal(0, quantities.Activations);

        using var withKey = endpoint.Request(Token(endpoint.Key));
        Assert.Equal(endpoint.Success, (await client.SendAsync(withKey)).StatusCode);
        Assert.Equal(name == "ManualQuantityController.Activate" ? 1 : 0, quantities.Activations);
    }

    [Fact]
    public void AC_S40_HttpCases_CoverEveryControllerAction()
    {
        Assert.Equal(Actions().Keys.Order(), EndpointCases.Select(e => e.Name).Order());
        foreach (var endpoint in EndpointCases)
            Assert.Equal(FrozenR1.TryGetValue(endpoint.Name, out var key) ? key : HasPermissionTable[endpoint.Name],
                endpoint.Key);
    }

    private static readonly string[] AllKeys =
    [
        "safety-stock.policies.read", "safety-stock.evaluations.read", "safety-stock.policies.create",
        "safety-stock.policies.update", "safety-stock.policies.submit", "safety-stock.policies.review",
        "safety-stock.quantities.activate"
    ];

    private sealed record Endpoint(string Name, string Key, HttpMethod Method, string Path, object? Body,
        HttpStatusCode Success)
    {
        public HttpRequestMessage Request(string? token)
        {
            var request = new HttpRequestMessage(Method, Path);
            if (Body is not null)
                request.Content = new StringContent(JsonSerializer.Serialize(Body), Encoding.UTF8, "application/json");
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Headers.Add("X-Legal-Entity-Id", Guid.NewGuid().ToString("D"));
            request.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString("N"));
            return request;
        }
    }

    private static readonly Endpoint[] EndpointCases = BuildEndpoints();

    private static Endpoint[] BuildEndpoints()
    {
        var (policy, revision, quantity) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var (sku, warehouse) = (Guid.NewGuid(), Guid.NewGuid());
        var transition = new { policyRevisionId = revision, skuId = sku, warehouseId = warehouse, expectedVersion = 1 };
        return
        [
            new("SafetyStockCommandController.Create", "safety-stock.policies.create", HttpMethod.Post, Route,
                new { skuId = sku, warehouseId = warehouse, coverageDays = 5 }, HttpStatusCode.Created),
            new("SafetyStockCommandController.Revise", "safety-stock.policies.update", HttpMethod.Post,
                $"{Route}/{policy:D}/revisions",
                new { sourceRevisionId = revision, coverageDays = 6, expectedVersion = 1, reason = "New coverage" },
                HttpStatusCode.Created),
            new("SafetyStockCommandController.Submit", "safety-stock.policies.submit", HttpMethod.Post,
                $"{Route}/{policy:D}/revisions/{revision:D}/submit", new { expectedVersion = 1 }, HttpStatusCode.Created),
            new("SafetyStockCommandController.Approve", "safety-stock.policies.review", HttpMethod.Post,
                $"{Route}/{policy:D}/revisions/{revision:D}/approve", new { expectedVersion = 1 }, HttpStatusCode.Created),
            new("SafetyStockCommandController.Reject", "safety-stock.policies.review", HttpMethod.Post,
                $"{Route}/{policy:D}/revisions/{revision:D}/reject", new { expectedVersion = 1, reason = "Review decision" },
                HttpStatusCode.Created),
            new("SafetyStockReadController.List", "safety-stock.policies.read", HttpMethod.Get, Route, null,
                HttpStatusCode.OK),
            new("SafetyStockReadController.Policy", "safety-stock.policies.read", HttpMethod.Get, $"{Route}/{policy:D}",
                null, HttpStatusCode.OK),
            new("SafetyStockReadController.Revision", "safety-stock.policies.read", HttpMethod.Get,
                $"{Route}/{policy:D}/revisions/{revision:D}", null, HttpStatusCode.OK),
            new("SafetyStockReadController.Evaluation", "safety-stock.evaluations.read", HttpMethod.Get,
                $"{Route}/{policy:D}/evaluations/{Guid.NewGuid():D}", null, HttpStatusCode.OK),
            new("ManualQuantityController.Create", "safety-stock.policies.create", HttpMethod.Post,
                $"{Route}/{policy:D}/manual-quantities",
                new { policyRevisionId = revision, skuId = sku, warehouseId = warehouse, quantity = 5m,
                    effectiveFrom = "2026-10-19", effectiveUntil = "2026-10-25", reason = "Manual safety buffer" },
                HttpStatusCode.Created),
            new("ManualQuantityController.Submit", "safety-stock.policies.submit", HttpMethod.Post,
                $"{Route}/{policy:D}/manual-quantities/{quantity:D}/submit", transition, HttpStatusCode.OK),
            new("ManualQuantityController.Approve", "safety-stock.policies.review", HttpMethod.Post,
                $"{Route}/{policy:D}/manual-quantities/{quantity:D}/approve", transition, HttpStatusCode.OK),
            new("ManualQuantityController.Activate", "safety-stock.quantities.activate", HttpMethod.Post,
                $"{Route}/{policy:D}/manual-quantities/{quantity:D}/activate", transition, HttpStatusCode.OK),
            new("ManualQuantityController.Effective", "safety-stock.policies.read", HttpMethod.Get,
                $"{Route}/manual-quantities/effective?skuId={sku:D}&warehouseId={warehouse:D}&asOf=2026-10-21", null,
                HttpStatusCode.OK)
        ];
    }

    private static IEnumerable<Type> Controllers() => typeof(Program).Assembly.GetTypes()
        .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(ControllerBase).IsAssignableFrom(type));

    private static Dictionary<string, MethodInfo> Actions() => Controllers()
        .SelectMany(controller => controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.GetCustomAttributes<HttpMethodAttribute>(inherit: true).Any())
            .Select(method => (Name: $"{controller.Name}.{method.Name}", Method: method)))
        .ToDictionary(action => action.Name, action => action.Method);

    [Theory]
    [InlineData(ReferenceCheck.Unavailable, HttpStatusCode.ServiceUnavailable)]
    [InlineData(ReferenceCheck.NotFound, HttpStatusCode.NotFound)]
    public async Task Activation_MdmFailsClosed_BeforeTheStore(ReferenceCheck company, HttpStatusCode expected)
    {
        var quantities = new CountingQuantityStore();
        using var factory = Factory(quantities, company);
        using var client = factory.CreateClient();
        using var request = EndpointCases.Single(e => e.Name == "ManualQuantityController.Activate")
            .Request(Token("safety-stock.quantities.activate"));
        Assert.Equal(expected, (await client.SendAsync(request)).StatusCode);
        Assert.Equal(0, quantities.Activations);
    }

    private static WebApplicationFactory<Program> Factory(CountingQuantityStore quantities,
        ReferenceCheck company = ReferenceCheck.Valid) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<ILegalEntityReferenceValidator>();
            services.RemoveAll<ISkuBaseUomReader>();
            services.RemoveAll<IManualQuantityStore>();
            services.RemoveAll<IPolicyMutationStore>();
            services.RemoveAll<IPolicyReadStore>();
            services.AddSingleton<ILegalEntityReferenceValidator>(new StubCompany(company));
            services.AddSingleton<ISkuBaseUomReader>(new EaUom());
            services.AddSingleton<IManualQuantityStore>(quantities);
            services.AddScoped<IPolicyMutationStore, CreatedPolicyStore>();
            services.AddScoped<IPolicyReadStore, EchoReadStore>();
        }));

    private static string Token(params string[] permissions) => new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
        issuer: "Diten.AuthService", audience: "DitenERP",
        claims: new[] { new Claim("sub", Guid.NewGuid().ToString("D")), new Claim("tenant_id", Guid.NewGuid().ToString("D")) }
            .Concat(permissions.Select(permission => new Claim("permission", permission))),
        notBefore: DateTime.UtcNow.AddMinutes(-1), expires: DateTime.UtcNow.AddMinutes(5),
        signingCredentials: new(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)), SecurityAlgorithms.HmacSha256)));

    private sealed class StubCompany(ReferenceCheck result) : ILegalEntityReferenceValidator
    {
        public Task<ReferenceCheck> ValidateAsync(Guid company, CancellationToken ct) => Task.FromResult(result);
    }

    private sealed class EaUom : ISkuBaseUomReader
    {
        public Task<string?> ReadAsync(Guid sku, CancellationToken ct) => Task.FromResult<string?>("EA");
    }

    private sealed class CreatedPolicyStore : IPolicyMutationStore
    {
        public Task<PolicyMutationResult> ExecuteAsync(PolicyMutationCommand command, ActorSeriesScope scope,
            CancellationToken cancellationToken) =>
            Task.FromResult(new PolicyMutationResult(PolicyMutationStatus.Created,
                new PolicyMutationReceipt(Guid.NewGuid(), Guid.NewGuid(), "Draft", 1)));
    }

    private sealed class EchoReadStore : IPolicyReadStore
    {
        private static readonly SeriesKey Series = new(Guid.NewGuid(), Guid.NewGuid());

        public Task<IReadOnlyList<PolicyReadModel>> ListAsync(Guid tenantId, Guid legalEntityId, ActorSeriesScope scope,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PolicyReadModel>>([new(Guid.NewGuid(), tenantId, legalEntityId, Series, "Active", 1)]);

        public Task<PolicyReadModel?> GetPolicyAsync(Guid tenantId, Guid legalEntityId, Guid policyId,
            ActorSeriesScope scope, CancellationToken cancellationToken) =>
            Task.FromResult<PolicyReadModel?>(new(policyId, tenantId, legalEntityId, Series, "Active", 1));

        public Task<PolicyRevisionReadModel?> GetRevisionAsync(Guid tenantId, Guid legalEntityId, Guid policyId,
            Guid revisionId, ActorSeriesScope scope, CancellationToken cancellationToken) =>
            Task.FromResult<PolicyRevisionReadModel?>(new(revisionId, policyId, tenantId, legalEntityId, Series, "Approved", 3));

        public Task<PolicyEvaluationReadModel?> GetEvaluationAsync(Guid tenantId, Guid legalEntityId, Guid policyId,
            Guid evaluationId, ActorSeriesScope scope, CancellationToken cancellationToken) =>
            Task.FromResult<PolicyEvaluationReadModel?>(new(evaluationId, policyId, tenantId, legalEntityId, Series,
                Guid.NewGuid(), "A", 4m, "v1"));
    }

    private sealed class CountingQuantityStore : IManualQuantityStore
    {
        public int Activations;

        private static ManualQuantityReceipt Receipt(string state) => new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 5m,
            "EA", new DateOnly(2026, 10, 19), new DateOnly(2026, 10, 25), state, 2);

        public Task<ManualQuantityResult> ExecuteAsync(ManualQuantityCommand command, ActorSeriesScope scope, string uom,
            CancellationToken ct) => Task.FromResult(command.Operation == ManualQuantityOperation.Create
            ? new ManualQuantityResult(ManualQuantityStatus.Created, Receipt("Draft"))
            : new ManualQuantityResult(ManualQuantityStatus.Updated, Receipt("InReview")));

        public Task<ManualQuantityResult> ExecuteAsync(ActivateManualQuantityCommand command, ActorSeriesScope scope,
            string uom, CancellationToken ct)
        {
            Interlocked.Increment(ref Activations);
            return Task.FromResult(new ManualQuantityResult(ManualQuantityStatus.Updated, Receipt(ManualQuantityStates.Active)));
        }

        public Task<ManualQuantityResult> ReadEffectiveAsync(EffectiveManualQuantityQuery query, ActorSeriesScope scope,
            string uom, CancellationToken ct) =>
            Task.FromResult(new ManualQuantityResult(ManualQuantityStatus.Found, Receipt(ManualQuantityStates.Active)));

        public Task<MigrationK1Result> ExecuteAsync(MigrateApprovedQuantitiesCommand command, CancellationToken ct) =>
            Task.FromResult(new MigrationK1Result(MigrationK1Health.Completed, 0, 0, 0));

        public Task<MigrationK1Result> ReadMigrationStatusAsync(CancellationToken ct) =>
            Task.FromResult(new MigrationK1Result(MigrationK1Health.Completed, 0, 0, 0));
    }
}
