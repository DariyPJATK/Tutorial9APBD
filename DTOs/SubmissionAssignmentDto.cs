namespace UniversityTasksDbFirstApi.DTOs;

public sealed class SubmissionAssignmentDto
{
    public int AssignmentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public int MaxPoints { get; set; }
    public bool IsPublished { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
}
