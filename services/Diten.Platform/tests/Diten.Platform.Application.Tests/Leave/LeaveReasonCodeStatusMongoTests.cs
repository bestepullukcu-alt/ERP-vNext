using Diten.Platform.Application.Tests.TimeEntry;
using Xunit;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>MOD-0280-FU02 — each reason code comes out of the real wire with the status the specification gives it.</summary>
[Collection(LeaveMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class LeaveReasonCodeStatusMongoTests(LeaveMongoFixture fixture) : LeaveScenario(fixture)
{
    public static TheoryData<string> Codes
    {
        get
        {
            var codes = new TheoryData<string>();
            foreach (var code in LeaveExpectations.ReasonCodes.Keys)
            {
                codes.Add(code);
            }

            return codes;
        }
    }

    [Theory]
    [MemberData(nameof(Codes))]
    public async Task Each_type_code_has_its_http_status(string code)
    {
        var answer = await ProduceAsync(code);

        Assert.Equal(code, answer.ReasonCode);
        Assert.Equal(LeaveExpectations.ReasonCodes[code], answer.Status);
    }

    private async Task<ApiResult> ProduceAsync(string code)
    {
        var type = await SeedAsync("SEEDED");
        Task<ApiResult> Create(params (string, object?)[] changes) => Host.PostAsync(TypesPath, HrToken(), CreateBody("CREATED", changes));
        Task<ApiResult> Update(params (string, object?)[] changes) => Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody(changes));

        switch (code)
        {
            case "LEAVE_TYPE_CODE_INVALID": return await Create(("code", "x"));
            case "LEAVE_TYPE_CODE_IMMUTABLE": return await Update(("code", "OTHER"));
            case "LEAVE_TYPE_LABEL_REQUIRED": return await Create(("labelText", " "));
            case "LEAVE_TYPE_LABEL_TOO_LONG": return await Create(("labelText", new string('x', 201)));
            case "LEAVE_TYPE_CATEGORY_LOCKED": return await Update(("category", "other"));
            case "LEAVE_TYPE_UNIT_UNSUPPORTED": return await Create(("unit", "hour"));
            case "LEAVE_TYPE_MAX_DAYS_INVALID": return await Create(("maxDaysPerRequest", 0));
            case "LEAVE_TYPE_CARRY_OVER_LIMIT_INVALID": return await Create(("carryOverLimitDays", 366));
            case "LEAVE_TYPE_UNPAID_REDUCES_BALANCE": return await Create(("category", "unpaid"));
            case "LEAVE_TYPE_NOT_FOUND": return await Host.GetAsync($"{TypesPath}/{Guid.NewGuid()}", HrToken());
            case "LEAVE_TYPE_CODE_DUPLICATE": return await Create(("code", "SEEDED"));
            case "LEAVE_CONCURRENCY_CONFLICT": return await Update(("expectedVersion", 9));
            case "LEAVE_WRITE_OUTCOME_UNKNOWN":
                Host.Probe.Before = () => throw LeaveFaults.Error(LeaveFaults.UnknownCommit);
                return await Update();
            default: throw new InvalidOperationException($"{code} is in the table, but no request here produces it.");
        }
    }
}
