using System.Collections;
using System.Reflection;
using Diten.Platform.Domain.Entities.Workflow;
using Xunit;

namespace Diten.Platform.Application.Tests.Workflow;

/// <summary>
/// MOD-0023-FU06 DL-2 (AC-12) — the "Alanlar" table of the pack is the complete list of TEXT the engine's four record types
/// can hold. A restricted approval writes only values the engine or a validated identifier supplies into those fields (the
/// write layer checks each one by its row); a text field added to one of the four without a row in the table is a field the
/// write layer does not check, so it could carry free text. This test fails the moment one appears.
///
/// <para>"Text member" = a public property or field of the type that is a string, a collection of strings, or an object that
/// holds either (searched to any depth, named <c>Parent.Child</c>). Ids, enums, numbers, flags, and dates are not text. The
/// members the base entity brings (<c>CreatedBy</c>, <c>UpdatedBy</c>) are listed in the table once, under WorkflowInstance;
/// they are the same members on all four types.</para>
/// </summary>
public sealed class RestrictedContentFieldsArchitectureTests
{
    private static readonly string[] Base = ["CreatedBy", "UpdatedBy"];

    /// <summary>The pack's Alanlar table, one entry per record type (keep in step with the table; a row change is a pack change).</summary>
    private static readonly Dictionary<Type, string[]> Listed = new()
    {
        [typeof(WorkflowInstance)] =
        [
            .. Base,
            "ObjectType", "ObjectId", "ObjectRef", "CurrentStage", "CurrentStep", "TemplateCode", "CorrelationId", "IdempotencyKey",
            "StartRequestFingerprint", "StartClosedReasonCode", "StartedBy",
            "DisplayContext.Title", "DisplayContext.Subtitle", "DisplayContext.SourceModule", "DisplayContext.DeepLinkUrl", "DisplayContext.Chips"
        ],
        [typeof(ApprovalTask)] =
        [
            .. Base,
            "StageCode", "StepCode", "AssigneeRef", "ActionedBy", "ReasonCode", "ActionReasonCode", "IdempotencyKey",
            "SignatureMeaning", "LastEscalationReasonCode"
        ],
        [typeof(WorkflowTransitionLog)] =
        [
            .. Base,
            "FromState", "ToState", "FromStatus", "ToStatus", "ActorId", "ActorRef", "ReasonCode", "IdempotencyKey", "CorrelationId",
            "Comment", "SignatureId", "EvidenceRef", "TargetPrincipalId"
        ],
        [typeof(RuntimeAssignmentSnapshot)] =
        [
            .. Base,
            "ResolvedPrincipalId", "CandidatePrincipalIds", "ResolverSource", "TieBreakExplanation"
        ]
    };

    [Fact(DisplayName = "[MOD-0023-FU06:AC-12] The four record types hold no text field the Alanlar table does not list")]
    public void The_four_record_types_hold_no_unlisted_text_field()
    {
        foreach (var (type, listed) in Listed)
        {
            var unlisted = UnlistedTextMembers(type, listed);
            Assert.True(unlisted.Count == 0,
                $"{type.Name} has text members the Alanlar table of MOD-0023-FU06 does not list: {string.Join(", ", unlisted)}. "
                + "Add the field to the pack's table (and its write-layer rule) first, then here.");
        }
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-12] The table's own members still exist on the types (a stale row is not a protection)")]
    public void Every_listed_member_still_exists()
    {
        foreach (var (type, listed) in Listed)
        {
            var present = TextMembers(type).ToHashSet(StringComparer.Ordinal);
            var gone = listed.Where(name => !present.Contains(name)).ToList();
            Assert.True(gone.Count == 0, $"{type.Name}: listed but not a text member any more: {string.Join(", ", gone)}.");
        }
    }

    // The check can fail: a synthetic type with one extra string — flat, in a collection, and nested — is named, one by one.
    [Fact(DisplayName = "[MOD-0023-FU06:AC-12] The check names a text field added to a record type, of any carrying type (it can go red)")]
    public void The_check_names_an_added_text_field()
    {
        var unlisted = UnlistedTextMembers(typeof(SampleWithExtras), ["Known", "Nested.Known"]);

        Assert.Equal(
            new[] { "Anything", "Bson", "Element", "ExtraField", "ExtraList", "ExtraText", "Mixed", "Nested.ExtraText", "Node", "Pairs", "Pair.Text", "Rows[].Extra" }
                .Order(StringComparer.Ordinal).ToArray(),
            unlisted.Order(StringComparer.Ordinal).ToArray());
        Assert.DoesNotContain("NotText", unlisted);
        Assert.DoesNotContain("Known", unlisted);
    }

    private static List<string> UnlistedTextMembers(Type type, IEnumerable<string> listed)
    {
        var allowed = listed.ToHashSet(StringComparer.Ordinal);
        return TextMembers(type).Where(name => !allowed.Contains(name)).ToList();
    }

    /// <summary>Every text member of the type, by path (<c>Name</c>, <c>Parent.Child</c>, <c>List[].Child</c>).</summary>
    private static IEnumerable<string> TextMembers(Type type, string prefix = "", int depth = 0)
    {
        if (depth > 5)
        {
            yield break; // a self-referencing shape is not a text field; the depth bound only keeps the walk finite
        }

        foreach (var (name, memberType) in PublicMembers(type))
        {
            var underlying = Nullable.GetUnderlyingType(memberType) ?? memberType;
            if (IsText(underlying))
            {
                yield return prefix + name;
            }
            else if (IsCollection(underlying))
            {
                if (ElementTypeOf(underlying) is { } element && !IsPlainValue(element) && IsOwnObject(element))
                {
                    foreach (var inner in TextMembers(element, prefix + name + "[].", depth + 1))
                    {
                        yield return inner;
                    }
                }
            }
            else if (IsOwnObject(underlying))
            {
                foreach (var inner in TextMembers(underlying, prefix + name + ".", depth + 1))
                {
                    yield return inner;
                }
            }
        }
    }

    private static IEnumerable<(string Name, Type Type)> PublicMembers(Type type)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;
        foreach (var property in type.GetProperties(flags).Where(p => p.GetIndexParameters().Length == 0))
        {
            yield return (property.Name, property.PropertyType);
        }

        foreach (var field in type.GetFields(flags))
        {
            yield return (field.Name, field.FieldType);
        }
    }

    private static bool IsCollection(Type type) => type != typeof(string) && typeof(IEnumerable).IsAssignableFrom(type);

    /// <summary>A type that cannot hold text: primitives, enums, and the few framework value types that are ids and instants.</summary>
    private static bool IsPlainValue(Type type) =>
        type.IsPrimitive || type.IsEnum
        || type == typeof(Guid) || type == typeof(decimal) || type == typeof(DateTime) || type == typeof(DateTimeOffset)
        || type == typeof(TimeSpan) || type == typeof(DateOnly) || type == typeof(TimeOnly);

    /// <summary>A type of this product's own (walked member by member); everything else that is not plain is judged as a whole.</summary>
    private static bool IsOwnObject(Type type) =>
        !IsPlainValue(type) && !IsCollection(type) && type.Namespace is { } ns && ns.StartsWith("Diten.", StringComparison.Ordinal);

    /// <summary>
    /// A member that can carry text: a string; <c>object</c>; any framework or driver type that is not a plain value (JsonNode,
    /// JsonElement, JsonDocument, BsonDocument, Uri, a dictionary …); a collection of any of those. A type of this product's
    /// own is not judged as a whole — its members are (see <see cref="IsOwnObject"/>). Anything unknown counts as text: the check
    /// fails closed, so a new kind of field cannot slip by only because it is not a string.
    /// </summary>
    private static bool IsText(Type type)
    {
        if (type == typeof(string))
        {
            return true;
        }

        if (IsCollection(type))
        {
            var element = ElementTypeOf(type);
            if (element is null)
            {
                return true; // a non-generic collection holds objects
            }

            var inner = Nullable.GetUnderlyingType(element) ?? element;
            return !IsPlainValue(inner) && !IsOwnObject(inner);
        }

        return !IsPlainValue(type) && !IsOwnObject(type);
    }

    private static Type? ElementTypeOf(Type type)
    {
        if (type.IsArray)
        {
            return type.GetElementType();
        }

        var enumerable = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>)
            ? type
            : type.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
        return enumerable?.GetGenericArguments()[0];
    }

    private sealed class SampleWithExtras
    {
        public string? Known { get; set; }
        public string? ExtraText { get; set; }
        public List<string> ExtraList { get; set; } = [];
        public Guid NotText { get; set; }
        public int AlsoNotText { get; set; }
        public string? ExtraField;
        public SampleNested? Nested { get; set; }
        public Dictionary<string, string> Pairs { get; set; } = [];
        public List<SampleRow> Rows { get; set; } = [];
        public object? Anything { get; set; }
        public System.Text.Json.Nodes.JsonNode? Node { get; set; }
        public System.Text.Json.JsonElement Element { get; set; }
        public MongoDB.Bson.BsonDocument? Bson { get; set; }
        public SamplePair Pair { get; set; }
        public List<object> Mixed { get; set; } = [];
        public DateTimeOffset? WhenAt { get; set; }
        public SampleKind Kind { get; set; }
        public TimeSpan Span { get; set; }
        public List<Guid> Ids { get; set; } = [];
    }

    private enum SampleKind { A, B }

    private struct SamplePair
    {
        public string? Text { get; set; }
    }

    private sealed class SampleRow
    {
        public int Number { get; set; }
        public string? Extra { get; set; }
    }

    private sealed class SampleNested
    {
        public string? Known { get; set; }
        public string? ExtraText { get; set; }
    }
}
