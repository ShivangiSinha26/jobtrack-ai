using System.ComponentModel.DataAnnotations;
using JobTrack.Api.Models;

namespace JobTrack.Api.Dtos;

// What the client SENDS when creating or updating a job application.
// The client never sends Id, UserId, CreatedAt or match results: the server controls those.
public class JobApplicationRequest
{
    [Required, MaxLength(200)]
    public string Company { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Role { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Location { get; set; }

    [MaxLength(500)]
    public string? JobUrl { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;

    // Optional: if empty, the server uses today's date
    public DateOnly? AppliedOn { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }

    [MaxLength(20000)]
    public string? JobDescription { get; set; }
}

// What the API RETURNS to the client
public record JobApplicationResponse(
    int Id,
    string Company,
    string Role,
    string? Location,
    string? JobUrl,
    ApplicationStatus Status,
    DateOnly AppliedOn,
    string? Notes,
    DateTime CreatedAt,
    string? JobDescription,
    int? MatchScore,
    string? MatchSummary,
    string[] MatchedKeywords,
    string[] MissingKeywords,
    string? MatchEngine,
    DateTime? MatchedAt);

// Converts the database entity into the response DTO
public static class JobApplicationMappings
{
    private const int MaxKeywords = 30;
    private const int MaxKeywordLength = 60;

    public static JobApplicationResponse ToResponse(this JobApplication job) => new(
        job.Id,
        job.Company,
        job.Role,
        job.Location,
        job.JobUrl,
        job.Status,
        job.AppliedOn,
        job.Notes,
        job.CreatedAt,
        job.JobDescription,
        job.MatchScore,
        job.MatchSummary,
        SplitKeywords(job.MatchedKeywords),
        SplitKeywords(job.MissingKeywords),
        job.MatchEngine,
        job.MatchedAt);

    // "C#, Angular, Azure"  →  ["C#", "Angular", "Azure"]
    public static string[] SplitKeywords(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? []
            : value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    // ["C#", "Angular", "Azure"]  →  "C#, Angular, Azure"   (null if the list is empty)
    public static string? JoinKeywords(IEnumerable<string> keywords)
    {
        var cleaned = keywords
            .Select(k => k.Replace(",", " ").Trim())
            .Where(k => k.Length > 0)
            .Select(k => k.Length > MaxKeywordLength ? k[..MaxKeywordLength] : k)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(MaxKeywords)
            .ToList();

        return cleaned.Count == 0 ? null : string.Join(", ", cleaned);
    }
}
