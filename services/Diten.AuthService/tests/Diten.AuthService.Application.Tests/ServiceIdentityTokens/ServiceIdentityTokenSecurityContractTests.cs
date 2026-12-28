using System.Text;
using System.Text.Json;
using Diten.AuthService.Api.Security;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Commands;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Validators;
using Diten.AuthService.Api.Controllers.Internal;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Features.ServiceIdentityTokens;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Diten.AuthService.Application.Tests.ServiceIdentityTokens;

public sealed class ServiceIdentityTokenSecurityContractTests
{
    [Fact]
    public async Task Parser_accepts_only_exact_two_field_body()
    {
        var tenantId = Guid.NewGuid();
        await using var body = new MemoryStream(Encoding.UTF8.GetBytes($"{{\"tenantId\":\"{tenantId:D}\",\"audience\":\"TRUSTED_AUDIT_SOURCE_INGEST\"}}"));
        var parsed = await ServiceIdentityTokenRequestParser.ParseAsync(body, CancellationToken.None);
        Assert.Equal(tenantId, parsed.TenantId);
        Assert.Equal("TRUSTED_AUDIT_SOURCE_INGEST", parsed.Audience);
    }

    [Theory]
    [InlineData("{\"tenantId\":\"00000000-0000-0000-0000-000000000001\",\"audience\":\"A\",\"extra\":1}")]
    [InlineData("{\"tenantId\":\"00000000-0000-0000-0000-000000000001\",\"tenantId\":\"00000000-0000-0000-0000-000000000001\",\"audience\":\"A\"}")]
    [InlineData("{\"tenantId\":\"00000000-0000-0000-0000-000000000001\",\"audience\":\" A\"}")]
    public async Task Parser_rejects_unknown_duplicate_and_trim_drift(string json)
    {
        await using var body = new MemoryStream(Encoding.UTF8.GetBytes(json));
        await Assert.ThrowsAsync<JsonException>(() => ServiceIdentityTokenRequestParser.ParseAsync(body, CancellationToken.None));
    }

    [Fact]
    public async Task Parser_enforces_stream_limit_without_content_length()
    {
        await using var body = new MemoryStream(Encoding.UTF8.GetBytes(new string('x', 1025)));
        await Assert.ThrowsAsync<ServiceIdentityRequestTooLargeException>(() =>
            ServiceIdentityTokenRequestParser.ParseAsync(body, CancellationToken.None));
    }

    [Theory]
    [InlineData("application/json", true)]
    [InlineData("application/json; charset=utf-8", true)]
    [InlineData("text/json", false)]
    [InlineData("application/json; charset=ascii", false)]
    [InlineData(null, false)]
    public void Transport_contract_is_strict(string? contentType, bool expected) =>
        Assert.Equal(expected, ServiceIdentityTokenTransportContract.IsSupportedContentType(contentType));

    [Theory]
    [InlineData("client", 128, true)]
    [InlineData(" client", 128, false)]
    [InlineData("client\n", 128, false)]
    [InlineData("client,other", 128, false)]
    public void Header_contract_rejects_trim_and_control_drift(string value, int max, bool expected) =>
        Assert.Equal(expected, ServiceIdentityTokenTransportContract.IsExactValue(value, max));

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("?tenantId=spoofed", false)]
    public void Query_contract_allows_no_authority_in_url(string? query, bool expected) =>
        Assert.Equal(expected, ServiceIdentityTokenTransportContract.HasNoQuery(query));

    [Theory]
    [InlineData(" client", "secret", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("client", "secret\n", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("client", "secret", "OTHER")]
    [InlineData("client,other", "secret", "TRUSTED_AUDIT_SOURCE_INGEST")]
    public void Validator_mirrors_transport_boundaries(string client, string secret, string audience)
    {
        var result = new IssueServiceIdentityTokenValidator().Validate(new IssueServiceIdentityTokenCommand(
            client, secret, Guid.NewGuid(), audience));
        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    public void Validator_accepts_only_each_exact_bounded_audience(string audience)
    {
        var result = new IssueServiceIdentityTokenValidator().Validate(new IssueServiceIdentityTokenCommand(
            "client", "secret", Guid.NewGuid(), audience));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("trusted_workflow_consumer")]
    [InlineData("TRUSTED_WORKFLOW_CONSUMER ")]
    [InlineData("TRUSTED_WORKFLOW_CONSUMER,TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("trusted_reference_data_consumer")]
    [InlineData("TRUSTED_REFERENCE_DATA_CONSUMER ")]
    [InlineData("TRUSTED_REFERENCE_DATA_CONSUMER,TRUSTED_WORKFLOW_CONSUMER")]
    // MOD-0033-FU03 DL-1 AC-6: the decision record's example name, case, trim, prefix and list drift of the new audience.
    [InlineData("MDM_REFERENCE_READ")]
    [InlineData("trusted_mdm_reference_consumer")]
    [InlineData("Trusted_Mdm_Reference_Consumer")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER ")]
    [InlineData("TRUSTED_MDM_REFERENCE")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER_X")]
    [InlineData("TRUSTED_DOCUMENT_REPOSITORY_CONSUMER")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER,TRUSTED_AUDIT_SOURCE_INGEST")]
    // MOD-0033-FU04 DL-1 AC-7: Failure Path row 1 — trailing space, case, comma list and the example name of the new audience.
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER ")]
    [InlineData(" TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("trusted_supplier_eligibility_consumer")]
    [InlineData("Trusted_Supplier_Eligibility_Consumer")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER,TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("SUPPLIER_ELIGIBILITY_READ")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER_X")]
    public void Validator_rejects_case_trim_and_multi_audience_drift(string audience)
    {
        var result = new IssueServiceIdentityTokenValidator().Validate(new IssueServiceIdentityTokenCommand(
            "client", "secret", Guid.NewGuid(), audience));

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Parser_accepts_the_new_audience_in_the_unchanged_two_field_body()
    {
        var tenantId = Guid.NewGuid();
        await using var body = new MemoryStream(Encoding.UTF8.GetBytes(
            $"{{\"tenantId\":\"{tenantId:D}\",\"audience\":\"TRUSTED_MDM_REFERENCE_CONSUMER\"}}"));
        var parsed = await ServiceIdentityTokenRequestParser.ParseAsync(body, CancellationToken.None);
        Assert.Equal(tenantId, parsed.TenantId);
        Assert.Equal("TRUSTED_MDM_REFERENCE_CONSUMER", parsed.Audience);
    }

    // AC-2 security contract: a reference client's token names MDM as its one receiver. It validates for
    // TRUSTED_MDM_REFERENCE_CONSUMER and for no audience Platform accepts — one audience = one receiver.
    [Theory]
    [InlineData("svc-manufacturing", "Diten.Manufacturing")]
    [InlineData("svc-supplychain", "Diten.SupplyChain")]
    [InlineData("svc-goal", "Diten.GOAL")]
    // MOD-0033-FU05 DL-1 AC-4: Platform's token names MDM; no receiver audience of Platform itself accepts it.
    [InlineData("svc-platform", "Diten.Platform")]
    public void Reference_client_token_validates_only_for_the_mdm_receiver_audience(string clientCode, string serviceName)
    {
        using var rsa = System.Security.Cryptography.RSA.Create(2048);
        var issuer = new Diten.AuthService.Infrastructure.Services.ServiceIdentityTokenIssuer(
            Microsoft.Extensions.Options.Options.Create(new Diten.AuthService.Infrastructure.Settings.ServiceIdentityTokenIssuerOptions
            {
                Issuer = "https://auth.local",
                ActiveKeyId = "service-key-1",
                ActivePrivateKeyPem = rsa.ExportPkcs8PrivateKeyPem(),
                TokenLifetimeSeconds = 300
            }), TimeProvider.System);
        var subject = Diten.AuthService.Domain.Entities.ServiceClientIdentityIds.FromClientCode(clientCode);
        var tenantId = Guid.NewGuid();
        var token = issuer.Issue(subject, serviceName, tenantId, "TRUSTED_MDM_REFERENCE_CONSUMER").AccessToken;
        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        Microsoft.IdentityModel.Tokens.TokenValidationParameters For(string audience) => new()
        {
            ValidateIssuer = true,
            ValidIssuer = "https://auth.local",
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.RsaSecurityKey(rsa.ExportParameters(false)) { KeyId = "service-key-1" },
            ValidAlgorithms = [Microsoft.IdentityModel.Tokens.SecurityAlgorithms.RsaSha256]
        };

        var principal = handler.ValidateToken(token, For("TRUSTED_MDM_REFERENCE_CONSUMER"), out var validated);

        Assert.Equal(Microsoft.IdentityModel.Tokens.SecurityAlgorithms.RsaSha256,
            ((System.IdentityModel.Tokens.Jwt.JwtSecurityToken)validated).Header.Alg);
        Assert.Equal("service-key-1", ((System.IdentityModel.Tokens.Jwt.JwtSecurityToken)validated).Header.Kid);
        Assert.Equal(subject.ToString("D"), ((System.IdentityModel.Tokens.Jwt.JwtSecurityToken)validated).Subject);
        Assert.Equal(serviceName, principal.FindFirst("service_name")?.Value);
        Assert.Equal(tenantId.ToString("D"), principal.FindFirst("tenant_id")?.Value);
        Assert.Equal(300, (int)(validated.ValidTo - validated.ValidFrom).TotalSeconds);
        foreach (var platformAudience in new[]
                 {
                     "TRUSTED_AUDIT_SOURCE_INGEST", "TRUSTED_WORKFLOW_CONSUMER", "TRUSTED_REFERENCE_DATA_CONSUMER",
                     "TRUSTED_DOCUMENT_REPOSITORY_CONSUMER", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER"
                 })
            Assert.ThrowsAny<Microsoft.IdentityModel.Tokens.SecurityTokenInvalidAudienceException>(
                () => handler.ValidateToken(token, For(platformAudience), out _));
    }

    // MOD-0033-FU04 DL-1 AC-2 security contract: the supplier eligibility token names Procurement as its one receiver.
    // It validates for TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER and for no other audience — one audience = one receiver.
    [Fact]
    public void Supplier_eligibility_token_validates_only_for_the_procurement_receiver_audience()
    {
        using var rsa = System.Security.Cryptography.RSA.Create(2048);
        var issuer = new Diten.AuthService.Infrastructure.Services.ServiceIdentityTokenIssuer(
            Microsoft.Extensions.Options.Options.Create(new Diten.AuthService.Infrastructure.Settings.ServiceIdentityTokenIssuerOptions
            {
                Issuer = "https://auth.local",
                ActiveKeyId = "service-key-1",
                ActivePrivateKeyPem = rsa.ExportPkcs8PrivateKeyPem(),
                TokenLifetimeSeconds = 300
            }), TimeProvider.System);
        var subject = Diten.AuthService.Domain.Entities.ServiceClientIdentityIds.FromClientCode("svc-supplychain-supplier-eligibility");
        var tenantId = Guid.NewGuid();
        var token = issuer.Issue(subject, "Diten.SupplyChain", tenantId, "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER").AccessToken;
        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        Microsoft.IdentityModel.Tokens.TokenValidationParameters For(string audience) => new()
        {
            ValidateIssuer = true,
            ValidIssuer = "https://auth.local",
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.RsaSecurityKey(rsa.ExportParameters(false)) { KeyId = "service-key-1" },
            ValidAlgorithms = [Microsoft.IdentityModel.Tokens.SecurityAlgorithms.RsaSha256]
        };

        var principal = handler.ValidateToken(token, For("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER"), out var validated);

        var jwt = (System.IdentityModel.Tokens.Jwt.JwtSecurityToken)validated;
        Assert.Equal(Microsoft.IdentityModel.Tokens.SecurityAlgorithms.RsaSha256, jwt.Header.Alg);
        Assert.Equal("service-key-1", jwt.Header.Kid);
        Assert.Equal(subject.ToString("D"), jwt.Subject);
        Assert.Equal("Diten.SupplyChain", principal.FindFirst("service_name")?.Value);
        Assert.Equal(tenantId.ToString("D"), principal.FindFirst("tenant_id")?.Value);
        Assert.Equal(300, (int)(validated.ValidTo - validated.ValidFrom).TotalSeconds);
        foreach (var otherAudience in new[]
                 {
                     "TRUSTED_AUDIT_SOURCE_INGEST", "TRUSTED_WORKFLOW_CONSUMER", "TRUSTED_REFERENCE_DATA_CONSUMER",
                     "TRUSTED_MDM_REFERENCE_CONSUMER", "TRUSTED_DOCUMENT_REPOSITORY_CONSUMER"
                 })
            Assert.ThrowsAny<Microsoft.IdentityModel.Tokens.SecurityTokenInvalidAudienceException>(
                () => handler.ValidateToken(token, For(otherAudience), out _));
    }

    [Fact]
    public async Task Parser_accepts_the_supplier_eligibility_audience_in_the_unchanged_two_field_body()
    {
        var tenantId = Guid.NewGuid();
        await using var body = new MemoryStream(Encoding.UTF8.GetBytes(
            $"{{\"tenantId\":\"{tenantId:D}\",\"audience\":\"TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER\"}}"));
        var parsed = await ServiceIdentityTokenRequestParser.ParseAsync(body, CancellationToken.None);
        Assert.Equal(tenantId, parsed.TenantId);
        Assert.Equal("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER", parsed.Audience);
    }

    [Fact]
    public async Task Controller_rethrows_caller_cancellation_even_when_pipeline_returns_500_envelope()
    {
        using var cancellation = new CancellationTokenSource();
        var controller = new InternalServiceIdentityTokensController(new CancelThenReturnMediator(cancellation))
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        controller.Request.ContentType = "application/json";
        controller.Request.Headers["X-Service-Client-Id"] = "mdm-client";
        controller.Request.Headers["X-Service-Client-Secret"] = "secret";
        controller.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(
            $"{{\"tenantId\":\"{Guid.NewGuid():D}\",\"audience\":\"TRUSTED_AUDIT_SOURCE_INGEST\"}}"));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => controller.Issue(cancellation.Token));
    }

    private sealed class CancelThenReturnMediator(CancellationTokenSource cancellation) : IMediator
    {
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            cancellation.Cancel();
            object response = Response<ServiceIdentityTokenResponse>.Fail("swallowed cancellation", 500);
            return Task.FromResult((TResponse)response);
        }

        public Task<object?> Send(object request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest => throw new NotSupportedException();
        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task Publish(object notification, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default) where TNotification : INotification => throw new NotSupportedException();
    }
}
