using System.Security.Claims;
using JobTrack.Api.Data;
using JobTrack.Api.Models;
using JobTrack.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Api.Tests;

internal static class TestHelpers
{
    // A fresh in-memory database for each test, so tests never affect each other
    public static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    // Pretends the request came from a logged-in user with this id (as if a valid JWT was sent)
    public static T AsUser<T>(this T controller, int userId) where T : ControllerBase
    {
        var identity = new ClaimsIdentity(new[] { new Claim("sub", userId.ToString()) }, "Test");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return controller;
    }

    public static User AddUser(AppDbContext db, int id, string? resumeText = null)
    {
        var user = new User
        {
            Id = id,
            FullName = $"User {id}",
            Email = $"user{id}@test.com",
            PasswordHash = "not-used",
            ResumeText = resumeText
        };
        db.Users.Add(user);
        db.SaveChanges();
        return user;
    }

    public static JobApplication AddJob(AppDbContext db, int userId, string company, ApplicationStatus status = ApplicationStatus.Applied, string? jobDescription = null)
    {
        var job = new JobApplication
        {
            UserId = userId,
            Company = company,
            Role = "Developer",
            Status = status,
            JobDescription = jobDescription
        };
        db.JobApplications.Add(job);
        db.SaveChanges();
        return job;
    }
}

// Test doubles ("fakes") so tests don't depend on real JWT signing or a real AI service
internal class FakeTokenService : ITokenService
{
    public (string Token, DateTime ExpiresAt) CreateToken(User user) => ($"token-for-{user.Id}", DateTime.UtcNow.AddHours(1));
}

internal class FakeResumeMatcher : IResumeMatcher
{
    public Task<MatchResult> MatchAsync(string resumeText, string jobDescription, CancellationToken cancellationToken = default) =>
        Task.FromResult(new MatchResult(85, "Good fit.", ["C#", "Angular"], ["Docker"], "Fake"));
}
