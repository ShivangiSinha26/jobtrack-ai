using JobTrack.Api.Data;
using JobTrack.Api.Dtos;
using JobTrack.Api.Extensions;
using JobTrack.Api.Models;
using JobTrack.Api.Services;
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
    private readonly IResumeMatcher _matcher;

    public JobApplicationsController(AppDbContext db, IResumeMatcher matcher)
    {
        _db = db;
        _matcher = matcher;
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
            Notes = request.Notes,
            JobDescription = request.JobDescription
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

        // If the job description changed, the old match result is out of date
        if (job.JobDescription != request.JobDescription)
        {
            job.ClearMatch();
        }

        job.Company = request.Company.Trim();
        job.Role = request.Role.Trim();
        job.Location = request.Location;
        job.JobUrl = request.JobUrl;
        job.Status = request.Status;
        job.AppliedOn = request.AppliedOn ?? job.AppliedOn;
        job.Notes = request.Notes;
        job.JobDescription = request.JobDescription;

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

    // POST /api/jobapplications/5/match
    // Compares the user's resume (from Profile) with this job's description and saves the result.
    [HttpPost("{id:int}/match")]
    public async Task<ActionResult<JobApplicationResponse>> Match(int id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        var job = await _db.JobApplications
            .FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId, cancellationToken);

        if (job is null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(job.JobDescription))
        {
            return BadRequest(new { message = "Add the job description to this application first (click Edit)." });
        }

        var resumeText = await _db.Users
            .Where(u => u.Id == userId)
            .Select(u => u.ResumeText)
            .FirstOrDefaultAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(resumeText))
        {
            return BadRequest(new { message = "Add your resume text on the Profile page first." });
        }

        MatchResult result;
        try
        {
            result = await _matcher.MatchAsync(resumeText, job.JobDescription, cancellationToken);
        }
        catch (ResumeMatchException ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { message = ex.Message });   // 502: an upstream service failed
        }

        job.MatchScore = result.Score;
        job.MatchSummary = result.Summary;
        job.MatchedKeywords = JobApplicationMappings.JoinKeywords(result.MatchedKeywords);
        job.MissingKeywords = JobApplicationMappings.JoinKeywords(result.MissingKeywords);
        job.MatchEngine = result.Engine;
        job.MatchedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return Ok(job.ToResponse());
    }
}
