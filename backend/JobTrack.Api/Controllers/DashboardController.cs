using JobTrack.Api.Data;
using JobTrack.Api.Dtos;
using JobTrack.Api.Extensions;
using JobTrack.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]           // → /api/dashboard
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/dashboard
    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> Get()
    {
        var userId = User.GetUserId();
        var myJobs = _db.JobApplications.AsNoTracking().Where(j => j.UserId == userId);

        // GROUP BY Status → runs as one SQL query: SELECT Status, COUNT(*) ... GROUP BY Status
        var counts = await myJobs
            .GroupBy(j => j.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        // Include every status, even ones with 0 applications, so the chart always has all bars
        var byStatus = Enum.GetValues<ApplicationStatus>()
            .ToDictionary(
                s => s.ToString(),
                s => counts.FirstOrDefault(c => c.Status == s)?.Count ?? 0);

        var total = byStatus.Values.Sum();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var last7Days = await myJobs.CountAsync(j => j.AppliedOn >= today.AddDays(-6));
        var last30Days = await myJobs.CountAsync(j => j.AppliedOn >= today.AddDays(-29));

        // Response rate = (Interview + Offer) / applications actually sent (everything except Wishlist)
        var sent = total - byStatus[nameof(ApplicationStatus.Wishlist)];
        var responses = byStatus[nameof(ApplicationStatus.Interview)] + byStatus[nameof(ApplicationStatus.Offer)];
        var responseRate = sent == 0 ? 0 : Math.Round(responses * 100.0 / sent, 1);

        var averageScore = await myJobs
            .Where(j => j.MatchScore != null)
            .AverageAsync(j => (double?)j.MatchScore);

        var recent = await myJobs
            .OrderByDescending(j => j.CreatedAt)
            .Take(5)
            .ToListAsync();

        return Ok(new DashboardResponse(
            total,
            byStatus,
            last7Days,
            last30Days,
            responseRate,
            averageScore is null ? null : Math.Round(averageScore.Value, 1),
            recent.Select(j => j.ToResponse()).ToList()));
    }
}
