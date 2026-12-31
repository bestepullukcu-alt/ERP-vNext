using System.Text;
using System.Text.RegularExpressions;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MongoDB.Bson;

namespace Diten.HcmService.Persistence;

/// <summary>
/// The list of employees and open requests as one aggregation on the employees: the employments are folded in, the requests
/// are added, and counting, sorting and paging happen on the whole set in the database. Every part carries its own tenant and
/// soft-delete condition.
/// </summary>
public static class EmployeeRegistryPipeline
{
    /// <summary>The sort of a page. It always ends with the id, so that rows of equal value keep their place across pages.</summary>
    public static BsonDocument Sort(EmployeeRegistryOrder order, bool descending)
    {
        var direction = descending ? -1 : 1;
        var field = order switch
        {
            EmployeeRegistryOrder.EmployeeNumber => "Number",
            EmployeeRegistryOrder.StartDate => "Start",
            EmployeeRegistryOrder.Status => "Rank",
            _ => "Name"
        };
        return new BsonDocument { { field, direction }, { "_id", direction } };
    }

    public static BsonDocument[] Build(Guid tenantId, EmployeeRegistryCriteria criteria)
    {
        var tenant = tenantId.ToString("D");
        var stages = new List<BsonDocument>
        {
            new("$match", Alive(tenant)),
            new("$project", new BsonDocument
            {
                { "_id", 0 },
                { "Key", "$_id" },
                { "Person", new BsonDocument
                    {
                        { "Number", "$EmployeeNumber" },
                        { "Name", FullName() },
                        { "Version", "$Version" }
                    }
                }
            }),
            new("$unionWith", new BsonDocument
            {
                { "coll", HcmCollections.EmploymentRecords },
                { "pipeline", new BsonArray
                    {
                        new BsonDocument("$match", Alive(tenant)),
                        new BsonDocument("$project", new BsonDocument
                        {
                            { "_id", 0 },
                            { "Key", "$EmployeeId" },
                            { "Employment", new BsonDocument
                                {
                                    { "Open", OpenEmployment.Expression() },
                                    { "Start", "$StartDate" },
                                    { "Id", "$_id" },
                                    { "Status", "$EmploymentStatus" },
                                    { "Company", "$LegalEntityId" },
                                    { "Unit", "$OrganizationUnitId" },
                                    { "Position", "$PositionId" }
                                }
                            }
                        })
                    }
                }
            }),
            // The current employment first, without one the latest; a person's own document has none and comes last.
            new("$sort", new BsonDocument { { "Employment.Open", -1 }, { "Employment.Start", -1 }, { "Employment.Id", -1 } }),
            new("$group", new BsonDocument
            {
                { "_id", "$Key" },
                { "Person", new BsonDocument("$max", "$Person") },
                { "Employment", new BsonDocument("$first", "$Employment") }
            }),
            new("$match", new BsonDocument("Person", new BsonDocument("$ne", BsonNull.Value))),
            new("$project", new BsonDocument
            {
                { "Request", new BsonDocument("$literal", false) },
                { "Number", new BsonDocument("$ifNull", new BsonArray { "$Person.Number", "" }) },
                { "Name", "$Person.Name" },
                { "Company", "$Employment.Company" },
                { "Unit", "$Employment.Unit" },
                { "Position", "$Employment.Position" },
                { "Start", "$Employment.Start" },
                { "Status", Switch("$Employment.Status", new()
                    {
                        { EmploymentStatuses.Pending, EmployeeRegistryStatuses.PendingStart },
                        { EmploymentStatuses.Active, EmployeeRegistryStatuses.Active },
                        { EmploymentStatuses.LegacyActive, EmployeeRegistryStatuses.Active },
                        { EmploymentStatuses.Cancelled, EmployeeRegistryStatuses.Cancelled }
                    }) },
                { "Version", "$Person.Version" }
            }),
            new("$unionWith", new BsonDocument
            {
                { "coll", HcmCollections.DraftSessions },
                { "pipeline", Requests(tenant) }
            }),
            new("$addFields", new BsonDocument("Rank", Rank()))
        };

        var user = criteria.UserId.ToString("D");
        var view = criteria.View switch
        {
            EmployeeRegistryView.MyDrafts => new BsonDocument
            {
                { "Request", true }, { "Status", EmployeeRegistryStatuses.Draft }, { "Owner", user }
            },
            EmployeeRegistryView.AwaitingMyApproval => new BsonDocument
            {
                { "Request", true },
                { "RequestStatus", nameof(EmployeeDraftRequestStatus.PendingApproval) },
                { "Candidates", user },
                { "Owner", new BsonDocument("$ne", user) }
            },
            EmployeeRegistryView.StartingSoon => new BsonDocument("Status", EmployeeRegistryStatuses.PendingStart),
            _ => new BsonDocument()
        };
        var viewed = new List<BsonDocument> { new("$match", view) };

        // A cancelled request is listed only when the state filter asks for it; a cancelled employment always is.
        if (!criteria.Statuses.Contains(EmployeeRegistryStatuses.Cancelled, StringComparer.Ordinal))
        {
            viewed.Add(new BsonDocument("$match", new BsonDocument("$nor", new BsonArray
            {
                new BsonDocument { { "Request", true }, { "Status", EmployeeRegistryStatuses.Cancelled } }
            })));
        }

        BsonDocument[] filtering = [.. viewed, .. Filters(criteria).Select(filter => new BsonDocument("$match", filter))];
        var items = new BsonArray(filtering)
        {
            new BsonDocument("$sort", Sort(criteria.Order, criteria.Descending)),
            new BsonDocument("$skip", criteria.Start),
            new BsonDocument("$limit", criteria.Length)
        };
        var filtered = new BsonArray(filtering)
        {
            new BsonDocument("$count", "Count")
        };
        stages.Add(new BsonDocument("$facet", new BsonDocument
        {
            { "Total", new BsonArray(viewed) { new BsonDocument("$count", "Count") } },
            { "Filtered", filtered },
            { "Items", items },
            // The choices of the company filter: of every row the list can show, before the view and the filters.
            { "Companies", new BsonArray { new BsonDocument("$group", new BsonDocument("_id", "$Company")) } }
        }));

        return [.. stages];
    }

    /// <summary>
    /// The entered text as a literal pattern. The database's case-insensitive match does not know that the four Turkish forms
    /// of i belong together, so each of them matches all four.
    /// </summary>
    public static string SearchPattern(string search)
    {
        var pattern = new StringBuilder();
        foreach (var character in Regex.Escape(search))
        {
            pattern.Append(character is 'i' or 'I' or 'ı' or 'İ' ? "[iIıİ]" : character.ToString());
        }

        return pattern.ToString();
    }

    private static List<BsonDocument> Filters(EmployeeRegistryCriteria criteria)
    {
        var filters = new List<BsonDocument>();
        if (criteria.Statuses.Count > 0)
        {
            filters.Add(new BsonDocument("Status", new BsonDocument("$in", new BsonArray(criteria.Statuses))));
        }

        if (criteria.OrganizationUnitIds.Count > 0)
        {
            filters.Add(new BsonDocument("Unit", new BsonDocument("$in",
                new BsonArray(criteria.OrganizationUnitIds.Select(id => id.ToString("D"))))));
        }

        if (criteria.LegalEntityIds.Count > 0)
        {
            filters.Add(new BsonDocument("Company", new BsonDocument("$in",
                new BsonArray(criteria.LegalEntityIds.Select(id => id.ToString("D"))))));
        }

        if (criteria.Search is { } search)
        {
            var expression = new BsonRegularExpression(SearchPattern(search), "i");
            filters.Add(new BsonDocument("$or", new BsonArray
            {
                new BsonDocument("Name", expression),
                new BsonDocument("Number", expression)
            }));
        }

        return filters;
    }

    private static BsonArray Requests(string tenant)
    {
        var match = Alive(tenant);
        match.Add("OwnerUserId", new BsonDocument("$type", "string"));
        match.Add("RequestStatus", new BsonDocument("$ne", nameof(EmployeeDraftRequestStatus.Approved)));
        return
        [
            new BsonDocument("$match", match),
            new BsonDocument("$project", new BsonDocument
            {
                { "Request", new BsonDocument("$literal", true) },
                { "Number", new BsonDocument("$literal", "") },
                { "Name", FullName() },
                { "Company", "$LegalEntityId" },
                { "Unit", "$OrganizationUnitId" },
                { "Position", "$PositionId" },
                { "Start", "$PlannedStartDate" },
                { "Status", Switch("$RequestStatus", new()
                    {
                        { nameof(EmployeeDraftRequestStatus.Draft), EmployeeRegistryStatuses.Draft },
                        { nameof(EmployeeDraftRequestStatus.Submitting), EmployeeRegistryStatuses.PendingApproval },
                        { nameof(EmployeeDraftRequestStatus.PendingApproval), EmployeeRegistryStatuses.PendingApproval },
                        { nameof(EmployeeDraftRequestStatus.Withdrawing), EmployeeRegistryStatuses.PendingApproval },
                        { nameof(EmployeeDraftRequestStatus.Cancelled), EmployeeRegistryStatuses.Cancelled }
                    }) },
                { "Version", "$Version" },
                { "Owner", "$OwnerUserId" },
                { "RequestStatus", "$RequestStatus" },
                { "Candidates", "$CandidateUserIds" }
            })
        ];
    }

    private static BsonDocument Alive(string tenant) => new() { { "TenantId", tenant }, { "IsDeleted", false } };

    /// <summary>The first, middle and last name, joined; a part that is blank leaves no gap.</summary>
    private static BsonDocument FullName()
    {
        static BsonDocument Part(string field)
            => new("$trim", new BsonDocument("input", new BsonDocument("$ifNull", new BsonArray { field, "" })));

        return new BsonDocument("$reduce", new BsonDocument
        {
            { "input", new BsonDocument("$filter", new BsonDocument
                {
                    { "input", new BsonArray { Part("$LegalFirstName"), Part("$LegalMiddleName"), Part("$LegalLastName") } },
                    { "cond", new BsonDocument("$ne", new BsonArray { "$$this", "" }) }
                })
            },
            { "initialValue", "" },
            { "in", new BsonDocument("$concat", new BsonArray
                {
                    "$$value",
                    new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { "$$value", "" }), "", " " }),
                    "$$this"
                })
            }
        });
    }

    private static BsonDocument Switch(string field, Dictionary<string, string> cases)
        => new("$switch", new BsonDocument
        {
            { "branches", new BsonArray(cases.Select(item => new BsonDocument
                {
                    { "case", new BsonDocument("$eq", new BsonArray { field, item.Key }) },
                    { "then", item.Value }
                })) },
            { "default", "" }
        });

    private static BsonDocument Rank()
        => new("$switch", new BsonDocument
        {
            { "branches", new BsonArray(EmployeeRegistryStatuses.All.Select((status, index) => new BsonDocument
                {
                    { "case", new BsonDocument("$eq", new BsonArray { "$Status", status }) },
                    { "then", index }
                })) },
            { "default", EmployeeRegistryStatuses.All.Count }
        });
}
