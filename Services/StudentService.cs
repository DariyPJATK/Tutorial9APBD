using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Exceptions;

namespace UniversityTasksDbFirstApi.Services;

public sealed class StudentService : IStudentService
{
    private readonly UniversityTasksDbContext _context;

    public StudentService(UniversityTasksDbContext context)
    {
        _context = context;
    }

    public async Task<StudentDashboardDto> GetDashboardAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var student = await _context.Students
            .AsNoTracking()
            .AsSplitQuery()
            .Include(student => student.Enrollments)
                .ThenInclude(enrollment => enrollment.Course)
            .Include(student => student.Submissions)
                .ThenInclude(submission => submission.Assignment)
                    .ThenInclude(assignment => assignment.Course)
            .FirstOrDefaultAsync(student => student.StudentId == studentId, cancellationToken);

        if (student is null)
        {
            throw new NotFoundApiException($"Student with id {studentId} was not found.");
        }

        return new StudentDashboardDto
        {
            StudentId = student.StudentId,
            IndexNumber = student.IndexNumber,
            FullName = student.FullName,
            IsActive = student.IsActive,
            Enrollments = student.Enrollments
                .OrderBy(enrollment => enrollment.Course.Code)
                .Select(enrollment => new StudentEnrollmentDto
                {
                    EnrollmentId = enrollment.EnrollmentId,
                    CourseId = enrollment.CourseId,
                    CourseCode = enrollment.Course.Code,
                    CourseName = enrollment.Course.Name,
                    EnrolledAt = enrollment.EnrolledAt,
                    Status = enrollment.Status
                })
                .ToList(),
            Submissions = student.Submissions
                .OrderByDescending(submission => submission.SubmittedAt)
                .Select(submission => new StudentDashboardSubmissionDto
                {
                    SubmissionId = submission.SubmissionId,
                    AssignmentId = submission.AssignmentId,
                    AssignmentTitle = submission.Assignment.Title,
                    CourseCode = submission.Assignment.Course.Code,
                    CourseName = submission.Assignment.Course.Name,
                    SubmittedAt = submission.SubmittedAt,
                    RepositoryUrl = submission.RepositoryUrl,
                    Status = submission.Status,
                    Score = submission.Score,
                    Feedback = submission.Feedback
                })
                .ToList()
        };
    }
}
