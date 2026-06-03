namespace UniversityTasksDbFirstApi.DTOs;

public sealed class SubmissionStudentDto
{
    public int StudentId { get; set; }
    public string IndexNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}
