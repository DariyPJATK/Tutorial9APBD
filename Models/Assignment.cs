namespace UniversityTasksDbFirstApi.Models;

public partial class Assignment
{
    public int AssignmentId { get; set; }

    public int CourseId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime DueDate { get; set; }

    public int MaxPoints { get; set; }

    public bool IsPublished { get; set; }

    public Course Course { get; set; } = null!;

    public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
}
