using System.Reflection;
using Diten.Platform.Application.Features.Meetings.Services;
using MediatR;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28-2 and S28-4, measured on the PRODUCTION SOURCE. Two guards, both over the Roslyn syntax tree (never
/// text matching, because one file holds several handler classes and a base list can span lines):
///
/// <para><b>S28-2, class level.</b> Every command handler whose command (or the request model the command carries) has a
/// member named <c>Id</c>, <c>MeetingId</c>, <c>SourceMeetingId</c>, <c>CreatedFromMeetingId</c> or
/// <c>FollowUpOfMeetingId</c> must call <see cref="MeetingWriteAccess"/> inside its OWN class body, or be named on the
/// reasoned exception list. A call in another class of the same file does not count. A new handler cannot skip the
/// check unseen, and the list cannot go stale.</para>
///
/// <para><b>S28-4.</b> Exactly one file under <c>src/</c> creates a <see cref="MeetingSystemOrigin"/> with an explicit
/// <c>new MeetingSystemOrigin(...)</c>: the series sweep. Forwarding a received marker is not creating one. A target-typed
/// <c>new(...)</c> is not found by a syntax scan, so production code keeps the explicit form.</para>
/// </summary>
public sealed class MeetingWriteAccessGuardSourceTests
{
    private const string HandlersNamespace = "Diten.Platform.Application.Features.Meetings.Handlers.CommandHandlers";

    private static readonly string[] ScopeMemberNames =
        ["Id", "MeetingId", "SourceMeetingId", "CreatedFromMeetingId", "FollowUpOfMeetingId"];

    /// <summary>S28-1's reasoned exception list: exactly these five in S28 (S19 adds the two category handlers).
    /// <list type="bullet">
    /// <item><c>RespondToInvitationHandler</c> — its rule is narrower than the view rule (only a caller with their own
    /// attendee row may answer), so it keeps its own check, moved to right after the load.</item>
    /// <item><c>UpdateMeetingSeriesHandler</c>, <c>DeleteMeetingSeriesHandler</c> — the <c>Id</c> is a series id; the
    /// rule acts on a series, and the sweep's writes onto meetings apply the view rule with the series organizer.</item>
    /// <item><c>UpdateMeetingTypeHandler</c>, <c>DeleteMeetingTypeHandler</c> — the <c>Id</c> is a meeting type id: tenant
    /// configuration under <c>types-manage</c> with no organizer or attendees for the view rule to decide.</item>
    /// </list></summary>
    private static readonly string[] ExceptionList =
    [
        "RespondToInvitationHandler",
        "UpdateMeetingSeriesHandler",
        "DeleteMeetingSeriesHandler",
        "UpdateMeetingTypeHandler",
        "DeleteMeetingTypeHandler"
    ];

    private sealed record HandlerInfo(string Name, bool InScope);

    [Fact]
    public void Every_in_scope_command_handler_calls_MeetingWriteAccess_in_its_own_class_or_is_on_the_exception_list()
    {
        var handlers = Handlers();
        var sources = HandlerSources();
        Assert.NotEmpty(handlers);

        var missing = handlers
            .Where(h => h.InScope
                && !ExceptionList.Contains(h.Name, StringComparer.Ordinal)
                && !ClassCallsWriteAccess(sources, h.Name))
            .Select(h => h.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToList();

        Assert.True(
            missing.Count == 0,
            "These command handlers are in the S28-2 scope but neither call MeetingWriteAccess in their own class body "
            + $"nor are on the exception list: {string.Join(", ", missing)}.");
    }

    [Fact]
    public void The_exception_list_names_only_handlers_that_exist_and_are_in_scope()
    {
        var handlers = Handlers().ToDictionary(h => h.Name, StringComparer.Ordinal);

        var stale = ExceptionList
            .Where(name => !handlers.TryGetValue(name, out var handler) || !handler.InScope)
            .ToList();

        Assert.True(
            stale.Count == 0,
            $"Exception list entries that do not exist or are not in the S28-2 scope: {string.Join(", ", stale)}.");
    }

    [Fact]
    public void The_exception_list_is_exactly_the_five_reasoned_classes_and_none_of_them_calls_MeetingWriteAccess()
    {
        Assert.Equal(5, ExceptionList.Length);
        Assert.Equal(5, ExceptionList.Distinct(StringComparer.Ordinal).Count());

        // A listed class that already calls the helper does not need its place on the list: the list would be stale.
        var sources = HandlerSources();
        var callers = ExceptionList.Where(name => ClassCallsWriteAccess(sources, name)).ToList();
        Assert.True(callers.Count == 0, $"Exception list classes that call MeetingWriteAccess: {string.Join(", ", callers)}.");
    }

    [Fact]
    public void A_call_in_another_class_of_the_same_file_does_not_count()
    {
        const string source = """
            public sealed class Guarded
            {
                private readonly MeetingWriteAccess _writeAccess;
                public Guarded(MeetingWriteAccess writeAccess) { _writeAccess = writeAccess; }
                public async Task Handle() { await _writeAccess.LoadAsync(default, null, default); }
            }

            public sealed class Unguarded
            {
                private readonly MeetingWriteAccess _writeAccess;
                public Unguarded(MeetingWriteAccess writeAccess) { _writeAccess = writeAccess; }
                public Task Handle() => Task.CompletedTask;
            }
            """;
        var sources = new[] { CSharpSyntaxTree.ParseText(source) };

        Assert.True(ClassCallsWriteAccess(sources, "Guarded"));
        Assert.False(ClassCallsWriteAccess(sources, "Unguarded"));
    }

    [Fact]
    public void A_call_on_something_that_is_not_a_MeetingWriteAccess_does_not_count()
    {
        const string source = """
            public sealed class Impostor
            {
                private readonly SomethingElse _writeAccess;
                public Impostor(SomethingElse writeAccess) { _writeAccess = writeAccess; }
                public async Task Handle() { await _writeAccess.LoadAsync(default, null, default); }
            }
            """;
        var sources = new[] { CSharpSyntaxTree.ParseText(source) };

        Assert.False(ClassCallsWriteAccess(sources, "Impostor"));
    }

    [Fact]
    public void The_scan_sees_the_measured_handler_population()
    {
        // Measured on this slice (S28 P1): 25 command handler classes, 21 in scope (16 call, 5 on the exception list),
        // 4 outside scope. The numbers are reported, not pinned: S27 and S19 add handlers.
        var handlers = Handlers();
        var sources = HandlerSources();
        var inScope = handlers.Where(h => h.InScope).ToList();
        var calling = inScope.Count(h => ClassCallsWriteAccess(sources, h.Name));

        Assert.Contains(handlers, h => h.Name == "UpdateMeetingHandler" && h.InScope);
        Assert.Contains(handlers, h => h.Name == "CreateMeetingHandler" && h.InScope);
        Assert.Contains(handlers, h => h.Name == "RespondToInvitationHandler" && h.InScope);
        Assert.Contains(handlers, h => h.Name == "GenerateDueMeetingSeriesHandler" && !h.InScope);
        Assert.True(calling >= ExceptionList.Length, $"in scope {inScope.Count}, calling {calling}, total {handlers.Count}");
    }

    [Fact]
    public void Exactly_one_file_creates_a_MeetingSystemOrigin_and_it_is_the_series_sweep()
    {
        var creators = Directory.GetFiles(Path.Combine(PlatformRoot(), "src"), "*.cs", SearchOption.AllDirectories)
            .Where(file => !IsBuildOutput(file))
            .Where(file => CreatesSystemOrigin(CSharpSyntaxTree.ParseText(File.ReadAllText(file))))
            .Select(Path.GetFileName)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToList();

        Assert.Equal(["GenerateDueMeetingSeriesHandler.cs"], creators);
    }

    [Fact]
    public void Creating_the_marker_is_found_by_the_syntax_tree_not_by_text()
    {
        var creates = CSharpSyntaxTree.ParseText("class A { object M(System.Guid g) => new MeetingSystemOrigin(g); }");
        var qualified = CSharpSyntaxTree.ParseText(
            "class B { object M(System.Guid g) => new Diten.Platform.Application.Features.Meetings.Services.MeetingSystemOrigin(g); }");
        var onlyText = CSharpSyntaxTree.ParseText(
            "class C { // new MeetingSystemOrigin(x)\n string M() => \"new MeetingSystemOrigin(x)\"; object N(MeetingSystemOrigin received) => received; }");

        Assert.True(CreatesSystemOrigin(creates));
        Assert.True(CreatesSystemOrigin(qualified));
        Assert.False(CreatesSystemOrigin(onlyText));
    }

    [Theory]
    [InlineData("class G { object M(System.Guid g, object id, object r, string c) => new ScheduleFollowUpMeetingCommand(id, r, c, new(g)); }", true)]
    [InlineData("class H { object M(System.Guid g, object r, string c) => new CreateMeetingCommand(r, c, new(g)); }", true)]
    [InlineData("class I { object M(System.Guid g, object r, string c) => new Commands.CreateMeetingCommand(r, c, new(g)); }", true)]
    [InlineData("class J { void M(System.Guid g) { MeetingSystemOrigin b2 = new(g); } }", true)]
    [InlineData("class K { MeetingSystemOrigin Field = new(System.Guid.Empty); }", true)]
    [InlineData("class L { MeetingSystemOrigin Prop { get; } = new(System.Guid.Empty); }", true)]
    [InlineData("class M2 { object M(object id, object r, string c, MeetingSystemOrigin received) => new ScheduleFollowUpMeetingCommand(id, r, c, received); }", false)]
    [InlineData("class N { object M(object r, string c) => new CreateMeetingCommand(r, c, null); }", false)]
    [InlineData("class O { void M(System.Guid g) { Other b2 = new(g); object o = new(); } }", false)]
    [InlineData("class P { object M(object id, object r, string c) => new ScheduleFollowUpMeetingCommand(id, new(), c); }", false)]
    public void A_target_typed_marker_in_a_positional_argument_or_a_typed_variable_counts_as_creating_it(string source, bool expected)
    {
        Assert.Equal(expected, CreatesSystemOrigin(CSharpSyntaxTree.ParseText(source)));
    }

    [Fact]
    public void A_target_typed_new_given_to_an_argument_named_SystemOrigin_counts_as_creating_the_marker()
    {
        var targetTyped = CSharpSyntaxTree.ParseText(
            "class D { object M(System.Guid g, object r) => new CreateMeetingCommand(r, \"c\", SystemOrigin: new(g)); }");
        var forwarded = CSharpSyntaxTree.ParseText(
            "class E { object M(MeetingSystemOrigin received, object r) => new CreateMeetingCommand(r, \"c\", SystemOrigin: received); }");
        var otherTargetTyped = CSharpSyntaxTree.ParseText(
            "class F { object M(object r) => new Other(r, Settings: new()); }");

        Assert.True(CreatesSystemOrigin(targetTyped));
        Assert.False(CreatesSystemOrigin(forwarded));
        Assert.False(CreatesSystemOrigin(otherTargetTyped));
    }

    // ── the scan ─────────────────────────────────────────────────────────────────────────────────────────────

    private static bool CreatesSystemOrigin(SyntaxTree tree)
        => tree.GetRoot().DescendantNodes().OfType<ObjectCreationExpressionSyntax>()
            .Any(creation => TypeSimpleName(creation.Type) == nameof(MeetingSystemOrigin))
        // A target-typed new(...) builds a marker too when it is (a) the argument named SystemOrigin, (b) the positional
        // argument that lands on the SystemOrigin parameter of the two commands that take it, or (c) the value of a
        // variable, field or property declared as a MeetingSystemOrigin.
        || tree.GetRoot().DescendantNodes().OfType<ArgumentSyntax>()
            .Where(IsSystemOriginArgument)
            .Any(argument => argument.Expression.DescendantNodesAndSelf().OfType<ImplicitObjectCreationExpressionSyntax>().Any())
        || tree.GetRoot().DescendantNodes().OfType<VariableDeclarationSyntax>()
            .Where(declaration => TypeSimpleName(declaration.Type) == nameof(MeetingSystemOrigin))
            .Any(declaration => declaration.Variables.Any(v => v.Initializer?.Value.DescendantNodesAndSelf()
                .OfType<ImplicitObjectCreationExpressionSyntax>().Any() == true))
        || tree.GetRoot().DescendantNodes().OfType<PropertyDeclarationSyntax>()
            .Where(property => TypeSimpleName(property.Type) == nameof(MeetingSystemOrigin))
            .Any(property => property.Initializer?.Value.DescendantNodesAndSelf().OfType<ImplicitObjectCreationExpressionSyntax>().Any() == true);

    /// <summary>The position of the SystemOrigin parameter in the commands that take it (0-based, positional).</summary>
    private static readonly Dictionary<string, int> SystemOriginPosition = new(StringComparer.Ordinal)
    {
        ["CreateMeetingCommand"] = 2,
        ["ScheduleFollowUpMeetingCommand"] = 3
    };

    private static bool IsSystemOriginArgument(ArgumentSyntax argument)
    {
        if (argument.NameColon is { } named)
        {
            return named.Name.Identifier.ValueText == "SystemOrigin";
        }

        return argument.Parent is ArgumentListSyntax list
            && list.Parent is ObjectCreationExpressionSyntax creation
            && SystemOriginPosition.TryGetValue(TypeSimpleName(creation.Type), out var position)
            && list.Arguments.Count(a => a.NameColon is null) > position
            && list.Arguments[position] == argument;
    }

    private static string TypeSimpleName(TypeSyntax type) => type switch
    {
        IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
        QualifiedNameSyntax qualified => qualified.Right.Identifier.ValueText,
        AliasQualifiedNameSyntax alias => alias.Name.Identifier.ValueText,
        _ => string.Empty
    };

    /// <summary>True when the named class's OWN members contain an invocation whose target is a field, constructor
    /// parameter or property declared in that class with the type <see cref="MeetingWriteAccess"/>. Invocations inside
    /// a nested class belong to that nested class; a call in a sibling class of the same file does not count.</summary>
    private static bool ClassCallsWriteAccess(IReadOnlyList<SyntaxTree> sources, string className)
    {
        var declarations = sources
            .SelectMany(tree => tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>())
            .Where(declaration => declaration.Identifier.ValueText == className)
            .ToList();
        Assert.True(declarations.Count == 1, $"Expected exactly one class declaration named {className}, found {declarations.Count}.");
        var declaration = declarations[0];

        var targets = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in declaration.Members.OfType<FieldDeclarationSyntax>().Where(f => IsWriteAccess(f.Declaration.Type)))
        {
            foreach (var variable in field.Declaration.Variables)
            {
                targets.Add(variable.Identifier.ValueText);
            }
        }

        foreach (var property in declaration.Members.OfType<PropertyDeclarationSyntax>().Where(p => IsWriteAccess(p.Type)))
        {
            targets.Add(property.Identifier.ValueText);
        }

        var parameters = declaration.Members.OfType<ConstructorDeclarationSyntax>().SelectMany(c => c.ParameterList.Parameters)
            .Concat(declaration.ParameterList?.Parameters ?? default);
        foreach (var parameter in parameters.Where(p => p.Type is not null && IsWriteAccess(p.Type)))
        {
            targets.Add(parameter.Identifier.ValueText);
        }

        return declaration.DescendantNodes().OfType<InvocationExpressionSyntax>().Any(invocation =>
            invocation.Ancestors().OfType<ClassDeclarationSyntax>().First() == declaration
            && invocation.Expression is MemberAccessExpressionSyntax access
            && TargetName(access.Expression) is { } name
            && targets.Contains(name));
    }

    private static bool IsWriteAccess(TypeSyntax type) => TypeSimpleName(type) == nameof(MeetingWriteAccess);

    private static string? TargetName(ExpressionSyntax expression) => expression switch
    {
        IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
        MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax } member => member.Name.Identifier.ValueText,
        _ => null
    };

    // ── reflection: handler classes, their commands, and the scope ───────────────────────────────────────────

    private static List<HandlerInfo> Handlers()
        => typeof(MeetingWriteAccess).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.Namespace == HandlersNamespace)
            .Select(type => (Type: type, Handler: type.GetInterfaces().FirstOrDefault(i =>
                i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))))
            .Where(x => x.Handler is not null)
            .Select(x => new HandlerInfo(x.Type.Name, InScope(x.Handler!.GetGenericArguments()[0])))
            .OrderBy(h => h.Name, StringComparer.Ordinal)
            .ToList();

    /// <summary>In scope when the command, or the type of any parameter of its primary constructor (the carried request
    /// model), has a member with one of the scope names.</summary>
    private static bool InScope(Type commandType)
    {
        var carried = commandType.GetConstructors().SelectMany(c => c.GetParameters()).Select(p => p.ParameterType)
            .Where(t => t.Namespace?.StartsWith("System", StringComparison.Ordinal) != true);
        return new[] { commandType }.Concat(carried).Any(type => MemberNames(type).Overlaps(ScopeMemberNames));
    }

    private static HashSet<string> MemberNames(Type type)
        => type.GetMembers(BindingFlags.Public | BindingFlags.Instance)
            .Where(m => m.MemberType is MemberTypes.Property or MemberTypes.Field)
            .Select(m => m.Name)
            .ToHashSet(StringComparer.Ordinal);

    // ── files ────────────────────────────────────────────────────────────────────────────────────────────────

    private static List<SyntaxTree> HandlerSources()
    {
        var folder = Path.Combine(
            PlatformRoot(), "src", "Diten.Platform.Application", "Features", "Meetings", "Handlers", "CommandHandlers");
        Assert.True(Directory.Exists(folder), $"Expected the command handler folder at {folder}.");
        return Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories)
            .Select(file => CSharpSyntaxTree.ParseText(File.ReadAllText(file), path: file))
            .ToList();
    }

    private static bool IsBuildOutput(string file)
        => file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
            || file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal);

    private static string PlatformRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "src")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        return directory!.FullName;
    }
}
