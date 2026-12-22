using JobTrack.Api.Controllers;
using JobTrack.Api.Dtos;
using JobTrack.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace JobTrack.Api.Tests;

public class DashboardControllerTests
{
    [Fact]
    public async Task Calculates_counts_and_response_rate_for_the_current_user_only()
    {
        using var db = TestHelpers.CreateDb();
        TestHelpers.AddJob(db, 1, "A", ApplicationStatus.Wishlist);     // not sent yet
        TestHelpers.AddJob(db, 1, "B", ApplicationStatus.Applied);
        TestHelpers.AddJob(db, 1, "C", ApplicationStatus.Applied);
        TestHelpers.AddJob(db, 1, "D", ApplicationStatus.Interview);
        TestHelpers.AddJob(db, 1, "E", ApplicationStatus.Rejected);
        TestHelpers.AddJob(db, 2, "Other user", ApplicationStatus.Offer);

        var controller = new DashboardController(db).AsUser(1);
        var result = await controller.Get();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dashboard = Assert.IsType<DashboardResponse>(ok.Value);

        Assert.Equal(5, dashboard.Total);
        Assert.Equal(2, dashboard.ByStatus["Applied"]);
        Assert.Equal(0, dashboard.ByStatus["Offer"]);                  // the other user's offer isn't counted
        Assert.Equal(25, dashboard.ResponseRate);                       // 1 interview / 4 sent = 25%
        Assert.Null(dashboard.AverageMatchScore);                       // nothing matched yet
    }
}
