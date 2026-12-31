using Diten.HcmService.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Diten.HcmService.Persistence.Mapping;

/// <summary>
/// How the records are stored. Ids are text and states are their names. A field the class does not know is ignored, so older
/// records stay readable. The clear form of the sensitive values has no mapping: only <c>Protected</c> is written.
/// </summary>
internal static class HcmClassMaps
{
    private static readonly object Gate = new();
    private static bool _registered;

    public static void Register()
    {
        lock (Gate)
        {
            if (_registered)
            {
                return;
            }

            RegisterGuidSerializer();

            // The driver accepts the members of a base class only in the map of the base class.
            Map<EntityBase>(map => map.MapIdMember(entity => entity.Id));
            Map<EmployeeDraftSession>(map =>
            {
                map.GetMemberMap(draft => draft.SubmittedAtUtc).SetIgnoreIfNull(true);
                map.GetMemberMap(draft => draft.CandidateUserIds).SetIgnoreIfNull(true);
                map.GetMemberMap(draft => draft.LinkedEmployeeId).SetIgnoreIfNull(true);
                map.GetMemberMap(draft => draft.SimilarPersonDecision).SetIgnoreIfNull(true);
                map.GetMemberMap(draft => draft.SeenCandidateKeys).SetIgnoreIfNull(true);
                map.GetMemberMap(draft => draft.SimilarPersonCandidateKey).SetIgnoreIfNull(true);
                map.GetMemberMap(draft => draft.SeenDirectoryCandidates).SetIgnoreIfNull(true);
                map.GetMemberMap(draft => draft.DateOfBirthSource).SetIgnoreIfNull(true);
                map.GetMemberMap(draft => draft.HasEnteredName).SetIgnoreIfDefault(true);
                map.GetMemberMap(draft => draft.EnteredFirstName).SetIgnoreIfNull(true);
                map.GetMemberMap(draft => draft.EnteredMiddleName).SetIgnoreIfNull(true);
                map.GetMemberMap(draft => draft.EnteredLastName).SetIgnoreIfNull(true);
                map.GetMemberMap(draft => draft.HasEnteredDateOfBirth).SetIgnoreIfDefault(true);
                map.GetMemberMap(draft => draft.EnteredDateOfBirthSource).SetIgnoreIfNull(true);
                map.UnmapMember(draft => draft.DateOfBirth);
                map.UnmapMember(draft => draft.PersonalEmail);
                map.UnmapMember(draft => draft.MobilePhone);
                map.UnmapMember(draft => draft.EnteredDateOfBirth);
            });
            Map<Employee>(map =>
            {
                map.UnmapMember(employee => employee.DateOfBirth);
                map.UnmapMember(employee => employee.PersonalEmail);
                map.UnmapMember(employee => employee.Phone);

                // Read from older records; a new record does not have them at all.
                map.GetMemberMap(employee => employee.EmployeeStatus).SetIgnoreIfNull(true);
                map.GetMemberMap(employee => employee.WorkerType).SetIgnoreIfNull(true);
                map.GetMemberMap(employee => employee.EmploymentType).SetIgnoreIfNull(true);
                map.GetMemberMap(employee => employee.HireDate).SetIgnoreIfNull(true);
                map.GetMemberMap(employee => employee.TerminationDate).SetIgnoreIfNull(true);
            });
            Map<SeenDirectoryCandidate>(map => map.GetMemberMap(candidate => candidate.EmployeeNumber).SetIgnoreIfNull(true));
            // A value here that is not text must not stop the record from being read; see ProtectedTextSerializer.
            Map<EmployeeProtectedFields>(map =>
            {
                // An employee never has it.
                map.GetMemberMap(fields => fields.EnteredDateOfBirth).SetIgnoreIfNull(true);
                Guard(map,
                    nameof(EmployeeProtectedFields.DateOfBirth),
                    nameof(EmployeeProtectedFields.PersonalEmail),
                    nameof(EmployeeProtectedFields.MobilePhone),
                    nameof(EmployeeProtectedFields.DateOfBirthDigest),
                    nameof(EmployeeProtectedFields.PersonalEmailDigest),
                    nameof(EmployeeProtectedFields.EncryptionKeyVersion),
                    nameof(EmployeeProtectedFields.EnteredDateOfBirth),
                    nameof(EmployeeProtectedFields.DigestKeyVersion));
            });
            Map<EmploymentRecord>();
            Map<EmployeeChangeHistory>(map => Guard(map, nameof(EmployeeChangeHistory.EncryptionKeyVersion)));
            Map<EmployeeFieldChange>(map => Guard(map, nameof(EmployeeFieldChange.OldValue), nameof(EmployeeFieldChange.NewValue)));
            Map<EmployeeProtectionKeyCheck>(map => map.MapIdMember(check => check.Id));

            _registered = true;
        }
    }

    private static void Map<T>(Action<BsonClassMap<T>>? configure = null)
    {
        if (BsonClassMap.IsClassMapRegistered(typeof(T)))
        {
            return;
        }

        BsonClassMap.RegisterClassMap<T>(map =>
        {
            map.AutoMap();
            map.SetIgnoreExtraElements(true);
            configure?.Invoke(map);
            foreach (var member in map.DeclaredMemberMaps)
            {
                StoreAsText(member);
            }
        });
    }

    private static void Guard(BsonClassMap map, params string[] members)
    {
        foreach (var member in members)
        {
            map.GetMemberMap(member).SetSerializer(new ProtectedTextSerializer());
        }
    }

    private static void StoreAsText(BsonMemberMap member)
    {
        if (member.MemberType == typeof(List<Guid>))
        {
            member.SetSerializer(new EnumerableInterfaceImplementerSerializer<List<Guid>, Guid>(new GuidSerializer(BsonType.String)));
        }
        else if (member.MemberType == typeof(Guid))
        {
            member.SetSerializer(new GuidSerializer(BsonType.String));
        }
        else if (member.MemberType == typeof(Guid?))
        {
            member.SetSerializer(new NullableSerializer<Guid>(new GuidSerializer(BsonType.String)));
        }
        else if (member.MemberType == typeof(EmployeeDraftRequestStatus))
        {
            member.SetSerializer(new EnumSerializer<EmployeeDraftRequestStatus>(BsonType.String));
        }
        else if (member.MemberType == typeof(SimilarPersonDecision?))
        {
            member.SetSerializer(new NullableSerializer<SimilarPersonDecision>(new EnumSerializer<SimilarPersonDecision>(BsonType.String)));
        }
        else if (member.MemberType == typeof(DraftValueSource?))
        {
            member.SetSerializer(new NullableSerializer<DraftValueSource>(new EnumSerializer<DraftValueSource>(BsonType.String)));
        }
        else if (member.MemberType == typeof(EmployeeProtectionKeyKind))
        {
            member.SetSerializer(new EnumSerializer<EmployeeProtectionKeyKind>(BsonType.String));
        }
    }

    private static void RegisterGuidSerializer()
    {
        try
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        }
        catch (BsonSerializationException)
        {
            // Another service/test host may have already registered the serializer in-process.
        }
    }
}
