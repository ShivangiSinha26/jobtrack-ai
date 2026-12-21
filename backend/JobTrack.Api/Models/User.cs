using System.ComponentModel.DataAnnotations;

namespace JobTrack.Api.Models;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    public string? ResumeText { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<JobApplication> JobApplications { get; set; } = new();
}