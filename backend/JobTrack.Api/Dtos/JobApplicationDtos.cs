using System.ComponentModel.DataAnnotations;
using JobTrack.Api.Models;

namespace JobTrack.Api.Dtos;

public class JobAppliccationRequest
{
    [Required, MaxLength(200)]
    public string Company { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Role { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Location { get; set; }

    [MaxLength(200)]
    public string? JobUrl { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;

    public DateOnly? AppliedOn { get; set; }

    [MaxLength(200)]
    public string? Notes { get; set; }
}

// what API sends back to the client
public record JobApplicationResponse
(
    int Id,
    string Company,
    string Role,
    string? Location,
    string? JobUrl,
    ApplicationStatus Status,
    DateOnly? AppliedOn,
    string? Notes,
    DateTime CreatedAt
);
// Converts a database entity to a response DTO
public static class JobApplicationMappings
{
    public static JobApplicationResponse ToResponse(this JobApplication job) =>
        new(job.Id, job.Company, job.Role, job.Location, job.JobUrl, 
        job.Status, job.AppliedOn, job.Notes, job.CreatedAt);
}