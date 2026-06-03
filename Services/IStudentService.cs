using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Services;

public interface IStudentService
{
    Task<StudentDashboardDto> GetDashboardAsync(int studentId, CancellationToken cancellationToken = default);
}
