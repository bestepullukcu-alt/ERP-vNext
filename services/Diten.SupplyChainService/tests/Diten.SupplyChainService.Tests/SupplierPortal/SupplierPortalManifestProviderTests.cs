using System.Reflection;
using System.Text.RegularExpressions;
using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.SupplyChainService.Api.ModuleRegistration;
using Diten.SupplyChainService.Infrastructure.Features.SupplierPortal;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.SupplyChainService.Tests.SupplierPortal;

/// <summary>
/// T-0148-V1-CAT-01 (MOD-0148 pack §0.0 P4, §16 P4; WP-0148-P4 §3) — the page-less Supplier Portal manifest carries exactly
/// the two pack §14 keys, both scoped Tenant, no review key, spelled as Auth's explicit-grant-only constants. (a)…(f) are
/// plain unit facts; (g) sits in the class below, on the real Program.cs host. The reverse direction (every portal
/// endpoint key is declared here) arrives with DL-1's first endpoint (pack T-0148-V1-CAT-01).
/// </summary>
public sealed class SupplierPortalManifestProviderTests
{
    private const string ReadKey = "supplychain.supplier-portal.read";
    private const string SubmitKey = "supplychain.supplier-portal.submit";

    private static readonly ModuleManifestDocument Manifest = new SupplierPortalManifestProvider().GetManifest();

    private static readonly string[] ReflectedConstants = typeof(SupplierPortalPermissions)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
        .Select(f => (string)f.GetRawConstantValue()!)
        .ToArray();

    private static IReadOnlyList<ModuleManifestPermission> ApiPermissions => Manifest.ApiPermissions ?? [];

    [Fact] // CAT-01 (a)
    public void Cat01a_Identity_is_supplier_portal_tenant_assignable_with_no_pages()
    {
        Assert.Equal("supplier-portal", Manifest.ModuleCode);
        Assert.True(Manifest.IsTenantAssignable);
        Assert.False(Manifest.IsBaseline);
        Assert.NotNull(Manifest.Pages);
        Assert.Empty(Manifest.Pages);
    }

    [Fact] // CAT-01 (b)
    public void Cat01b_ApiPermissions_are_exactly_read_and_submit()
    {
        Assert.NotNull(Manifest.ApiPermissions);
        var keys = Manifest.ApiPermissions!.Select(p => p.PermissionKey).ToArray();
        Assert.Equal(2, keys.Length);
        Assert.Equal(keys.Length, keys.Distinct(StringComparer.Ordinal).Count());
        Assert.True(new HashSet<string>(keys, StringComparer.Ordinal).SetEquals([ReadKey, SubmitKey]),
            "ApiPermissions must be exactly { " + ReadKey + ", " + SubmitKey + " }, was { " + string.Join(", ", keys) + " }");
    }

    [Fact] // CAT-01 (c)
    public void Cat01c_Every_ApiPermission_scope_is_Tenant()
    {
        Assert.NotEmpty(ApiPermissions);
        Assert.All(ApiPermissions, p => Assert.True(string.Equals("Tenant", p.Scope, StringComparison.Ordinal),
            $"{p.PermissionKey}: scope '{p.Scope}', must be exactly 'Tenant' (it cannot be lowered once pushed)"));
    }

    [Fact] // CAT-01 (d)
    public void Cat01d_No_review_key()
    {
        Assert.NotEmpty(ApiPermissions);
        Assert.DoesNotContain(ApiPermissions, p => p.PermissionKey.EndsWith(".review", StringComparison.Ordinal));
        Assert.NotEmpty(ReflectedConstants);
        Assert.DoesNotContain(ReflectedConstants, c => c.EndsWith(".review", StringComparison.Ordinal));
    }

    [Fact] // CAT-01 (e)
    public void Cat01e_Reflected_constants_equal_declared_keys()
    {
        Assert.Equal(2, ReflectedConstants.Length);
        var constants = new HashSet<string>(ReflectedConstants, StringComparer.Ordinal);
        var declared = new HashSet<string>(ApiPermissions.Select(p => p.PermissionKey), StringComparer.Ordinal);
        Assert.True(constants.SetEquals(declared),
            "constants { " + string.Join(", ", constants) + " } vs manifest { " + string.Join(", ", declared) + " }");
        Assert.True(constants.SetEquals([ReadKey, SubmitKey]), "constants { " + string.Join(", ", constants) + " }");
    }

    [Fact] // CAT-01 (f)
    public void Cat01f_Keys_match_Auth_explicit_grant_only_spelling()
    {
        // Read as text from the repository: no build dependency on AuthService (CentralAuditDeclarationTests pattern).
        var auth = File.ReadAllText(Path.Combine(RepositoryRoot(), "services", "Diten.AuthService", "src", "Diten.AuthService.Domain",
            "Authorization", "ExplicitGrantOnlyPermissions.cs"));
        var declared = ApiPermissions.Select(p => p.PermissionKey).ToHashSet(StringComparer.Ordinal);
        foreach (var name in new[] { "SupplierPortalRead", "SupplierPortalSubmit" })
        {
            var match = Regex.Match(auth, $@"const\s+string\s+{name}\s*=\s*""(?<value>[^""]*)""");
            Assert.True(match.Success, $"Auth ExplicitGrantOnlyPermissions.{name} not found");
            Assert.True(declared.Contains(match.Groups["value"].Value),
                $"Auth {name} = \"{match.Groups["value"].Value}\" is not a manifest key: {{ {string.Join(", ", declared)} }}");
        }

        Assert.Equal(2, declared.Count);
    }

    private static string RepositoryRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "AGENTS.md"))) dir = dir.Parent;
        Assert.NotNull(dir);
        return dir!.FullName;
    }
}

/// <summary>
/// T-0148-V1-CAT-01 (g) — the provider is composed exactly once in the production container (CompositionRootGuardTests' host;
/// SUPPLYCHAIN_COMPOSITION_GUARD_MONGO_URI, red when unset). Outside the demand-seed condition, so it reaches the catalog
/// registration on every host.
/// </summary>
[Collection(Diten.SupplyChainService.Tests.CompositionRootGuardCollection.Name)]
public sealed class SupplierPortalManifestCompositionTests(Diten.SupplyChainService.Tests.CompositionRootGuardTests.Host host)
    : IClassFixture<Diten.SupplyChainService.Tests.CompositionRootGuardTests.Host>
{
    [Fact] // CAT-01 (g)
    public void Cat01g_Provider_is_composed_once()
    {
        var providers = host.Services.GetServices<IModuleManifestProvider>().ToArray();
        Assert.Single(providers, p => p is SupplierPortalManifestProvider);
        Assert.Single(providers, p => p.GetManifest().ModuleCode == "supplier-portal");
    }
}
