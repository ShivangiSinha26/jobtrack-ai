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
}