namespace JobTrack.Api.Dtos;

public record DashboardResponse(
    int Total,
    Dictionary<string, int> ByStatus,        // e.g. { "Applied": 5, "Interview": 2, ... }
    int AppliedLast7Days,
    int AppliedLast30Days,
    double ResponseRate,                      // % of sent applications that reached Interview or Offer             // null if no job has been matched yet
    double? AverageMatchScore,                  // null if no job has been matched yet
    IReadOnlyList<JobApplicationResponse> Recent);
