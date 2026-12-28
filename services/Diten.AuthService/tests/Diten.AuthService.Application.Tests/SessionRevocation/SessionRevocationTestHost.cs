using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.DTOs;
using Diten.AuthService.Application.Features.SessionRevocation;
using Diten.AuthService.Application.Tests.Testing;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Infrastructure.Services;
using Diten.AuthService.Persistence.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

[CollectionDefinition(Name)]
public sealed class SessionRevocationCollection : ICollectionFixture<SessionRevocationTestHost>
{
    public const string Name = "MOD-0360-FU02 DL-1 session revocation";
}

/// <summary>
/// MOD-0360-FU02 DL-1 — the REAL AuthService Api (handlers, repositories, the revocation flow, the issued-session guard,
/// the internal feed and the access-history read) on the test-owned Mongo, with:
/// <list type="bullet">
/// <item>a shiftable clock (<see cref="Clock"/>) registered as the <see cref="TimeProvider"/> the production code reads;</item>
/// <item>the race hook (<see cref="Probe"/>) registered as <see cref="ISessionRevocationProbe"/> — production's is a no-op;</item>
/// <item>fault injection (<see cref="Faults"/>): the production stores wrapped so one tenant's write of one member fails;</item>
/// <item>Platform (central audit, quota) behind <see cref="FakePlatformEdge"/>, login settings and the e-mails recorded;</item>
/// <item>the feed key: random per host, never printed (<see cref="FeedKey"/>).</item>
/// </list>
/// Each test works in its own fresh tenant, so the shared database needs no cleaning between tests.
/// </summary>
public sealed class SessionRevocationTestHost : AccountKindAcceptance.AuthTestHost
{
    public const string TenantUser = "tenant_user";

    public string FeedKey { get; } = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24));

    /// <summary>The password every seeded account has: random per host, never printed.</summary>
    public string Password { get; } = "Pw!" + Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(8)) + "a1";

    public ShiftableClock Clock { get; } = new();
    public GateProbe Probe { get; } = new();
    public RevocationFaults Faults { get; } = new();
    public FakePlatformEdge Platform { get; } = new();
    public RecordingInvitations Emails { get; } = new();
    public ConcurrentDictionary<Guid, bool> MfaTenants { get; } = new();
    public ConcurrentQueue<(string Email, string Code)> SentOtps { get; } = new();

    protected override IReadOnlyDictionary<string, string?> AdditionalEnvironment => new Dictionary<string, string?>
    {
        ["TokenRevocationFeed__ApiKey"] = FeedKey
    };

    protected override void ConfigureTestServices(IServiceCollection services)
    {
        base.ConfigureTestServices(services);
        services.AddSingleton<TimeProvider>(Clock);
        services.AddSingleton<ISessionRevocationProbe>(Probe);
        services.AddHttpClient<IPlatformAuditForwarder, PlatformAuditForwarder>()
            .ConfigurePrimaryHttpMessageHandler(() => Platform.NewHandler());
        services.AddHttpClient<IUserQuotaClient, PlatformUserQuotaClient>()
            .ConfigurePrimaryHttpMessageHandler(() => Platform.NewHandler());
        services.AddScoped<ITenantUserInvitationEmailService>(_ => Emails);
        services.AddScoped<ITenantLoginSettingsClient>(_ => new Settings(MfaTenants));
        services.AddScoped<ITenantEffectivePermissionResolver, PassthroughPermissions>();
        services.AddScoped<IOtpDeliveryService>(_ => new RecordingOtp(SentOtps));
        services.Configure<Diten.AuthService.Infrastructure.Settings.MfaOptions>(
            o => o.HashSecret = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)));

        // fault injection: the production stores, wrapped (a pass-through while no fault is armed)
        services.AddScoped<ITokenRevocationRepository>(sp =>
            FaultProxy<ITokenRevocationRepository>.Wrap(ActivatorUtilities.CreateInstance<TokenRevocationRepository>(sp), Faults));
        services.AddScoped<ISessionAccessAuditWriter>(sp =>
            FaultProxy<ISessionAccessAuditWriter>.Wrap(ActivatorUtilities.CreateInstance<SessionAccessAuditWriter>(sp), Faults));
        services.AddScoped<IRefreshTokenRepository>(sp =>
            FaultProxy<IRefreshTokenRepository>.Wrap(ActivatorUtilities.CreateInstance<RefreshTokenRepository>(sp), Faults));
        services.AddScoped<IUserRepository>(sp =>
            FaultProxy<IUserRepository>.Wrap(ActivatorUtilities.CreateInstance<PlatformAccountScopedUserRepository>(sp), Faults));
        services.AddScoped<IUserRoleRepository>(sp =>
            FaultProxy<IUserRoleRepository>.Wrap(ActivatorUtilities.CreateInstance<UserRoleRepository>(sp), Faults));
        services.AddScoped<IRolePermissionRepository>(sp =>
            FaultProxy<IRolePermissionRepository>.Wrap(ActivatorUtilities.CreateInstance<RolePermissionRepository>(sp), Faults));
    }

    /// <summary>Back to a calm world: real time, no gate, no fault (each test starts with this).</summary>
    public void Calm()
    {
        Clock.Offset = TimeSpan.Zero;
        Probe.Clear();
        Faults.Clear();
        Platform.Down = false;
        Platform.Responder = null;
    }

    // ── the world ──────────────────────────────────────────────────────────────────────────────────────

    public IMongoCollection<TokenRevocation> Revocations => Database.GetCollection<TokenRevocation>(TokenRevocationRepository.CollectionName);
    public IMongoCollection<RefreshToken> RefreshRows => Database.GetCollection<RefreshToken>("refreshTokens");
    public IMongoCollection<User> Users => Database.GetCollection<User>("users");
    public IMongoCollection<BsonDocument> AuditRows => Database.GetCollection<BsonDocument>(SessionAccessAuditWriter.CollectionName);

    public sealed record Account(Guid Id, string Email, Guid TenantId);

    public async Task<Account> SeedAsync(Guid tenantId, string[]? roles = null, bool mustChange = false, bool platform = false, bool invited = false)
    {
        using var scope = Factory.Services.CreateScope();
        var sp = scope.ServiceProvider;
        sp.GetRequiredService<TenantContext>().SetTenant(tenantId);
        var user = new User($"sr.{Guid.NewGuid():N}@dl1.test", sp.GetRequiredService<IPasswordHasher>().Hash(Password), "Sess", "Ion", tenantId);
        if (!invited) user.ConfirmEmail();
        if (mustChange || invited) user.RequirePasswordChange(null);
        if (platform) user.SetPlatformActorType("platform_admin");
        user = await sp.GetRequiredService<IUserRepository>().CreateAsync(user, CancellationToken.None);
        foreach (var role in roles ?? [])
        {
            await AssignRoleAsync(user.Id, await RoleIdAsync(tenantId, role), tenantId);
        }

        return new Account(user.Id, user.Email, tenantId);
    }

    public async Task<Guid> RoleIdAsync(Guid tenantId, string name)
    {
        using var scope = Factory.Services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<IRoleRepository>();
        return (await roles.GetByNameAndTenantAsync(name, tenantId, CancellationToken.None)
                ?? await roles.CreateAsync(new Role(name, name, null, tenantId), CancellationToken.None)).Id;
    }

    public async Task AssignRoleAsync(Guid userId, Guid roleId, Guid tenantId)
    {
        using var scope = Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().SetTenant(tenantId);
        await scope.ServiceProvider.GetRequiredService<IUserRoleRepository>()
            .AssignAsync(new UserRole(userId, roleId, tenantId, "dl1-test"), CancellationToken.None);
    }

    /// <summary>A permission of the catalogue granted MANUALLY to the role (removable through the API).</summary>
    public async Task<Guid> GrantAsync(Guid roleId, Guid tenantId)
    {
        using var scope = Factory.Services.CreateScope();
        var sp = scope.ServiceProvider;
        sp.GetRequiredService<TenantContext>().SetTenant(tenantId);
        // a catalogue key that no recovery rule guards (auth.users.create is the one the last-steward rule protects)
        var permission = (await sp.GetRequiredService<IPermissionRepository>().GetAllAsync(CancellationToken.None))
            .Where(p => p.Key != "auth.users.create").OrderBy(p => p.Key, StringComparer.Ordinal).First();
        await sp.GetRequiredService<IRolePermissionRepository>().AssignAsync(
            new RolePermission(roleId, permission.Id, tenantId, "dl1-test", GrantSource.Manual, sourceModuleCode: null), CancellationToken.None);
        return permission.Id;
    }

    /// <summary>Sends a command through the real pipeline, in a scope of <paramref name="tenantId"/> (no HTTP user: actor null).</summary>
    public async Task<TResponse> SendAsync<TResponse>(Guid tenantId, IRequest<TResponse> request)
    {
        using var scope = Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().SetTenant(tenantId);
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(request, CancellationToken.None);
    }

    /// <summary>Sends a command in a scope where NO tenant is resolved (the refresh endpoint's own case).</summary>
    public async Task<TResponse> SendWithoutTenantAsync<TResponse>(IRequest<TResponse> request)
    {
        using var scope = Factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(request, CancellationToken.None);
    }

    public Task<Response<AuthResponse>> LoginAsync(Account account, string? password = null) =>
        SendAsync(account.TenantId, new Features.Auth.Commands.LoginCommand(account.Email, password ?? Password, "127.0.0.1", "dl1"));

    /// <summary>A refresh as the tenant door sends it: an access token of the account and the raw refresh key.</summary>
    public async Task<Response<AuthResponse>> RefreshAsync(Account account, string refreshToken, bool tenantResolved = true)
    {
        var command = new Features.Auth.Commands.RefreshTokenCommand(await AccessTokenOfAsync(account), refreshToken, "127.0.0.1", "dl1");
        return tenantResolved ? await SendAsync(account.TenantId, command) : await SendWithoutTenantAsync(command);
    }

    public async Task<string> AccessTokenOfAsync(Account account, params string[] permissions)
    {
        var user = await Users.Find(u => u.Id == account.Id).FirstAsync();
        using var scope = Factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<ITokenService>().GenerateAccessToken(user, ["dl1"], permissions, 60);
    }

    /// <summary>A record written the way DL-4 will write it (the store driven directly; no DL-1 command writes this reason).</summary>
    public async Task<TokenRevocation> RecordAsync(Account account, string reason, Guid? sessionId = null)
    {
        using var scope = Factory.Services.CreateScope();
        var record = TokenRevocation.Create(account.TenantId, account.Id, sessionId, reason, Clock.GetUtcNow().UtcDateTime, "dl1-test",
            SessionRevocationReasons.Recorded);
        await scope.ServiceProvider.GetRequiredService<ITokenRevocationRepository>().CreateAsync(record, CancellationToken.None);
        return record;
    }

    public async Task<string> PermissionKeyAsync(Guid permissionId)
    {
        using var scope = Factory.Services.CreateScope();
        return (await scope.ServiceProvider.GetRequiredService<IPermissionRepository>().GetByIdAsync(permissionId, CancellationToken.None))!.Key;
    }

    public async Task<bool> RoleHasPermissionAsync(Guid roleId, Guid permissionId, Guid tenantId)
    {
        using var scope = Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().SetTenant(tenantId);
        var grants = await scope.ServiceProvider.GetRequiredService<IRolePermissionRepository>().GetByRoleAsync(roleId, tenantId, CancellationToken.None);
        return grants.Any(g => g.PermissionId == permissionId);
    }

    public async Task<string[]> RolesOfAsync(Guid userId, Guid tenantId)
    {
        using var scope = Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().SetTenant(tenantId);
        return (await scope.ServiceProvider.GetRequiredService<IUserRoleRepository>().GetRolesByUserAsync(userId, tenantId, CancellationToken.None)).ToArray();
    }

    /// <summary>An administrator's HTTP client of the tenant (a real token with exactly these permission claims).</summary>
    public async Task<HttpClient> AdminClientAsync(Guid tenantId, params string[] permissions) =>
        Client(await AdminTokenAsync(tenantId, permissions), tenantId);

    public const string UsersRead = "auth.users.read";
    public const string UsersUpdate = "auth.users.update";
    public const string UsersDelete = "auth.users.delete";
    public const string UsersCreate = "auth.users.create";
    public const string UsersAssignRole = "auth.users.assign-role";
    public const string RolesAssignPermission = "auth.roles.assign-permission";

    public static readonly string[] AllAdmin = [UsersRead, UsersUpdate, UsersDelete, UsersCreate, UsersAssignRole, RolesAssignPermission];

    /// <summary>A live refresh key of the account (bound to its current password, as every mint binds it); its raw token.</summary>
    public async Task<string> AddRefreshKeyAsync(Account account, Guid? sessionId = null)
    {
        var raw = $"refresh-{Guid.NewGuid():N}";
        using var scope = Factory.Services.CreateScope();
        var sp = scope.ServiceProvider;
        sp.GetRequiredService<TenantContext>().SetTenant(account.TenantId);
        var hasher = sp.GetRequiredService<IRefreshTokenHasher>();
        var row = new RefreshToken(account.Id, hasher.Hash(raw), DateTime.UtcNow.AddDays(7), "127.0.0.1", account.TenantId, TenantUser, "dl1",
            sessionId ?? Guid.NewGuid());
        Features.Auth.Services.SessionPasswordBinding.Bind(row, hasher, await Users.Find(u => u.Id == account.Id).FirstAsync());
        await sp.GetRequiredService<IRefreshTokenRepository>().CreateAsync(row, CancellationToken.None);
        return raw;
    }

    public async Task<RefreshToken?> KeyAsync(string raw, Guid tenantId)
    {
        using var scope = Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().SetTenant(tenantId);
        return await scope.ServiceProvider.GetRequiredService<IRefreshTokenRepository>().GetByTokenAsync(raw, CancellationToken.None);
    }

    public Task<long> LiveKeysAsync(Guid userId, Guid tenantId) =>
        RefreshRows.CountDocumentsAsync(r => r.UserId == userId && r.TenantId == tenantId && r.RevokedAt == null && r.ExpiresAt > DateTime.UtcNow);

    public Task<long> KeyRowsAsync(Guid userId, Guid tenantId) =>
        RefreshRows.CountDocumentsAsync(r => r.UserId == userId && r.TenantId == tenantId);

    public Task<List<TokenRevocation>> RecordsAsync(Guid userId, Guid tenantId) =>
        Revocations.Find(r => r.UserId == userId && r.TenantId == tenantId).SortBy(r => r.NotBeforeUtc).ToListAsync();

    public Task<List<BsonDocument>> TrailAsync(Guid tenantId) =>
        AuditRows.Find(new BsonDocument("TenantId", new BsonBinaryData(tenantId, GuidRepresentation.Standard))
                .Add("AttemptId", new BsonDocument("$exists", true)))
            .Sort(new BsonDocument("OccurredAtTicks", 1))
            .ToListAsync();

    public async Task<User?> UserAsync(Guid id) => await Users.Find(u => u.Id == id).FirstOrDefaultAsync();

    /// <summary>A real tenant token (no sid, as tests' administrators need none) carrying these permissions.</summary>
    public async Task<string> AdminTokenAsync(Guid tenantId, params string[] permissions)
    {
        var admin = await SeedAsync(tenantId);
        using var scope = Factory.Services.CreateScope();
        var user = await UserAsync(admin.Id);
        return scope.ServiceProvider.GetRequiredService<ITokenService>().GenerateAccessToken(user!, ["dl1-admin"], permissions, 60);
    }

    public static JwtSecurityToken Jwt(string token) => new JwtSecurityTokenHandler().ReadJwtToken(token);

    public static string? ErrorCode<T>(Response<T> response) => response.ErrorCodes?.FirstOrDefault()?.Code;

    public static async Task<JsonElement> JsonAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(text) ? "{}" : text);
        return document.RootElement.Clone();
    }

    public static Task<HttpResponseMessage> PostJsonAsync(HttpClient client, string url, object body) => client.PostAsJsonAsync(url, body);

    // ── doubles ────────────────────────────────────────────────────────────────────────────────────────

    public sealed class RecordingInvitations : ITenantUserInvitationEmailService
    {
        private readonly ConcurrentDictionary<string, string> _tokens = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The last set-password token mailed to the address (kept in memory only; never printed).</summary>
        public string? TokenOf(string email) => _tokens.TryGetValue(email, out var token) ? token : null;

        public bool Sent(string email) => _tokens.ContainsKey(email);

        public string BuildTenantSetPasswordUrl(string email, string setupToken) => "http://localhost/set-password?test";

        public Task SendTenantUserPasswordResetAsync(string email, string setupToken, CancellationToken ct) =>
            SendTenantUserInvitationAsync(email, setupToken, ct);

        public Task SendTenantUserInvitationAsync(string email, string setupToken, CancellationToken ct)
        {
            _tokens[email] = setupToken;
            return Task.CompletedTask;
        }
    }

    private sealed class Settings(ConcurrentDictionary<Guid, bool> mfaTenants) : ITenantLoginSettingsClient
    {
        public Task<TenantLoginSettingsSnapshot> GetAsync(Guid tenantId, CancellationToken ct)
        {
            var mfa = mfaTenants.ContainsKey(tenantId);
            return Task.FromResult(new TenantLoginSettingsSnapshot(
                tenantId, TwoFactorEnabled: mfa, MfaRequired: mfa, EmailLoginEnabled: true, PhoneLoginEnabled: false,
                PasswordMinLength: 8, PasswordRequireUppercase: false, PasswordRequireLowercase: false, PasswordRequireDigit: false,
                PasswordRequireSpecialChar: false, PasswordExpirationDays: null, SessionTimeoutMinutes: 60, RefreshTokenLifetimeDays: 7,
                MaxFailedLoginAttempts: 50, LockoutDurationMinutes: 15));
        }
    }

    private sealed class PassthroughPermissions : ITenantEffectivePermissionResolver
    {
        public Task<IReadOnlyList<string>> ResolveAsync(Guid tenantId, IEnumerable<string>? rolePermissions, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<string>>(rolePermissions?.ToArray() ?? []);
    }

    private sealed class RecordingOtp(ConcurrentQueue<(string Email, string Code)> sent) : IOtpDeliveryService
    {
        public Task SendEmailOtpAsync(Guid tenantId, string email, string code, DateTime expiresAtUtc, CancellationToken ct)
        {
            sent.Enqueue((email, code));
            return Task.CompletedTask;
        }
    }
}

/// <summary>Real time plus an offset a test moves forward (the production code reads it as its <see cref="TimeProvider"/>).</summary>
public sealed class ShiftableClock : TimeProvider
{
    private long _offsetTicks;

    public TimeSpan Offset
    {
        get => TimeSpan.FromTicks(Interlocked.Read(ref _offsetTicks));
        set => Interlocked.Exchange(ref _offsetTicks, value.Ticks);
    }

    public void Advance(TimeSpan by) => Interlocked.Add(ref _offsetTicks, by.Ticks);

    public override DateTimeOffset GetUtcNow() => DateTimeOffset.UtcNow + Offset;
}

/// <summary>
/// The race hook: a test arms a (point, user) pair; the production flow, reaching it, runs the test's action and (when
/// asked) waits until the test releases it. One-shot: the next pass goes straight through.
/// </summary>
public sealed class GateProbe : ISessionRevocationProbe
{
    private readonly ConcurrentDictionary<(SessionRevocationProbePoint, Guid), Gate> _gates = new();

    public Gate Arm(SessionRevocationProbePoint point, Guid subject, Func<Task>? onReached = null, bool block = true)
    {
        var gate = new Gate(onReached, block);
        _gates[(point, subject)] = gate;
        return gate;
    }

    public void Clear()
    {
        foreach (var gate in _gates.Values) gate.Release();
        _gates.Clear();
    }

    public async Task ReachedAsync(SessionRevocationProbePoint point, Guid tenantId, Guid userId, CancellationToken ct)
    {
        if (!_gates.TryRemove((point, userId), out var gate)) return;
        if (gate.OnReached is not null) await gate.OnReached();
        gate.SignalReached();
        if (gate.Blocks) await gate.Released.WaitAsync(TimeSpan.FromSeconds(60), ct);
    }

    public sealed class Gate(Func<Task>? onReached, bool block)
    {
        private readonly TaskCompletionSource _reached = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource _released = new(TaskCreationOptions.RunContinuationsAsynchronously);

        internal Func<Task>? OnReached { get; } = onReached;
        internal bool Blocks { get; } = block;
        internal Task Released => _released.Task;

        public Task Reached => _reached.Task.WaitAsync(TimeSpan.FromSeconds(60));

        internal void SignalReached() => _reached.TrySetResult();

        public void Release() => _released.TrySetResult();
    }
}

/// <summary>Armed faults: "member M fails for tenant T" (optionally after N successful calls of it for that tenant).</summary>
public sealed class RevocationFaults
{
    private readonly ConcurrentDictionary<(string Member, Guid Tenant), int> _armed = new();

    /// <param name="member">e.g. <c>ITokenRevocationRepository.CreateAsync</c>.</param>
    public void Fail(string member, Guid tenantId, int afterCalls = 0) => _armed[(member, tenantId)] = afterCalls;

    public void Clear() => _armed.Clear();

    internal bool ShouldFail(string member, IEnumerable<Guid> tenants)
    {
        foreach (var tenant in tenants)
        {
            var key = (member, tenant);
            while (_armed.TryGetValue(key, out var left))
            {
                if (left <= 0) return true;
                if (_armed.TryUpdate(key, left - 1, left)) return false;
            }
        }

        return false;
    }
}

/// <summary>A pass-through decorator of a production store that throws where a fault is armed for the call's tenant.</summary>
public class FaultProxy<T> : DispatchProxy where T : class
{
    private T _inner = null!;
    private RevocationFaults _faults = null!;

    public static T Wrap(T inner, RevocationFaults faults)
    {
        var proxy = Create<T, FaultProxy<T>>();
        var self = (FaultProxy<T>)(object)proxy;
        self._inner = inner;
        self._faults = faults;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        var member = $"{typeof(T).Name}.{targetMethod!.Name}";
        var tenants = (args ?? []).SelectMany(TenantsOf).ToArray();
        if (tenants.Length > 0 && _faults.ShouldFail(member, tenants))
        {
            // What the production store throws when its database fails: the audit writer its own "unavailable", a repository
            // the driver's error.
            throw typeof(T) == typeof(ISessionAccessAuditWriter)
                ? new SessionAccessAuditUnavailableException($"injected store failure (test): {member}")
                : new MongoClientException($"injected store failure (test): {member}");
        }

        try
        {
            return targetMethod.Invoke(_inner, args);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }

    private static IEnumerable<Guid> TenantsOf(object? arg) => arg switch
    {
        Guid g => [g],
        TokenRevocation r => [r.TenantId],
        SessionAccessAuditEntry e => [e.TenantId],
        _ => []
    };
}
