using System.Reflection;
using System.Text.RegularExpressions;
using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.Platform.API.Controllers;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.Leave;
using Diten.Platform.Application.Features.Leave.SelfRegistration;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>
/// MOD-0280-FU02 — what must stay true in every slice, read from the production assembly and sources and compared with
/// <see cref="LeaveExpectations"/>. A new command, reason code, key or page that is not listed there turns a test red.
/// </summary>
public sealed class LeaveGuardTests
{
    private const string FeatureNamespace = "Diten.Platform.Application.Features.Leave";

    // ── Business events ─────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Every_write_command_has_its_business_event()
    {
        var commands = WriteCommands().ToList();

        // Both ways: a command nobody listed, and a listed command that is gone.
        Assert.Equal(LeaveExpectations.Events.Keys.Order(), commands.Select(c => c.Name).Order());

        foreach (var command in commands)
        {
            Assert.True(typeof(IAuditableCommand).IsAssignableFrom(command), $"{command.Name} is not audited");
            Assert.True(typeof(IAuditMetadataProvider).IsAssignableFrom(command), $"{command.Name} has no audit metadata");
            Assert.Contains(LeaveExpectations.Events[command.Name].Event, EventsNamedByTheHandlerOf(command));
        }
    }

    /// <summary>Every request of the module that is not a query.</summary>
    private static IEnumerable<Type> WriteCommands() => FeatureTypes()
        .Where(type => typeof(IBaseRequest).IsAssignableFrom(type) && !type.Name.EndsWith("Query", StringComparison.Ordinal));

    private static IReadOnlyList<string> EventsNamedByTheHandlerOf(Type command)
    {
        var handler = Assert.Single(FeatureTypes(), type => type.GetInterfaces().Any(i =>
            i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>) && i.GetGenericArguments()[0] == command));
        var file = Assert.Single(FeatureFiles(), path => Path.GetFileNameWithoutExtension(path) == handler.Name);
        return Regex.Matches(Code(File.ReadAllText(file)), @"\bLeaveEvents\.(\w+)")
            .Select(match => (string)typeof(LeaveEvents).GetField(match.Groups[1].Value)!.GetRawConstantValue()!)
            .ToList();
    }

    // ── Reason codes ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Every_reason_code_is_in_the_packs_table_and_named_by_another_leave_test()
    {
        var codes = Constants(typeof(LeaveReasonCodes));
        Assert.Equal(LeaveExpectations.ReasonCodes.Keys.Order(), codes.Values.Order());

        // Written once: a second literal would be a code this scan does not see.
        foreach (var file in FeatureFiles().Append(ControllerFile()).Append(StoreFile()))
        {
            var literals = Regex.Matches(Code(File.ReadAllText(file)), @"""(LEAVE_\w*)").Select(m => m.Groups[1].Value).ToList();
            Assert.Equal(Path.GetFileName(file) == "LeaveModels.cs" ? codes.Values.Order() : [], literals.Order());
        }

        // The status table and this file list codes; only a test that produces one for its own reason counts.
        var tests = Directory.EnumerateFiles(TestRoot(), "*.cs")
            .Where(file => Path.GetFileName(file) is not ("LeaveGuardTests.cs" or "LeaveExpectations.cs" or "LeaveReasonCodeStatusMongoTests.cs"))
            .Select(file => Code(File.ReadAllText(file)))
            .ToList();
        Assert.All(tests, code => Assert.DoesNotMatch(@"\bSkip\s*=", code));
        var unnamed = codes.Where(code => !tests.Any(test => Regex.IsMatch(test, $@"\bLeaveReasonCodes\.{code.Key}\b"))).ToList();
        Assert.True(unnamed.Count == 0, "No leave test measures: " + string.Join(", ", unnamed.Select(code => code.Value)));
    }

    // ── Keys, endpoints and the manifest ────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Every_action_asks_for_its_own_key()
    {
        var actions = Actions();
        Assert.Equal(LeaveExpectations.ActionKeys.Keys.Order(), actions.Select(a => a.Name).Order());
        Assert.All(LeaveControllers(), controller => Assert.NotNull(controller.GetCustomAttribute<AuthorizeAttribute>()));
        foreach (var action in actions)
        {
            Assert.Equal([LeaveExpectations.ActionKeys[action.Name]], KeysOf(action));
            Assert.Null(action.GetCustomAttribute<AllowAnonymousAttribute>());
            Assert.DoesNotContain(action.GetCustomAttributes().OfType<HttpMethodAttribute>(), a => a is HttpDeleteAttribute);
        }
    }

    [Fact]
    public void Every_key_a_leave_endpoint_names_is_in_the_manifest()
    {
        var asked = Actions().SelectMany(KeysOf).Distinct().Order().ToList();

        Assert.NotEmpty(asked);
        Assert.Equal(asked, ManifestKeys(Manifest()).Order());
        Assert.Equal(asked, Constants(typeof(LeavePermissions)).Values.Order());
    }

    [Fact]
    public void The_leave_manifest_is_registered_and_declares_the_page_actions_and_keys()
    {
        // The production composition, not only the module's own method.
        var application = new ServiceCollection();
        application.AddApplication();
        Assert.Single(application, d => d.ServiceType == typeof(IModuleManifestProvider) && d.ImplementationType == typeof(LeaveManifestProvider));

        var manifest = Manifest();
        Assert.Equal(("leave", "Human Capital", true, false),
            (manifest.ModuleCode, manifest.Domain, manifest.IsTenantAssignable, manifest.IsBaseline));

        var page = Assert.Single(manifest.Pages);
        Assert.Equal(("LEAVETYPES", "/Leave/Types", "leave.types.manage"), (page.PageCode, page.RoutePath, page.RequiredPermission));
        Assert.Equal(["ACTIVATE", "CREATE", "DEACTIVATE", "UPDATE"], page.Actions.Select(a => a.ActionCode).Order());
        Assert.All(page.Actions, action => Assert.Equal("leave.types.manage", action.PermissionKey));
        Assert.Equal(["leave.types.read"], manifest.ApiPermissions!.Select(p => p.PermissionKey));
        Assert.All(manifest.ApiPermissions!, permission => Assert.Equal("Tenant", permission.Scope));
        Assert.Empty(manifest.NotificationEvents ?? []);
    }

    [Fact]
    public void Leave_keys_are_written_only_in_the_leave_feature()
    {
        var source = Path.Combine(RepoPaths.Services(), "Diten.Platform", "src");
        var files = Directory.EnumerateFiles(source, "*.*", SearchOption.AllDirectories)
            .Where(file => Path.GetExtension(file) is ".cs" or ".json")
            .Where(file => !Regex.IsMatch(file, @"[\\/](bin|obj)[\\/]"))
            // Local settings may hold secrets and are not source; they are not opened.
            .Where(file => !Path.GetFileName(file).StartsWith("appsettings", StringComparison.OrdinalIgnoreCase))
            .ToList();
        var owners = files.Where(file => NamesALeaveKey(File.ReadAllText(file))).ToList();

        Assert.True(files.Count > 1000, $"Only {files.Count} files scanned; did the folder move?");
        Assert.Equal(["LeaveModels.cs"], owners.Select(Path.GetFileName));
    }

    [Theory]
    [InlineData("new(\"leave.types.manage\", \"Manage leave types\")", true)]
    [InlineData("{ \"key\": \"leave.types.read\" }", true)]
    [InlineData("\"leave.type.created\"", false)] // an event name, not a key
    [InlineData("\"time-entry.categories.manage\"", false)]
    public void The_key_scan_catches_a_seeded_key(string line, bool caught) => Assert.Equal(caught, NamesALeaveKey(line));

    /// <summary>The seven resources the module's keys are about, in quotes and followed by an action.</summary>
    private static bool NamesALeaveKey(string text) => Regex.IsMatch(
        text, @"""leave\.(requests|approvals|admin-requests|types|settings|entitlements|sync-runs)\.[a-z]+""");

    [Fact]
    public void A_page_without_a_view_is_hidden_from_the_menu()
    {
        var views = Path.Combine(RepoPaths.Frontend(), "Diten.Web", "Views");
        Assert.True(Directory.Exists(views));

        foreach (var page in Manifest().Pages.Where(page => page.IsNavigationVisible))
        {
            // "/Leave/Types" may be drawn by Leave/Types, Leave/Types/Index or LeaveTypes/Index.
            var route = page.RoutePath.Trim('/').Split('/');
            string[] candidates = [Path.Combine(route), Path.Combine([.. route, "Index"]), Path.Combine(string.Concat(route), "Index")];
            Assert.True(candidates.Any(c => File.Exists(Path.Combine(views, c + ".cshtml"))), $"{page.PageCode} is in the menu but has no view");
        }

        Assert.False(Assert.Single(Manifest().Pages, page => page.PageCode == "LEAVETYPES").IsNavigationVisible);
    }

    // ── The module's border ─────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Outside_Adapters_the_module_names_no_other_modules_type_repository_entity_or_collection()
    {
        var files = FeatureFiles().Where(file => !IsAdapter(file)).ToList();
        Assert.True(files.Count > 20, $"Only {files.Count} files scanned; did the folder move?");

        var hits = files.SelectMany(file => ForeignNamesIn(File.ReadAllText(file)).Select(name => $"{Path.GetFileName(file)}: {name}"));
        Assert.Empty(hits);
    }

    [Theory]
    [InlineData("private readonly IPositionRepository _positions;")]
    [InlineData("using Diten.Platform.Domain.Entities.Workflow;")]
    [InlineData("var unit = new OrganizationUnit();")]
    [InlineData("using Diten.Platform.Application.Features.Workflow.Services;")]
    [InlineData("private readonly IWorkItemProjectionService _other;")]
    [InlineData("db.GetCollection<X>(\"working_calendars\")")]
    public void The_border_scan_catches_each_shape(string line) => Assert.NotEmpty(ForeignNamesIn(line));

    [Fact]
    public void No_leave_repository_offers_a_delete()
    {
        var repositories = typeof(ILeaveTypeRepository).Assembly.GetTypes()
            .Where(type => type.IsInterface && type.Name.StartsWith("ILeave", StringComparison.Ordinal))
            .ToList();

        Assert.NotEmpty(repositories);
        Assert.DoesNotContain(repositories.SelectMany(type => type.GetMethods()),
            method => Regex.IsMatch(method.Name, "Delete|Remove|Purge", RegexOptions.IgnoreCase));
    }

    /// <summary>Names taken from the production assemblies, so a module added later is foreign without a new row here.</summary>
    private static IEnumerable<string> ForeignNamesIn(string source)
    {
        const string entities = "Diten.Platform.Domain.Entities";
        var domain = typeof(ILeaveTypeRepository).Assembly.GetTypes();
        var types = domain
            .Where(type => type.IsPublic && type.Namespace is { } ns
                           && (ns.StartsWith(entities, StringComparison.Ordinal) && !ns.StartsWith(entities + ".Leave", StringComparison.Ordinal)
                               || ns == typeof(ILeaveTypeRepository).Namespace && type.IsInterface
                                   && !type.Name.StartsWith("ILeave", StringComparison.Ordinal)
                                   && !type.Name.StartsWith("IPlatformTransaction", StringComparison.Ordinal)))
            .Select(type => type.Name.Split('`')[0])
            .ToHashSet(StringComparer.Ordinal);
        // Services, contracts and models of the other features in the same assembly, internal ones included.
        const string features = "Diten.Platform.Application.Features.";
        var featureTypes = typeof(LeavePermissions).Assembly.GetTypes()
            .Where(type => !type.IsNested && type.Namespace is { } ns && ns.StartsWith(features, StringComparison.Ordinal)
                           && ns != FeatureNamespace && !ns.StartsWith(FeatureNamespace + ".", StringComparison.Ordinal))
            .Select(type => type.Name.Split('`')[0])
            .Where(name => !name.StartsWith('<'))
            .ToHashSet(StringComparer.Ordinal);
        Assert.True(featureTypes.Count > 1000, "The list of the other features' types looks wrong.");
        types.UnionWith(featureTypes);
        var collections = Constants(typeof(PlatformCollections)).Values
            .Where(name => !name.StartsWith("leave_", StringComparison.Ordinal))
            .ToHashSet(StringComparer.Ordinal);
        Assert.True(types.Count > 100 && collections.Count > 50, "The list of foreign names looks wrong.");

        var code = Code(source);
        var literals = Regex.Matches(code, @"""([^""\r\n]*)""").Select(match => match.Groups[1].Value);
        var withoutLiterals = Regex.Replace(code, @"""[^""\r\n]*""", "\"\"");
        return Regex.Matches(withoutLiterals, @"\w+").Select(match => match.Value).Where(types.Contains)
            .Concat(Regex.Matches(withoutLiterals, @"\b(Entities|Features)\.(?!Leave\b)\w+").Select(match => match.Value))
            .Concat(literals.Where(collections.Contains))
            .Distinct();
    }

    // ── Reading the production sources ──────────────────────────────────────────────────────────────────────────

    private static IEnumerable<Type> FeatureTypes() => typeof(LeavePermissions).Assembly.GetTypes()
        .Where(type => type is { IsClass: true, IsAbstract: false }
                       && (type.Namespace == FeatureNamespace
                           || type.Namespace?.StartsWith(FeatureNamespace + ".", StringComparison.Ordinal) == true));

    /// <summary>Every controller under the module's route, so a second one is measured too.</summary>
    private static List<Type> LeaveControllers() => typeof(LeaveController).Assembly.GetTypes()
        .Where(type => type.GetCustomAttributes<RouteAttribute>()
            .Any(route => Regex.IsMatch(route.Template, "^api/v1/leave(/|$)")))
        .ToList();

    private static List<MethodInfo> Actions() => LeaveControllers()
        .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        .Where(method => method.GetCustomAttributes().OfType<HttpMethodAttribute>().Any())
        .ToList();

    private static IEnumerable<string> KeysOf(MethodInfo action)
        => action.GetCustomAttributes<HasPermissionAttribute>().Select(attribute => attribute.Permission);

    /// <summary>The manifest the module's own registration provides.</summary>
    private static ModuleManifestDocument Manifest()
    {
        using var provider = new ServiceCollection().AddLeaveModule().BuildServiceProvider();
        return Assert.Single(provider.GetServices<IModuleManifestProvider>()).GetManifest();
    }

    private static IEnumerable<string> ManifestKeys(ModuleManifestDocument manifest) => manifest.Pages
        .SelectMany(page => page.Actions.Select(action => action.PermissionKey).Append(page.RequiredPermission))
        .Concat((manifest.ApiPermissions ?? []).Select(permission => permission.PermissionKey))
        .Distinct();

    private static Dictionary<string, string> Constants(Type type) => type
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(field => field.IsLiteral && field.FieldType == typeof(string))
        .ToDictionary(field => field.Name, field => (string)field.GetRawConstantValue()!);

    private static string Source(params string[] path)
        => Path.Combine([RepoPaths.Services(), "Diten.Platform", "src", .. path]);

    private static string FeatureRoot() => Source("Diten.Platform.Application", "Features", "Leave");

    private static List<string> FeatureFiles() => Directory.EnumerateFiles(FeatureRoot(), "*.cs", SearchOption.AllDirectories).ToList();

    private static string ControllerFile() => Source("Diten.Platform.API", "Controllers", "LeaveController.cs");

    private static string StoreFile()
        => Source("Diten.Platform.Infrastructure", "Persistence", "Repositories", "LeaveRepositories.cs");

    private static string TestRoot() => Path.Combine(
        RepoPaths.Services(), "Diten.Platform", "tests", "Diten.Platform.Application.Tests", "Leave");

    private static bool IsAdapter(string file) => Path.GetRelativePath(FeatureRoot(), file)
        .StartsWith("Adapters" + Path.DirectorySeparatorChar, StringComparison.Ordinal);

    /// <summary>The source without its comments: a comment may name anything.</summary>
    private static string Code(string source)
    {
        var withoutBlocks = Regex.Replace(source, @"/\*.*?\*/", string.Empty, RegexOptions.Singleline);
        return Regex.Replace(withoutBlocks, @"(?m)^\s*///.*$|(?<![:""])//.*$", string.Empty);
    }
}
