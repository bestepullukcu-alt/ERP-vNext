using Diten.HcmService.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Diten.HcmService.Persistence.Mapping;

/// <summary>
/// Reads and writes the text of an encrypted value or of its key version. When the stored value is not text, the record still
/// opens and carries a marker of what was there; nothing can read it as a value, and writing the record puts the original
/// back, so that a write never turns a damaged value into an empty one.
/// </summary>
internal sealed class ProtectedTextSerializer : SerializerBase<string?>
{
    private const string Field = "v";

    public override string? Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        switch (context.Reader.GetCurrentBsonType())
        {
            case BsonType.String:
                return context.Reader.ReadString();
            case BsonType.Null:
                context.Reader.ReadNull();
                return null;
            default:
                var original = BsonValueSerializer.Instance.Deserialize(context);
                return UnreadableStoredText.Prefix + Convert.ToBase64String(new BsonDocument(Field, original).ToBson());
        }
    }

    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, string? value)
    {
        if (value is null)
        {
            context.Writer.WriteNull();
        }
        else if (UnreadableStoredText.IsMarker(value))
        {
            var original = BsonSerializer.Deserialize<BsonDocument>(Convert.FromBase64String(value[UnreadableStoredText.Prefix.Length..]));
            BsonValueSerializer.Instance.Serialize(context, original[Field]);
        }
        else
        {
            context.Writer.WriteString(value);
        }
    }
}
