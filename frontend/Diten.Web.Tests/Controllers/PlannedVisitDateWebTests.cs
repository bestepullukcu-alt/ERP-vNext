using System.Globalization;
using System.Text.Json;
using Diten.Web.Controllers.CRM;
using Diten.Web.Models.CRM;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>The planned day must reach CRM as the author picked it, whatever offset the form binder gave it: the UTC date
/// of a day bound at +03:00 is the previous day, so opening and saving a visit moved it one day back each time.</summary>
public sealed class PlannedVisitDateWebTests
{
    [Theory]
    [InlineData(3)]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(14)]
    public void Picked_day_is_sent_unchanged_in_every_offset(int hours)
    {
        var model = new PlannedVisitEditViewModel
        {
            PlannedDate = new DateTimeOffset(2026, 12, 30, 0, 0, 0, TimeSpan.FromHours(hours))
        };

        foreach (var isEdit in new[] { false, true })
        {
            var json = JsonSerializer.SerializeToElement(PlannedVisitsController.ToPayload(model, isEdit));
            Assert.Equal("2026-12-30", json.GetProperty("plannedDate").GetString());
        }
    }

    [Fact]
    public void Picked_day_does_not_follow_the_interface_calendar()
    {
        var before = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("ar-SA"); // default calendar is not Gregorian
            Assert.Equal("2026-12-30", PlannedVisitsController.PickedDay(new DateTimeOffset(2026, 12, 30, 0, 0, 0, TimeSpan.FromHours(3))));
        }
        finally { CultureInfo.CurrentCulture = before; }

        Assert.Null(PlannedVisitsController.PickedDay(null));
    }
}
