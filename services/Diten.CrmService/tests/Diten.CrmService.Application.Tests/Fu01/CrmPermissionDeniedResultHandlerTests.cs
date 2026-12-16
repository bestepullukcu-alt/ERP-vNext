using System.Security.Claims;
using Diten.CrmService.Api.Authorization;
using Diten.CrmService.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace Diten.CrmService.Application.Tests.Fu01;

/// <summary>
/// MOD-0149-FU01 AC-10 — the 403 handler alone (§4.2): only a PermissionRequirement refusal of an authenticated caller is
/// rewritten; every other Forbid goes to the default handler (which calls ForbidAsync and writes no body). The default
/// handler needs an IAuthenticationService in RequestServices (F-4), so a recording fake stands in.
/// </summary>
public sealed class CrmPermissionDeniedResultHandlerTests
{
    private static readonly AuthorizationPolicy Policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

    [Fact]
    public async Task Non_permission_failure_falls_back_to_default()
    {
        var (context, auth) = Context(authenticated: true);
        var next = new NextProbe();

        await Handler().HandleAsync(next.Invoke, context,
            Policy, PolicyAuthorizationResult.Forbid(AuthorizationFailure.Failed(new[] { new OtherRequirement() })));

        Assert.Equal((1, 403, 0L, false), (auth.Forbids, context.Response.StatusCode, context.Response.Body.Length, next.Called));
    }

    [Fact]
    public async Task Unauthenticated_forbid_falls_back_to_default()
    {
        var (context, auth) = Context(authenticated: false);
        var next = new NextProbe();

        await Handler().HandleAsync(next.Invoke, context,
            Policy, PolicyAuthorizationResult.Forbid(AuthorizationFailure.Failed(new[] { new PermissionRequirement("crm.account.update") })));

        Assert.Equal((1, 403, 0L, false), (auth.Forbids, context.Response.StatusCode, context.Response.Body.Length, next.Called));
    }

    [Fact]
    public async Task Two_missing_keys_are_both_named_once()
    {
        var (context, auth) = Context(authenticated: true);
        var next = new NextProbe();
        var failure = AuthorizationFailure.Failed(new IAuthorizationRequirement[]
        {
            new PermissionRequirement("crm.account.update"), new OtherRequirement(), new PermissionRequirement("Crm.Account.Read"),
            new PermissionRequirement("crm.account.update")
        });

        await Handler().HandleAsync(next.Invoke, context, Policy, PolicyAuthorizationResult.Forbid(failure));

        Assert.Equal((0, 403, false), (auth.Forbids, context.Response.StatusCode, next.Called));
        Assert.Equal("""{"data":null,"errors":["This needs crm.account.update and Crm.Account.Read.","permission_denied"],"statusCode":403,"isSuccessful":false}""",
            Body(context));
    }

    [Fact]
    public async Task Success_and_challenge_are_the_default_handler_s()
    {
        var (ok, okAuth) = Context(authenticated: true);
        var okNext = new NextProbe();
        await Handler().HandleAsync(okNext.Invoke, ok, Policy, PolicyAuthorizationResult.Success());

        var (challenged, challengedAuth) = Context(authenticated: false);
        var challengedNext = new NextProbe();
        await Handler().HandleAsync(challengedNext.Invoke, challenged, Policy, PolicyAuthorizationResult.Challenge());

        Assert.Equal((true, 0L, 0), (okNext.Called, ok.Response.Body.Length, okAuth.Forbids + okAuth.Challenges));
        Assert.Equal((false, 1, 401), (challengedNext.Called, challengedAuth.Challenges, challenged.Response.StatusCode));
    }

    private static CrmPermissionDeniedResultHandler Handler() => new(Options.Create(new Microsoft.AspNetCore.Mvc.JsonOptions()));

    private static (DefaultHttpContext Context, RecordingAuthentication Auth) Context(bool authenticated)
    {
        var auth = new RecordingAuthentication();
        var context = new DefaultHttpContext
        {
            RequestServices = new ServiceCollection().AddSingleton<IAuthenticationService>(auth).BuildServiceProvider(),
            User = authenticated
                ? new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("sub", Guid.NewGuid().ToString()) }, "Bearer"))
                : new ClaimsPrincipal(new ClaimsIdentity())
        };
        context.Response.Body = new MemoryStream();
        return (context, auth);
    }

    private static string Body(HttpContext context)
    {
        context.Response.Body.Position = 0;
        return new StreamReader(context.Response.Body).ReadToEnd();
    }

    private sealed class OtherRequirement : IAuthorizationRequirement;

    private sealed class NextProbe
    {
        public bool Called { get; private set; }

        public Task Invoke(HttpContext _)
        {
            Called = true;
            return Task.CompletedTask;
        }
    }

    private sealed class RecordingAuthentication : IAuthenticationService
    {
        public int Forbids { get; private set; }
        public int Challenges { get; private set; }

        public Task<AuthenticateResult> AuthenticateAsync(HttpContext context, string? scheme) => Task.FromResult(AuthenticateResult.NoResult());

        public Task ChallengeAsync(HttpContext context, string? scheme, AuthenticationProperties? properties)
        {
            Challenges++;
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        public Task ForbidAsync(HttpContext context, string? scheme, AuthenticationProperties? properties)
        {
            Forbids++;
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }

        public Task SignInAsync(HttpContext context, string? scheme, ClaimsPrincipal principal, AuthenticationProperties? properties) => Task.CompletedTask;

        public Task SignOutAsync(HttpContext context, string? scheme, AuthenticationProperties? properties) => Task.CompletedTask;
    }
}
