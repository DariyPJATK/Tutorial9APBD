namespace UniversityTasksDbFirstApi.DTOs;

public sealed class StudentEnrollmentDto
{
    public int EnrollmentId { get; set; }
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public DateOnly EnrolledAt { get; set; }
    public string Status { get; set; } = string.Empty;
}
