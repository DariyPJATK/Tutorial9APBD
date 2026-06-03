using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Services;

public interface ISubmissionService
{
    Task<SubmissionDto> GetByIdAsync(int submissionId, CancellationToken cancellationToken = default);
    Task<SubmissionDto> CreateAsync(CreateSubmissionDto dto, CancellationToken cancellationToken = default);
    Task<SubmissionDto> GradeAsync(int submissionId, GradeSubmissionDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int submissionId, CancellationToken cancellationToken = default);
}
