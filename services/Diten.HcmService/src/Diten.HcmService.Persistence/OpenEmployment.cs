using Diten.HcmService.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence;

/// <summary>
/// The one place that says which employments are current, in the two forms the database is asked in. The third form, for a
/// record already read, is <see cref="EmploymentStatuses.IsCurrentlyOpen"/>. An older record has no open mark, so a filter on
/// the mark alone would miss it.
/// </summary>
public static class OpenEmployment
{
    public static FilterDefinition<EmploymentRecord> Filter()
        => Builders<EmploymentRecord>.Filter.Or(
            Builders<EmploymentRecord>.Filter.Eq(record => record.IsOpen, true),
            Builders<EmploymentRecord>.Filter.In(record => record.EmploymentStatus, EmploymentStatuses.LegacyOpen));

    /// <summary>The same, inside an aggregation.</summary>
    internal static BsonDocument Expression()
        => new("$or", new BsonArray
        {
            new BsonDocument("$eq", new BsonArray { "$IsOpen", true }),
            new BsonDocument("$in", new BsonArray
            {
                new BsonDocument("$ifNull", new BsonArray { "$EmploymentStatus", "" }),
                new BsonArray(EmploymentStatuses.LegacyOpen)
            })
        });
}
