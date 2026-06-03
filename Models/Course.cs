namespace UniversityTasksDbFirstApi.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int Credits { get; set; }

    public bool IsActive { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
}
