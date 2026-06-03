namespace UniversityTasksDbFirstApi.DTOs;

public sealed class SubmissionDto
{
    public int SubmissionId { get; set; }
    public SubmissionStudentDto Student { get; set; } = new();
    public SubmissionAssignmentDto Assignment { get; set; } = new();
    public string RepositoryUrl { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int? Score { get; set; }
    public string? Feedback { get; set; }
}
