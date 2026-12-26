using Diten.Platform.Infrastructure.Persistence.Schema;
using Xunit;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>MOD-0280-FU02 — two profiles with one number compile without a warning and are then the same profile.</summary>
public sealed class LeaveSchemaProfileTests
{
    [Fact]
    public void Every_schema_profile_has_its_own_number()
    {
        var names = Enum.GetNames<SchemaProfile>();
        var numbers = names.Select(name => (int)Enum.Parse<SchemaProfile>(name)).Distinct().ToList();

        Assert.Contains(nameof(SchemaProfile.Leave), names);
        Assert.Equal(names.Length, numbers.Count);
    }
}
