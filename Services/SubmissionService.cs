using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.Domain;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Exceptions;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Services;

public sealed class SubmissionService : ISubmissionService
{
    private readonly UniversityTasksDbContext _context;

    public SubmissionService(UniversityTasksDbContext context)
    {
        _context = context;
    }

    public async Task<SubmissionDto> GetByIdAsync(int submissionId, CancellationToken cancellationToken = default)
    {
        var submission = await _context.Submissions
            .AsNoTracking()
            .Where(submission => submission.SubmissionId == submissionId)
            .Select(submission => new SubmissionDto
            {
                SubmissionId = submission.SubmissionId,
                Student = new SubmissionStudentDto
                {
                    StudentId = submission.StudentId,
                    IndexNumber = submission.Student.IndexNumber,
                    FullName = submission.Student.FirstName + " " + submission.Student.LastName
                },
                Assignment = new SubmissionAssignmentDto
                {
                    AssignmentId = submission.AssignmentId,
                    Title = submission.Assignment.Title,
                    DueDate = submission.Assignment.DueDate,
                    MaxPoints = submission.Assignment.MaxPoints,
                    IsPublished = submission.Assignment.IsPublished,
                    CourseCode = submission.Assignment.Course.Code,
                    CourseName = submission.Assignment.Course.Name
                },
                RepositoryUrl = submission.RepositoryUrl,
                Status = submission.Status,
                Score = submission.Score,
                Feedback = submission.Feedback
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (submission is null)
        {
            throw new NotFoundApiException($"Submission with id {submissionId} was not found.");
        }

        return submission;
    }

    public async Task<SubmissionDto> CreateAsync(CreateSubmissionDto dto, CancellationToken cancellationToken = default)
    {
        if (dto is null)
        {
            throw new BadRequestApiException("Request body is required.");
        }

        if (string.IsNullOrWhiteSpace(dto.RepositoryUrl))
        {
            throw new BadRequestApiException("RepositoryUrl cannot be blank.");
        }

        if (!dto.RepositoryUrl.Trim().StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            throw new BadRequestApiException("RepositoryUrl must start with https://.");
        }

        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(student => student.StudentId == dto.StudentId, cancellationToken);

        if (student is null)
        {
            throw new NotFoundApiException($"Student with id {dto.StudentId} was not found.");
        }

        if (!student.IsActive)
        {
            throw new BadRequestApiException("The student must be active.");
        }

        var assignment = await _context.Assignments
            .AsNoTracking()
            .Include(assignment => assignment.Course)
            .FirstOrDefaultAsync(assignment => assignment.AssignmentId == dto.AssignmentId, cancellationToken);

        if (assignment is null)
        {
            throw new NotFoundApiException($"Assignment with id {dto.AssignmentId} was not found.");
        }

        if (!assignment.IsPublished)
        {
            throw new BadRequestApiException("The assignment must be published.");
        }

        var hasAllowedEnrollment = await _context.Enrollments
            .AsNoTracking()
            .AnyAsync(enrollment =>
                enrollment.StudentId == student.StudentId &&
                enrollment.CourseId == assignment.CourseId &&
                (enrollment.Status == EnrollmentStatuses.Active || enrollment.Status == EnrollmentStatuses.Completed),
                cancellationToken);

        if (!hasAllowedEnrollment)
        {
            throw new BadRequestApiException("The student must be enrolled in the course with Active or Completed status.");
        }

        var duplicateExists = await _context.Submissions
            .AsNoTracking()
            .AnyAsync(submission =>
                submission.StudentId == student.StudentId &&
                submission.AssignmentId == assignment.AssignmentId,
                cancellationToken);

        if (duplicateExists)
        {
            throw new ConflictApiException("The same student cannot submit the same assignment twice.");
        }

        var now = DateTime.Now;
        var status = assignment.IsOverdue(now) ? SubmissionStatuses.Late : SubmissionStatuses.Submitted;

        var submission = new Submission
        {
            AssignmentId = assignment.AssignmentId,
            StudentId = student.StudentId,
            RepositoryUrl = dto.RepositoryUrl.Trim(),
            SubmittedAt = now,
            Score = null,
            Feedback = null,
            Status = status
        };

        _context.Submissions.Add(submission);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(submission.SubmissionId, cancellationToken);
    }

    public async Task<SubmissionDto> GradeAsync(int submissionId, GradeSubmissionDto dto, CancellationToken cancellationToken = default)
    {
        var submission = await _context.Submissions
            .Include(submission => submission.Student)
            .Include(submission => submission.Assignment)
                .ThenInclude(assignment => assignment.Course)
            .FirstOrDefaultAsync(submission => submission.SubmissionId == submissionId, cancellationToken);

        if (submission is null)
        {
            throw new NotFoundApiException($"Submission with id {submissionId} was not found.");
        }

        if (dto.Score < 0)
        {
            throw new BadRequestApiException("The score cannot be lower than 0.");
        }

        if (dto.Score > submission.Assignment.MaxPoints)
        {
            throw new BadRequestApiException("The score cannot be higher than the assignment's MaxPoints.");
        }

        submission.Score = dto.Score;
        submission.Feedback = dto.Feedback;
        submission.Status = SubmissionStatuses.Graded;

        await _context.SaveChangesAsync(cancellationToken);

        return new SubmissionDto
        {
            SubmissionId = submission.SubmissionId,
            Student = new SubmissionStudentDto
            {
                StudentId = submission.StudentId,
                IndexNumber = submission.Student.IndexNumber,
                FullName = submission.Student.FullName
            },
            Assignment = new SubmissionAssignmentDto
            {
                AssignmentId = submission.AssignmentId,
                Title = submission.Assignment.Title,
                DueDate = submission.Assignment.DueDate,
                MaxPoints = submission.Assignment.MaxPoints,
                IsPublished = submission.Assignment.IsPublished,
                CourseCode = submission.Assignment.Course.Code,
                CourseName = submission.Assignment.Course.Name
            },
            RepositoryUrl = submission.RepositoryUrl,
            Status = submission.Status,
            Score = submission.Score,
            Feedback = submission.Feedback
        };
    }

    public async Task DeleteAsync(int submissionId, CancellationToken cancellationToken = default)
    {
        var submission = await _context.Submissions
            .FirstOrDefaultAsync(submission => submission.SubmissionId == submissionId, cancellationToken);

        if (submission is null)
        {
            throw new NotFoundApiException($"Submission with id {submissionId} was not found.");
        }

        if (submission.Status == SubmissionStatuses.Graded)
        {
            throw new BadRequestApiException("A graded submission cannot be deleted.");
        }

        _context.Submissions.Remove(submission);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
