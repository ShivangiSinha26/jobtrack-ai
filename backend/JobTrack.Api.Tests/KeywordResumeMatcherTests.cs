using JobTrack.Api.Services;

namespace JobTrack.Api.Tests;

public class KeywordResumeMatcherTests
{
    private readonly KeywordResumeMatcher _matcher = new();

    [Fact]
    public async Task Finds_matched_and_missing_skills_and_calculates_score()
    {
        var jd = "We need C#, ASP.NET Core, Angular and Docker experience.";
        var resume = "I build APIs with C# and ASP.NET Core, and UIs in Angular.";

        var result = await _matcher.MatchAsync(resume, jd);

        Assert.Equal(75, result.Score);                 // 3 of 4 skills
        Assert.Contains("C#", result.MatchedKeywords);
        Assert.Contains("ASP.NET Core", result.MatchedKeywords);
        Assert.Contains("Angular", result.MatchedKeywords);
        Assert.Equal(new[] { "Docker" }, result.MissingKeywords);
        Assert.Equal(KeywordResumeMatcher.EngineName, result.Engine);
    }

    [Fact]
    public async Task JavaScript_is_not_counted_as_Java()
    {
        var result = await _matcher.MatchAsync("JavaScript developer", "Looking for a JavaScript developer");

        Assert.Contains("JavaScript", result.MatchedKeywords);
        Assert.DoesNotContain("Java", result.MatchedKeywords);
        Assert.DoesNotContain("Java", result.MissingKeywords);
    }

    [Fact]
    public async Task Matching_ignores_upper_and_lower_case()
    {
        var result = await _matcher.MatchAsync("worked on sql server databases", "Strong SQL SERVER skills");

        Assert.Equal(100, result.Score);
        Assert.Contains("SQL Server", result.MatchedKeywords);
    }

    [Fact]
    public async Task Common_english_words_are_not_treated_as_skills()
    {
        // "rest" and "solid" are normal words here, not REST or SOLID
        var result = await _matcher.MatchAsync("Resume", "You will rest assured that a solid team supports you.");

        Assert.Equal(0, result.Score);
        Assert.Empty(result.MatchedKeywords);
        Assert.Empty(result.MissingKeywords);
    }

    [Fact]
    public async Task Returns_zero_when_job_description_has_no_known_skills()
    {
        var result = await _matcher.MatchAsync("C# developer", "We are a friendly team in Bengaluru.");

        Assert.Equal(0, result.Score);
        Assert.Empty(result.MatchedKeywords);
        Assert.Empty(result.MissingKeywords);
    }
}
