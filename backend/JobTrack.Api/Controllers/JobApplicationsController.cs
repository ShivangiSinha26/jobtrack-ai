using JobTrack.Api.Data;
using JobTrack.Api.Dtos;
using JobTrack.Api.Extensions;
using JobTrack.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Api.Controllers;

[ApiController]
[Authorize]                           // Every endpoint here needs a valid token (else 401)
[Route("api/[controller]")]           // → /api/jobapplications
public class JobApplicationsController : ControllerBase
{
    private readonly AppDbContext _db;

    public JobApplicationsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/jobapplications?status=Interview&search=micro
    [HttpGet]
    public async Task<ActionResult<IEnumerable<JobApplicationResponse>>> GetAll(
        [FromQuery] ApplicationStatus? status,
        [FromQuery] string? search)
    {
        var userId = User.GetUserId();

        var query = _db.JobApplications
            .AsNoTracking()
            .Where(j => j.UserId == userId);          // Only MY jobs

        if (status.HasValue)
        {
            query = query.Where(j => j.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(j => j.Company.Contains(term) || j.Role.Contains(term));
        }

        var jobs = await query
            .OrderByDescending(j => j.AppliedOn)
            .ThenByDescending(j => j.Id)
            .ToListAsync();

        return Ok(jobs.Select(j => j.ToResponse()));
    }

    // GET /api/jobapplications/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<JobApplicationResponse>> GetById(int id)
    {
        var userId = User.GetUserId();

        var job = await _db.JobApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId);

        return job is null ? NotFound() : Ok(job.ToResponse());
    }

    // POST /api/jobapplications
    [HttpPost]
    public async Task<ActionResult<JobApplicationResponse>> Create(JobApplicationRequest request)
    {
        var job = new JobApplication
        {
            UserId = User.GetUserId(),                       // Owner comes from the token, never from the client
            Company = request.Company.Trim(),
            Role = request.Role.Trim(),
            Location = request.Location,
            JobUrl = request.JobUrl,
            Status = request.Status,
            AppliedOn = request.AppliedOn ?? DateOnly.FromDateTime(DateTime.UtcNow),
            Notes = request.Notes
        };

        _db.JobApplications.Add(job);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job.ToResponse());
    }

    // PUT /api/jobapplications/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<JobApplicationResponse>> Update(int id, JobApplicationRequest request)
    {
        var userId = User.GetUserId();

        var job = await _db.JobApplications
            .FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId);

        if (job is null)
        {
            return NotFound();      // Also returned for OTHER users' jobs, so we don't reveal they exist
        }

        job.Company = request.Company.Trim();
        job.Role = request.Role.Trim();
        job.Location = request.Location;
        job.JobUrl = request.JobUrl;
        job.Status = request.Status;
        job.AppliedOn = request.AppliedOn ?? job.AppliedOn;
        job.Notes = request.Notes;

        await _db.SaveChangesAsync();
        return Ok(job.ToResponse());
    }

    // DELETE /api/jobapplications/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.GetUserId();

        var job = await _db.JobApplications
            .FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId);

        if (job is null)
        {
            return NotFound();
        }

        _db.JobApplications.Remove(job);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}