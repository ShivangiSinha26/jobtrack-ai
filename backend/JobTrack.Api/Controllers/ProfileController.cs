using JobTrack.Api.Data;
using JobTrack.Api.Dtos;
using JobTrack.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]           // → /api/profile
public class ProfileController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProfileController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/profile
    [HttpGet]
    public async Task<ActionResult<ProfileResponse>> Get()
    {
        var userId = User.GetUserId();

        var profile = await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new ProfileResponse(u.FullName, u.Email, u.ResumeText, u.CreatedAt))   // Never return PasswordHash
            .FirstOrDefaultAsync();

        return profile is null ? NotFound() : Ok(profile);
    }

    // PUT /api/profile
    [HttpPut]
    public async Task<ActionResult<ProfileResponse>> Update(UpdateProfileRequest request)
    {
        var userId = User.GetUserId();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null)
        {
            return NotFound();
        }

        user.FullName = request.FullName.Trim();
        user.ResumeText = string.IsNullOrWhiteSpace(request.ResumeText) ? null : request.ResumeText.Trim();

        await _db.SaveChangesAsync();
        return Ok(new ProfileResponse(user.FullName, user.Email, user.ResumeText, user.CreatedAt));
    }
}
