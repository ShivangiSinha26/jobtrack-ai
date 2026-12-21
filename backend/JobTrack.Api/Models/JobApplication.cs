using System.ComponentModel.DataAnnotations;

namespace JobTrack.Api.Models;

// The possible stages of a job application.
public enum ApplicationStatus
{
    Wishlist,
    Applied,
    Interview,
    Offer,
    Rejected
}

// One job you have applied to. EF Core creates a table from this class.
public class JobApplication
{
    public int Id { get; set; }                       // Primary key (EF Core detects "Id" automatically)

    [Required, MaxLength(200)]
    public string Company { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Role { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Location { get; set; }             // "?" means optional (can be null)

    [MaxLength(500)]
    public string? JobUrl { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;

    public DateOnly AppliedOn { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    [MaxLength(2000)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int UserId { get; set; }                     // Foreign key to the User table
    public User? User { get; set; }                    // Navigation property to the User
        // ---------- Resume match (Phase 5) ----------

    // The full job description text pasted by the user (no MaxLength = nvarchar(max))
    public string? JobDescription { get; set; }

    // 0–100: how well the user's resume matches this job
    public int? MatchScore { get; set; }

    [MaxLength(2000)]
    public string? MatchSummary { get; set; }

    // Stored as comma-separated text, e.g. "C#, Angular, Azure"
    [MaxLength(2000)]
    public string? MatchedKeywords { get; set; }

    [MaxLength(2000)]
    public string? MissingKeywords { get; set; }

    // Which engine produced the result: "Azure OpenAI" or "Keyword analysis"
    [MaxLength(50)]
    public string? MatchEngine { get; set; }

    public DateTime? MatchedAt { get; set; }

    // Called when the job description changes, because the old result no longer applies
    public void ClearMatch()
    {
        MatchScore = null;
        MatchSummary = null;
        MatchedKeywords = null;
        MissingKeywords = null;
        MatchEngine = null;
        MatchedAt = null;
    }
}