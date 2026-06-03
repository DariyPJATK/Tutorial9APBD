using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Services;

public interface ICourseService
{
    Task<IReadOnlyList<CourseDto>> GetCoursesAsync(bool activeOnly, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AssignmentDto>> GetAssignmentsAsync(int courseId, bool publishedOnly, CancellationToken cancellationToken = default);
}
