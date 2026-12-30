using System.Security.Claims;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Infrastructure.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.HcmService.Application.Tests.Tenancy;

/*
 * THE GUARD — TENANT CONTRADICTION IS REFUSED IN HcmService (BL-324, rule from BL-323 / DCP-004 §7.4).
 *
 * WHAT WAS WRONG. This service's tenant middleware never read the JWT. The `X-Tenant-Id` header alone named the
 * tenant, so an authenticated user of tenant A could send `X-Tenant-Id: B` and the service acted for B. HcmService
 * DOES authenticate — AddAuthentication + UseAuthentication, [Authorize] on every controller — and the middleware
 * runs AFTER UseAuthentication, so the token's tenant was available and simply never consulted.
 * [Authorize] proves WHO the caller is, not WHICH TENANT they may act for.
 *
 * THE RULE (owner decision 2026-08-29): header tenant ≠ JWT tenant → 400. A malformed request, not an access
 * decision; the caller wrote both values, so nothing is concealed by refusing it out loud.
 *
 * ⚠ NOT A VACUITY CHECK. A middleware that does NOTHING answers 200, which is neither 403 nor 404 — so a test
 * asserting only "not 403 and not 404" passes against the very defect this guard exists to catch. That weakness
 * was found in yesterday's BL-323 guard and is not repeated here: every case below asserts the request was
 * ACTUALLY REFUSED (the handler did not run), and the controls prove a middleware that refused EVERYTHING would
 * fail too.
 */
public sealed class TenantContradictionGuardTests
{
    private const string TenantHeader = "X-Tenant-Id";

    [Fact]
    public async Task Contradiction_is_refused_400_and_never_reaches_the_handler()
    {
        var (context, tenantContext, handlerRan) = await RunTenantMiddleware(Guid.NewGuid(), Guid.NewGuid());

        Assert.False(handlerRan(), "a contradicting request reached the handler");
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);

        // The header must not have won by default. Before this fix it always did.
        Assert.False(tenantContext.HasTenant, "a tenant was resolved from a contradicting request");
    }

    /// <summary>
    /// THE MEDIA TYPE, ON THE WIRE. Until 2026-08-30 this refusal DECLARED problem+json in the source and
    /// answered "application/json; charset=utf-8" to the caller: WriteProblemDetails assigned
    /// <c>Response.ContentType</c> and then called <c>WriteAsJsonAsync</c>, which overwrites it
    /// UNCONDITIONALLY. The declaration only survives as WriteAsJsonAsync's <c>contentType</c> PARAMETER.
    ///
    /// <para>⚠ This is asserted because the source cannot be read for it. Someone "tidying" the helper back
    /// into a <c>Response.ContentType = ...</c> assignment would leave every other test in this file green
    /// and silently put the wrong media type back on the wire — which is exactly how it went unnoticed the
    /// first time.</para>
    /// </summary>
    [Fact]
    public async Task The_refusal_declares_problem_json_on_the_wire()
    {
        var (context, _, handlerRan) = await RunTenantMiddleware(Guid.NewGuid(), Guid.NewGuid());

        // Vacuity guard: a middleware that never refused would leave ContentType null and "not json" would
        // be true for the wrong reason.
        Assert.False(handlerRan(), "the contradiction was not refused at all");
        Assert.Equal("application/problem+json", context.Response.ContentType);
    }

    [Fact]
    public async Task Contradiction_is_refused_and_the_refusal_is_never_403_or_404()
    {
        var (context, _, handlerRan) = await RunTenantMiddleware(Guid.NewGuid(), Guid.NewGuid());

        // ⚠ This assertion FIRST. Without it the test passes on a middleware that does nothing: a pass-through
        // answers 200, which is neither 403 nor 404, and the "never 403" claim would hold for the wrong reason.
        Assert.False(handlerRan(), "the contradiction was not refused at all");

        // 403 would be an access verdict on a request that cannot be evaluated at all; 404 would pretend the
        // ADDRESS is missing when it is the REQUEST that is malformed. DCP-004 §7.4 case 2's 404 is about a
        // RECORD, and is a different question from this one.
        Assert.NotEqual(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        Assert.NotEqual(StatusCodes.Status404NotFound, context.Response.StatusCode);
    }

    /// <summary>
    /// THE CONTROL. Without these, a middleware that refused EVERY request would pass the cases above.
    /// </summary>
    [Theory]
    [InlineData(true)]    // header and JWT agree
    [InlineData(false)]   // JWT only — the browser sent no header
    public async Task Control_a_request_that_does_not_contradict_itself_passes_through(bool withHeader)
    {
        var tenant = Guid.NewGuid();

        var (context, tenantContext, handlerRan) = await RunTenantMiddleware(
            tenant,
            withHeader ? tenant : null);

        Assert.True(handlerRan(), "a self-consistent request was refused");
        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        Assert.True(tenantContext.HasTenant);
        Assert.Equal(tenant, tenantContext.TenantId);
    }

    /// <summary>
    /// THE SOURCE, PINNED (DCP-004 §7.4). The verified token alone names the tenant. A header without a token tenant used to
    /// name one by itself; now it names nothing, and the handlers refuse a request that has no tenant.
    /// </summary>
    [Fact]
    public async Task Source_a_header_alone_names_no_tenant()
    {
        var (_, tenantContext, handlerRan) = await RunTenantMiddleware(jwtTenant: null, Guid.NewGuid());

        Assert.True(handlerRan(), "a request without a tenant is the handler's to refuse, not the middleware's");
        Assert.False(tenantContext.HasTenant, "the header named a tenant on its own");
    }

    /// <summary>A header without a value does not repeat the tenant of the token. (An HTTP test client leaves such a header out.)</summary>
    [Fact]
    public async Task A_header_without_a_value_is_refused_400()
    {
        var (context, tenantContext, handlerRan) = await RunTenantMiddleware(Guid.NewGuid(), headerTenant: null, rawHeader: string.Empty);

        Assert.False(handlerRan(), "a request with an empty tenant header reached the handler");
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.False(tenantContext.HasTenant);
    }

    /// <summary>Runs the REAL middleware over a request carrying the given tenant claim and/or header.</summary>
    private static async Task<(HttpContext Context, TenantContext Tenant, Func<bool> HandlerRan)>
        RunTenantMiddleware(Guid? jwtTenant, Guid? headerTenant, string? rawHeader = null)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Get;
        context.Request.Path = "/api/employees";
        context.Response.Body = new MemoryStream();

        if (jwtTenant.HasValue)
        {
            context.User = new ClaimsPrincipal(
                new ClaimsIdentity([new Claim("tenant_id", jwtTenant.Value.ToString())], "test"));
        }

        if (headerTenant.HasValue)
        {
            context.Request.Headers[TenantHeader] = headerTenant.Value.ToString();
        }

        if (rawHeader is not null)
        {
            context.Request.Headers[TenantHeader] = rawHeader;
        }

        var ran = false;
        var middleware = new TenantResolutionMiddleware(
            _ =>
            {
                ran = true;
                return Task.CompletedTask;
            },
            NullLogger<TenantResolutionMiddleware>.Instance);

        var tenantContext = new TenantContext();
        await middleware.InvokeAsync(context, tenantContext);

        return (context, tenantContext, () => ran);
    }
}
