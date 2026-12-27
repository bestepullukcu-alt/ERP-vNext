using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Xunit;

namespace Diten.BuildingBlocks.CentralAudit.Tests;

/// <summary>
/// MOD-0021-FU03 DL-1 — what the split into <c>Diten.BuildingBlocks.CentralAudit.Core</c> must keep true: the core has no
/// MediatR (AC-1), the outbox store interface consumers implement and wrap is exactly the v1 set, and only this test
/// project sees the core's internals (AC-30).
/// </summary>
public sealed class CentralAuditCoreAssemblyTests
{
    private const string CoreProject = "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core";

    /// <summary>
    /// AC-1 — two measurements: the compiled references (the compiler drops an unused package's reference, so this alone
    /// would miss a package nobody calls yet) AND the core project's restore closure.
    /// </summary>
    [Fact]
    public void Core_assembly_does_not_reference_MediatR()
    {
        var core = typeof(ICentralAuditCommandRunner).Assembly;
        Assert.Equal("Diten.BuildingBlocks.CentralAudit.Core", core.GetName().Name);
        Assert.Same(core, typeof(CentralAuditRecorder).Assembly);
        Assert.DoesNotContain(core.GetReferencedAssemblies(), a => a.Name?.StartsWith("MediatR", StringComparison.OrdinalIgnoreCase) == true);

        var assets = Path.Combine(RepoRoot(), CoreProject, "obj", "project.assets.json");
        Assert.True(File.Exists(assets), $"the core project's restore output is missing: {CoreProject}/obj/project.assets.json");

        using var json = JsonDocument.Parse(File.ReadAllText(assets));
        var targets = json.RootElement.GetProperty("targets").EnumerateObject().ToList();
        Assert.NotEmpty(targets);
        var closure = targets.SelectMany(t => t.Value.EnumerateObject().Select(library => library.Name.Split('/')[0])).ToList();
        Assert.NotEmpty(closure);
        var mediatr = closure.Where(name => name.StartsWith("MediatR", StringComparison.OrdinalIgnoreCase)).Distinct().ToList();
        Assert.True(mediatr.Count == 0, $"the core's restore closure contains {string.Join(", ", mediatr)}");
    }

    /// <summary>
    /// AC-30 — the store interface is unchanged (CRM's test implements it, Inventory's wraps it with DispatchProxy): no
    /// member added, default members included; and the core grants internal access to this test project only.
    /// </summary>
    [Fact]
    public void Outbox_store_interface_members_are_exactly_the_v1_set()
    {
        var store = typeof(ICentralAuditOutboxStore);
        Assert.Empty(store.GetInterfaces());

        var members = store.GetMembers(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(Describe)
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToList();

        string[] v1 =
        [
            "Task AbandonAsync(Guid, CancellationToken)",
            "Task ConfirmAsync(Guid, CancellationToken)",
            "Task CreateIndexesAsync(CancellationToken)",
            "Task EnsureCreatedAsync(CancellationToken)",
            "Task InsertAsync(CentralAuditOutboxRecord, CancellationToken)",
            "Task InsertInTransactionAsync(IClientSessionHandle, CentralAuditOutboxRecord, CancellationToken)",
            "Task MarkDeliveredAsync(Guid, DateTime, CancellationToken)",
            "Task MarkRejectedAsync(Guid, Int32, String, CancellationToken)",
            "Task MarkRetryAsync(Guid, Int32, DateTime, String, CancellationToken)",
            "Task SetEntityIdIfMissingAsync(Guid, Guid, CancellationToken)",
            "Task`1[CentralAuditBacklog] GetBacklogAsync(CancellationToken)",
            "Task`1[IReadOnlyList`1[CentralAuditOutboxRecord]] GetDueAsync(DateTime, Int32, CancellationToken)",
            "Task`1[Int64] ReleaseOrphansAsync(DateTime, CancellationToken)"
        ];
        Assert.Equal(v1.OrderBy(x => x, StringComparer.Ordinal), members);
        Assert.DoesNotContain(store.GetMethods(), m => !m.IsAbstract);

        var friends = typeof(ICentralAuditCommandRunner).Assembly.GetCustomAttributes<InternalsVisibleToAttribute>()
            .Select(a => a.AssemblyName)
            .ToList();
        Assert.Equal(new[] { "Diten.BuildingBlocks.CentralAudit.Tests" }, friends);
    }

    private static string Describe(MemberInfo member) => member switch
    {
        MethodInfo method => $"{Name(method.ReturnType)} {method.Name}({string.Join(", ", method.GetParameters().Select(p => Name(p.ParameterType)))})",
        _ => $"{member.MemberType} {member.Name}"
    };

    private static string Name(Type type) => type.IsGenericType
        ? $"{type.Name}[{string.Join(", ", type.GetGenericArguments().Select(Name))}]"
        : type.Name;

    private static string RepoRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (Directory.Exists(Path.Combine(directory.FullName, "services", "Diten.Building.Blocks")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException("repository root not found above the test output");
    }
}
