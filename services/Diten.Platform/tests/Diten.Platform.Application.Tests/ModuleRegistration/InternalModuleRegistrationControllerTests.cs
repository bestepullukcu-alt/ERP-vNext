using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.Platform.API.Controllers.Internal;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.ModuleRegistration;
using Diten.Platform.Common.Tenancy;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Text.Json;
using Xunit;

namespace Diten.Platform.Application.Tests.ModuleRegistration;

public sealed class InternalModuleRegistrationControllerTests
{
    [Fact]
    public async Task Rejected_credential_never_dispatches_reconcile()
    {
        var mediator = new Mock<IMediator>();
        var controller = BuildController(mediator, ModuleRegistrationAuthenticationResult.Rejected);

        var result = await controller.RegisterManifest(ProductManifest(), CancellationToken.None);

        Assert.Equal(401, Assert.IsAssignableFrom<ObjectResult>(result).StatusCode);
        mediator.Verify(x => x.Send(It.IsAny<RegisterModuleManifestCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Rejection_response_never_echoes_credential_secret()
    {
        var mediator = new Mock<IMediator>();
        var logger = new RecordingLogger<InternalModuleRegistrationController>();
        var controller = BuildController(mediator, ModuleRegistrationAuthenticationResult.Rejected, logger: logger);
        var secret = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        controller.Request.Headers["X-Module-Registration-Credential"] = secret;

        var result = await controller.RegisterManifest(ProductManifest(), CancellationToken.None);
        var responseJson = JsonSerializer.Serialize(Assert.IsAssignableFrom<ObjectResult>(result).Value);

        Assert.DoesNotContain(secret, responseJson, StringComparison.Ordinal);
        Assert.DoesNotContain(logger.Messages, message => message.Contains(secret, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Successful_registration_log_and_response_never_contain_supplied_secret()
    {
        var mediator = SuccessfulMediator();
        var logger = new RecordingLogger<InternalModuleRegistrationController>();
        var controller = BuildController(mediator, new(true, "DITENMDMSERVICE"), logger: logger);
        var secret = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        controller.Request.Headers["X-Module-Registration-Credential"] = secret;

        var result = await controller.RegisterManifest(ProductManifest(), CancellationToken.None);
        var responseJson = JsonSerializer.Serialize(Assert.IsAssignableFrom<ObjectResult>(result).Value);

        Assert.DoesNotContain(secret, responseJson, StringComparison.Ordinal);
        Assert.DoesNotContain(logger.Messages, message => message.Contains(secret, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Protected_product_never_falls_back_to_valid_shared_internal_key()
    {
        var mediator = new Mock<IMediator>();
        var sharedSecret = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        var controller = BuildController(mediator, ModuleRegistrationAuthenticationResult.Rejected, sharedSecret);
        controller.Request.Headers["X-Internal-Api-Key"] = sharedSecret;

        var result = await controller.RegisterManifest(ProductManifest(), CancellationToken.None);

        Assert.Equal(401, Assert.IsAssignableFrom<ObjectResult>(result).StatusCode);
        mediator.Verify(x => x.Send(It.IsAny<RegisterModuleManifestCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Authenticated_mdm_owner_is_added_server_side_to_command()
    {
        var mediator = SuccessfulMediator();
        var controller = BuildController(mediator, new(true, "DITENMDMSERVICE"));

        // MOD-0049-FU01 FIX-01 — the owner is what the CREDENTIAL says; the body's Service only has to agree with it
        // (in any spelling the catalogue's canonical key reads the same).
        await controller.RegisterManifest(ProductManifest() with { Service = "Diten-Mdm Service" }, CancellationToken.None);

        mediator.Verify(x => x.Send(
            It.Is<RegisterModuleManifestCommand>(c => c.TrustedProducerOwnerCode == "DITENMDMSERVICE"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // ── MOD-0049-FU01 FIX-01 — the credential is for every manifest of ITS service, and for no other service's ──

    [Theory]
    [InlineData("business-partner-master", "BusinessPartnerMaster")]
    [InlineData("brand-product-master", "BrandProductMaster")]
    [InlineData("a-module-mdm-adds-tomorrow", "Tomorrow")]
    public async Task FIX01_the_mdm_credential_registers_every_manifest_of_the_mdm_service(string moduleCode, string moduleName)
    {
        var mediator = SuccessfulMediator();
        var controller = BuildController(mediator, new(true, "DITENMDMSERVICE"));
        controller.Request.Headers["X-Module-Registration-Credential-Id"] = $"test-{Guid.NewGuid():N}";
        controller.Request.Headers["X-Module-Registration-Credential"] = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        var manifest = ProductManifest() with { ModuleCode = moduleCode, ModuleName = moduleName };

        var result = await controller.RegisterManifest(manifest, CancellationToken.None);

        Assert.Equal(200, Assert.IsAssignableFrom<ObjectResult>(result).StatusCode);
        mediator.Verify(x => x.Send(
            It.Is<RegisterModuleManifestCommand>(c => c.Manifest == manifest && c.TrustedProducerOwnerCode == "DITENMDMSERVICE"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("DitenInventoryService")]
    [InlineData("untrusted-body-value")]
    [InlineData("")]
    public async Task FIX01_the_mdm_credential_cannot_register_another_services_manifest(string service)
    {
        var mediator = SuccessfulMediator();
        var controller = BuildController(mediator, new(true, "DITENMDMSERVICE"));
        controller.Request.Headers["X-Module-Registration-Credential-Id"] = $"test-{Guid.NewGuid():N}";
        var manifest = ProductManifest() with { ModuleCode = "inventory-ledger", Service = service };

        var result = await controller.RegisterManifest(manifest, CancellationToken.None);

        Assert.Equal(403, Assert.IsAssignableFrom<ObjectResult>(result).StatusCode);
        mediator.Verify(x => x.Send(It.IsAny<RegisterModuleManifestCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task FIX01_a_protected_module_whose_body_names_another_service_is_refused_too()
    {
        var mediator = SuccessfulMediator();
        var controller = BuildController(mediator, new(true, "DITENMDMSERVICE"));

        var result = await controller.RegisterManifest(ProductManifest() with { Service = "untrusted-body-value" }, CancellationToken.None);

        Assert.Equal(403, Assert.IsAssignableFrom<ObjectResult>(result).StatusCode);
        mediator.Verify(x => x.Send(It.IsAny<RegisterModuleManifestCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(true, 200)]
    [InlineData(false, 401)]
    public async Task FIX01_the_secret_decides_with_the_real_authenticator(bool rightSecret, int expectedStatus)
    {
        var identifier = $"test-{Guid.NewGuid():N}";
        var secret = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        var authenticator = new ModuleRegistrationCredentialAuthenticator(
            Microsoft.Extensions.Options.Options.Create(new Diten.Platform.API.Configuration.ModuleRegistrationCredentialOptions
            {
                Mdm = new() { Identifier = identifier, ActiveSecret = secret }
            }),
            TimeProvider.System);
        var mediator = SuccessfulMediator();
        // The shared key is valid AND sent: a credential that was offered and refused never falls back to it.
        var sharedSecret = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        var controller = BuildControllerWith(mediator, authenticator, sharedSecret);
        controller.Request.Headers["X-Internal-Api-Key"] = sharedSecret;
        controller.Request.Headers["X-Module-Registration-Credential-Id"] = identifier;
        controller.Request.Headers["X-Module-Registration-Credential"] =
            rightSecret ? secret : Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        var manifest = ProductManifest() with { ModuleCode = "business-partner-master", ModuleName = "BusinessPartnerMaster" };

        var result = await controller.RegisterManifest(manifest, CancellationToken.None);

        Assert.Equal(expectedStatus, Assert.IsAssignableFrom<ObjectResult>(result).StatusCode);
        mediator.Verify(
            x => x.Send(It.IsAny<RegisterModuleManifestCommand>(), It.IsAny<CancellationToken>()),
            rightSecret ? Times.Once : Times.Never);
    }

    [Fact]
    public async Task FIX01_the_headerless_shared_key_path_is_unchanged_for_an_mdm_module_code()
    {
        // Not narrowed by FIX-01 (reported as a separate finding): the shared key registers any code but the two
        // credential-only ones, with no producer attached.
        var mediator = SuccessfulMediator();
        var sharedSecret = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        var controller = BuildController(mediator, ModuleRegistrationAuthenticationResult.Rejected, sharedSecret);
        controller.Request.Headers["X-Internal-Api-Key"] = sharedSecret;
        var manifest = ProductManifest() with { ModuleCode = "business-partner-master" };

        var result = await controller.RegisterManifest(manifest, CancellationToken.None);

        Assert.Equal(200, Assert.IsAssignableFrom<ObjectResult>(result).StatusCode);
        mediator.Verify(x => x.Send(
            It.Is<RegisterModuleManifestCommand>(c => c.TrustedProducerOwnerCode == null),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task FIX01_a_wrong_shared_key_without_credential_headers_is_still_401()
    {
        var mediator = SuccessfulMediator();
        var controller = BuildController(mediator, new(true, "DITENMDMSERVICE"));
        controller.Request.Headers["X-Internal-Api-Key"] = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

        var result = await controller.RegisterManifest(
            ProductManifest() with { ModuleCode = "business-partner-master" }, CancellationToken.None);

        Assert.Equal(401, Assert.IsAssignableFrom<ObjectResult>(result).StatusCode);
        mediator.Verify(x => x.Send(It.IsAny<RegisterModuleManifestCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Legal_entity_keeps_existing_manifest_semantics_after_credential_transport()
    {
        var mediator = SuccessfulMediator();
        var controller = BuildController(mediator, new(true, "DITENMDMSERVICE"));
        var legalEntity = ProductManifest() with { ModuleCode = "legal-entity", ModuleName = "LegalEntity" };

        await controller.RegisterManifest(legalEntity, CancellationToken.None);

        mediator.Verify(x => x.Send(
            It.Is<RegisterModuleManifestCommand>(c => c.Manifest == legalEntity),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Authenticated_mdm_credential_cannot_register_a_module_of_a_service_it_is_not_bound_to()
    {
        // MOD-0049-FU01 FIX-01 (Beste 2026-11-19) — was "…cannot_register_an_unknown_module_mapping" (401 for every
        // code but two). The boundary is now the SERVICE, not a list of codes: an unknown code of another service.
        var mediator = SuccessfulMediator();
        var controller = BuildController(mediator, new(true, "DITENMDMSERVICE"));
        var unknown = ProductManifest() with { ModuleCode = "unknown-module", Service = "SomeOtherService" };
        controller.Request.Headers["X-Module-Registration-Credential-Id"] = $"test-{Guid.NewGuid():N}";

        var result = await controller.RegisterManifest(unknown, CancellationToken.None);

        Assert.Equal(403, Assert.IsAssignableFrom<ObjectResult>(result).StatusCode);
        mediator.Verify(x => x.Send(It.IsAny<RegisterModuleManifestCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Non_mdm_manifest_preserves_legacy_internal_key_transport()
    {
        var mediator = SuccessfulMediator();
        var sharedSecret = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        var controller = BuildController(mediator, ModuleRegistrationAuthenticationResult.Rejected, sharedSecret);
        controller.Request.Headers["X-Internal-Api-Key"] = sharedSecret;
        var manifest = ProductManifest() with { ModuleCode = "developer-enablement-module" };

        await controller.RegisterManifest(manifest, CancellationToken.None);

        mediator.Verify(x => x.Send(
            It.Is<RegisterModuleManifestCommand>(c => c.Manifest == manifest && c.TrustedProducerOwnerCode == null),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    private static InternalModuleRegistrationController BuildController(
        Mock<IMediator> mediator,
        ModuleRegistrationAuthenticationResult authentication,
        string? sharedSecret = null,
        ILogger<InternalModuleRegistrationController>? logger = null)
    {
        var authenticator = new Mock<IModuleRegistrationCredentialAuthenticator>();
        authenticator.Setup(x => x.Authenticate(It.IsAny<string?>(), It.IsAny<string?>())).Returns(authentication);
        return BuildControllerWith(mediator, authenticator.Object, sharedSecret, logger);
    }

    private static InternalModuleRegistrationController BuildControllerWith(
        Mock<IMediator> mediator,
        IModuleRegistrationCredentialAuthenticator authenticator,
        string? sharedSecret = null,
        ILogger<InternalModuleRegistrationController>? logger = null)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AuthService:InternalApiKey"] = sharedSecret ?? Convert.ToBase64String(Guid.NewGuid().ToByteArray())
            })
            .Build();
        var controller = new InternalModuleRegistrationController(
            mediator.Object,
            authenticator,
            configuration,
            new TenantContext(),
            logger ?? NullLogger<InternalModuleRegistrationController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        return controller;
    }

    private static Mock<IMediator> SuccessfulMediator()
    {
        var mediator = new Mock<IMediator>();
        mediator.Setup(x => x.Send(It.IsAny<RegisterModuleManifestCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response<ModuleManifestReconcileResult>.Success(
                data: new ModuleManifestReconcileResult("PRODUCT-ITEM-SKU-MASTER", "created", 0, 0, 0, []),
                statusCode: 200));
        return mediator;
    }

    private static ModuleManifestDocument ProductManifest() =>
        new("product-item-sku-master", "ProductItemSkuMaster", "Product", "MasterDataManagement", "DitenMdmService", "1.0.0", true, 10, []);

    private sealed class RecordingLogger<T> : ILogger<T>
    {
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Messages.Add(formatter(state, exception));
    }
}
