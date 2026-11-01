using System.Globalization;
using System.Reflection;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Commands;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28-10 — <c>RequireCreatorCanView</c> and <c>PreAcceptedUserId</c> are command-only parameters of
/// <see cref="CreateMeetingCommand"/>. Because the first switches the creator rule off and the second makes a user
/// <c>Accepted</c> without their answer, neither may ever ride on an HTTP request model, and only a named place in
/// production code may set them. Two guards, both measured on the PRODUCTION code:
///
/// <para><b>Reflection (K-7).</b> No public property or constructor parameter named <c>PreAcceptedUserId</c> or
/// <c>RequireCreatorCanView</c> exists on a type of <c>Features.Meetings</c> whose name ends with <c>Request</c>. The
/// comparison is <see cref="StringComparison.OrdinalIgnoreCase"/>, as ASP.NET Core binds; one row runs under
/// <c>tr-TR</c> because a culture-sensitive comparison would miss the capital <c>I</c> there.</para>
///
/// <para><b>Source scan.</b> Roslyn syntax trees over every <c>.cs</c> file under <c>src/</c>. A file counts for a name
/// when it holds (a) an argument named <c>Name:</c>, (b) an assignment to a member named <c>Name</c> in an object
/// initializer or a <c>with</c> expression, or (c) an explicit <c>new CreateMeetingCommand(…)</c> with more than two
/// positional arguments (so the trailing optional parameters can be passed only by name). <c>RequireCreatorCanView</c>:
/// exactly one file, the follow-up scheduler. <c>PreAcceptedUserId</c>: exactly one file too, the same one (K-15); P3
/// tightens it to exactly one. A target-typed <c>new(…)</c> of the command is not found by a syntax scan, so production code
/// keeps the explicit form (and a row below proves the scan counts the explicit forms).</para>
/// </summary>
public sealed class MeetingCreateCommandGuardTests
{
    private const string RequireCreatorCanView = "RequireCreatorCanView";
    private const string PreAcceptedUserId = "PreAcceptedUserId";
    private const string FollowUpHandlersFile = "MeetingFollowUpCommandHandlers.cs";

    private static readonly string[] GuardedNames = [PreAcceptedUserId, RequireCreatorCanView];

    // ── reflection ───────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void No_Meetings_request_model_carries_PreAcceptedUserId_or_RequireCreatorCanView()
    {
        var requestTypes = MeetingsRequestTypes();

        Assert.Contains(requestTypes, t => t == typeof(CreateMeetingRequest));
        Assert.Contains(requestTypes, t => t == typeof(ScheduleFollowUpMeetingRequest));

        var offenders = requestTypes
            .SelectMany(type => GuardedMembersOf(type).Select(member => $"{type.Name}.{member}"))
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToList();

        Assert.True(offenders.Count == 0, $"Request models carrying a command-only parameter: {string.Join(", ", offenders)}.");
    }

    [Fact]
    public void The_reflection_check_is_case_insensitive_even_under_a_Turkish_culture()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            // A culture-sensitive IgnoreCase would not equate "I" and "i" here; the check must still see all three spellings.
            Assert.Equal(["REQUIRECREATORCANVIEW"], GuardedMembersOf(typeof(UpperCaseProbeRequest)));
            Assert.Equal(["preaccepteduserid"], GuardedMembersOf(typeof(LowerCaseProbeRequest)));
            Assert.Equal(["PreAcceptedUserId"], GuardedMembersOf(typeof(ParameterProbeRequest)));
            Assert.Empty(GuardedMembersOf(typeof(CleanProbeRequest)));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    private sealed record UpperCaseProbeRequest(string Title, bool REQUIRECREATORCANVIEW);

    private sealed class LowerCaseProbeRequest
    {
        public Guid? preaccepteduserid { get; set; }
    }

    private sealed class ParameterProbeRequest
    {
        public ParameterProbeRequest(Guid? PreAcceptedUserId) { }
    }

    private sealed record CleanProbeRequest(string Title, Guid? OrganizerUserId);

    private static List<Type> MeetingsRequestTypes()
        => typeof(CreateMeetingRequest).Assembly.GetTypes()
            .Where(type => type.Name.EndsWith("Request", StringComparison.Ordinal)
                && type.Namespace is { } ns
                && (ns == "Diten.Platform.Application.Features.Meetings"
                    || ns.StartsWith("Diten.Platform.Application.Features.Meetings.", StringComparison.Ordinal)))
            .ToList();

    /// <summary>The members (public properties and constructor parameters) of <paramref name="type"/> named like a guarded
    /// parameter, compared case-insensitively and ordinally.</summary>
    private static List<string> GuardedMembersOf(Type type)
    {
        var names = type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name)
            .Concat(type.GetConstructors().SelectMany(c => c.GetParameters()).Select(p => p.Name ?? string.Empty));
        return names
            .Where(name => GuardedNames.Any(guarded => string.Equals(name, guarded, StringComparison.OrdinalIgnoreCase)))
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }

    // ── source scan ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void RequireCreatorCanView_is_set_in_exactly_one_file_the_follow_up_scheduler()
    {
        Assert.Equal([FollowUpHandlersFile], FilesSetting(RequireCreatorCanView));
    }

    [Fact]
    public void PreAcceptedUserId_is_set_in_exactly_one_file_the_follow_up_scheduler()
    {
        // P3 (K-15): the scheduler sends it (Q25); no other production file may.
        Assert.Equal([FollowUpHandlersFile], FilesSetting(PreAcceptedUserId));
    }

    [Theory]
    [InlineData("class A { void M(object r, string c) { var x = new CreateMeetingCommand(r, c, RequireCreatorCanView: false); } }", RequireCreatorCanView, true)]
    [InlineData("class A { void M(object r, string c) { var x = new CreateMeetingCommand(r, c, PreAcceptedUserId: null); } }", PreAcceptedUserId, true)]
    [InlineData("class A { void M(object r, string c, object o, bool b) { var x = new CreateMeetingCommand(r, c, o, b); } }", RequireCreatorCanView, true)]
    [InlineData("class A { void M(Foo f) { var x = new Foo { PreAcceptedUserId = f.Id }; } }", PreAcceptedUserId, true)]
    [InlineData("class A { void M(Foo f) { var x = f with { RequireCreatorCanView = false }; } }", RequireCreatorCanView, true)]
    [InlineData("class A { void M(object r, string c, object o, bool b) { var x = new Commands.CreateMeetingCommand(r, c, o, b); } }", RequireCreatorCanView, true)]
    [InlineData("class A { void M(object r, string c, object o, bool b) { var x = new Diten.Platform.Application.Features.Meetings.Commands.CreateMeetingCommand(r, c, o, b); } }", PreAcceptedUserId, true)]
    [InlineData("class A { void M(object r, string c) { var x = new Commands.CreateMeetingCommand(r, c); } }", RequireCreatorCanView, false)]
    [InlineData("class A { void M(object r, string c) { var x = new CreateMeetingCommand(r, c); } }", RequireCreatorCanView, false)]
    [InlineData("class A { void M(object r, string c, object o) { var x = new CreateMeetingCommand(r, c, SystemOrigin: o); } }", PreAcceptedUserId, false)]
    [InlineData("class A { // RequireCreatorCanView: false\n string M() => \"PreAcceptedUserId: x\"; }", PreAcceptedUserId, false)]
    [InlineData("class A { bool M(Foo f) => f.RequireCreatorCanView; }", RequireCreatorCanView, false)]
    public void The_scan_counts_the_three_forms_and_nothing_else(string source, string name, bool expected)
    {
        Assert.Equal(expected, Sets(CSharpSyntaxTree.ParseText(source), name));
    }

    private static List<string> FilesSetting(string name)
        => Directory.GetFiles(Path.Combine(PlatformRoot(), "src"), "*.cs", SearchOption.AllDirectories)
            .Where(file => !IsBuildOutput(file))
            .Where(file => Sets(CSharpSyntaxTree.ParseText(File.ReadAllText(file)), name))
            .Select(file => Path.GetFileName(file))
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToList();

    private static bool Sets(SyntaxTree tree, string name)
    {
        var nodes = tree.GetRoot().DescendantNodes().ToList();

        var namedArgument = nodes.OfType<ArgumentSyntax>()
            .Any(argument => argument.NameColon?.Name.Identifier.ValueText == name);

        var memberAssignment = nodes.OfType<AssignmentExpressionSyntax>()
            .Any(assignment => assignment.Left is IdentifierNameSyntax identifier
                && identifier.Identifier.ValueText == name
                && assignment.Parent is InitializerExpressionSyntax initializer
                && (initializer.Parent is ObjectCreationExpressionSyntax
                    or ImplicitObjectCreationExpressionSyntax
                    or WithExpressionSyntax));

        var manyPositional = nodes.OfType<ObjectCreationExpressionSyntax>()
            .Any(creation => SimpleTypeName(creation.Type) == nameof(CreateMeetingCommand)
                && creation.ArgumentList is { } list
                && list.Arguments.Count(argument => argument.NameColon is null) > 2);

        return namedArgument || memberAssignment || manyPositional;
    }

    /// <summary>The last identifier of a possibly qualified type name (`Commands.CreateMeetingCommand` is still the command).</summary>
    private static string SimpleTypeName(TypeSyntax type) => type switch
    {
        IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
        QualifiedNameSyntax qualified => qualified.Right.Identifier.ValueText,
        AliasQualifiedNameSyntax alias => alias.Name.Identifier.ValueText,
        _ => string.Empty
    };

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
