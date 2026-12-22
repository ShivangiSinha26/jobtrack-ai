using JobTrack.Api.Controllers;
using JobTrack.Api.Dtos;
using JobTrack.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Api.Tests;

public class JobApplicationsControllerTests
{
    [Fact]
    public async Task GetAll_returns_only_the_current_users_jobs()
    {
        using var db = TestHelpers.CreateDb();
        TestHelpers.AddJob(db, userId: 1, "Microsoft");
        TestHelpers.AddJob(db, userId: 1, "Google");
        TestHelpers.AddJob(db, userId: 2, "Amazon");      // someone else's job

        var controller = new JobApplicationsController(db, new FakeResumeMatcher()).AsUser(1);
        var result = await controller.GetAll(status: null, search: null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var jobs = Assert.IsAssignableFrom<IEnumerable<JobApplicationResponse>>(ok.Value).ToList();
        Assert.Equal(2, jobs.Count);
        Assert.DoesNotContain(jobs, j => j.Company == "Amazon");
    }

    [Fact]
    public async Task GetAll_filters_by_status()
    {
        using var db = TestHelpers.CreateDb();
        TestHelpers.AddJob(db, 1, "Microsoft", ApplicationStatus.Interview);
        TestHelpers.AddJob(db, 1, "Google", ApplicationStatus.Applied);

        var controller = new JobApplicationsController(db, new FakeResumeMatcher()).AsUser(1);
        var result = await controller.GetAll(ApplicationStatus.Interview, search: null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var jobs = Assert.IsAssignableFrom<IEnumerable<JobApplicationResponse>>(ok.Value).ToList();
        Assert.Single(jobs);
        Assert.Equal("Microsoft", jobs[0].Company);
    }

    [Fact]
    public async Task GetById_for_another_users_job_returns_404()
    {
        using var db = TestHelpers.CreateDb();
        var othersJob = TestHelpers.AddJob(db, userId: 2, "Amazon");

        var controller = new JobApplicationsController(db, new FakeResumeMatcher()).AsUser(1);
        var result = await controller.GetById(othersJob.Id);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_sets_the_owner_from_the_token()
    {
        using var db = TestHelpers.CreateDb();
        var controller = new JobApplicationsController(db, new FakeResumeMatcher()).AsUser(7);

        var result = await controller.Create(new JobApplicationRequest { Company = "  Infosys ", Role = "Developer" });

        Assert.IsType<CreatedAtActionResult>(result.Result);
        var saved = await db.JobApplications.SingleAsync();
        Assert.Equal(7, saved.UserId);
        Assert.Equal("Infosys", saved.Company);      // trimmed
    }

    [Fact]
    public async Task Delete_for_another_users_job_returns_404_and_keeps_the_job()
    {
        using var db = TestHelpers.CreateDb();
        var othersJob = TestHelpers.AddJob(db, userId: 2, "Amazon");

        var controller = new JobApplicationsController(db, new FakeResumeMatcher()).AsUser(1);
        var result = await controller.Delete(othersJob.Id);

        Assert.IsType<NotFoundResult>(result);
        Assert.Equal(1, await db.JobApplications.CountAsync());
    }

    [Fact]
    public async Task Match_saves_the_score_and_keywords()
    {
        using var db = TestHelpers.CreateDb();
        TestHelpers.AddUser(db, 1, resumeText: "C# and Angular developer");
        var job = TestHelpers.AddJob(db, 1, "Microsoft", jobDescription: "C#, Angular, Docker");

        var controller = new JobApplicationsController(db, new FakeResumeMatcher()).AsUser(1);
        var result = await controller.Match(job.Id, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<JobApplicationResponse>(ok.Value);
        Assert.Equal(85, response.MatchScore);
        Assert.Equal(new[] { "C#", "Angular" }, response.MatchedKeywords);
        Assert.Equal(new[] { "Docker" }, response.MissingKeywords);
    }

    [Fact]
    public async Task Match_without_resume_returns_400()
    {
        using var db = TestHelpers.CreateDb();
        TestHelpers.AddUser(db, 1, resumeText: null);
        var job = TestHelpers.AddJob(db, 1, "Microsoft", jobDescription: "C#, Angular");

        var controller = new JobApplicationsController(db, new FakeResumeMatcher()).AsUser(1);
        var result = await controller.Match(job.Id, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Changing_the_job_description_clears_the_old_match()
    {
        using var db = TestHelpers.CreateDb();
        TestHelpers.AddUser(db, 1, resumeText: "C# developer");
        var job = TestHelpers.AddJob(db, 1, "Microsoft", jobDescription: "C#");
        var controller = new JobApplicationsController(db, new FakeResumeMatcher()).AsUser(1);
        await controller.Match(job.Id, CancellationToken.None);

        var result = await controller.Update(job.Id, new JobApplicationRequest
        {
            Company = "Microsoft",
            Role = "Developer",
            JobDescription = "A completely new description"
        });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<JobApplicationResponse>(ok.Value);
        Assert.Null(response.MatchScore);
    }
}
