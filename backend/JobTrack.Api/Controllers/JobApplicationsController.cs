using JobTrack.Api.Data;
using JobTrack.Api.Dtos;
using JobTrack.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Api.Controllers;

[ApiController]            //turns on automatic model validation(400 bad request on invalid response)
[Route("api/[controller]")]        // [controller] = "JobApplications" ->url
public class JobApplicationsController : ControllerBase
{
    private readonly AppDbContext _db;

    public JobApplicationsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/JobApplications  --> all jobs
    // GET: api/JobApplications?status=Offer  -->only job with that status  --> single job
    [HttpGet]
    public async Task<ActionResult<IEnumerable<JobApplicationResponse>>> GetAll([FromQuery] 
    ApplicationStatus? status)
    {
        var query = _db.JobApplications.AsNoTracking(); // no tracking for read only queries

        if (status.HasValue)
        {
            query = query.Where(j => j.Status == status.Value);
        }

        var jobs =await query.OrderByDescending(j => j.AppliedOn)
            .ToListAsync();

        return Ok(jobs.Select(j => j.ToResponse()));
    }

    // GET /api/JobApplications/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<JobApplicationResponse>> GetById(int id)
    {
        var job = await _db.JobApplications.AsNoTracking()
            .FirstOrDefaultAsync(j => j.Id == id);
        if (job is null)
        {
            return NotFound();  
        }
        return Ok(job.ToResponse());  
    }

    [HttpPost]
    public async Task<ActionResult<JobApplicationResponse>> Create(JobAppliccationRequest request)
    {
        var job = new JobApplication
        {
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

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, JobAppliccationRequest request)
    {
        var job = await _db.JobApplications.FindAsync(id);
        if (job is null)
        {
            return NotFound();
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

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteJobApplication(int id)
    {
        var job = await _db.JobApplications.FindAsync(id);
        if (job is null)
        {
            return NotFound();
        }

        _db.JobApplications.Remove(job);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}