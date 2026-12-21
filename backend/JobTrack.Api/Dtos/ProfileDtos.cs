using System.ComponentModel.DataAnnotations;

namespace JobTrack.Api.Dtos;

public record ProfileResponse(string FullName, string Email, string? ResumeText, DateTime CreatedAt);

public class UpdateProfileRequest
{
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    // Plain text of the resume (copy it from Word and paste it in)
    [MaxLength(30000)]
    public string? ResumeText { get; set; }
}
