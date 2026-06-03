namespace UniversityTasksDbFirstApi.DTOs;

public sealed class StudentDashboardDto
{
    public int StudentId { get; set; }
    public string IndexNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<StudentEnrollmentDto> Enrollments { get; set; } = new();
    public List<StudentDashboardSubmissionDto> Submissions { get; set; } = new();
}
