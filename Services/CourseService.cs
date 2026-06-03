using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Exceptions;

namespace UniversityTasksDbFirstApi.Services;

public sealed class CourseService : ICourseService
{
    private readonly UniversityTasksDbContext _context;

    public CourseService(UniversityTasksDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CourseDto>> GetCoursesAsync(bool activeOnly, CancellationToken cancellationToken = default)
    {
        var query = _context.Courses.AsNoTracking();

        if (activeOnly)
        {
            query = query.Where(course => course.IsActive);
        }

        return await query
            .OrderBy(course => course.Code)
            .Select(course => new CourseDto
            {
                CourseId = course.CourseId,
                Code = course.Code,
                Name = course.Name,
                Credits = course.Credits,
                AssignmentCount = course.Assignments.Count()
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AssignmentDto>> GetAssignmentsAsync(int courseId, bool publishedOnly, CancellationToken cancellationToken = default)
    {
        var courseExists = await _context.Courses.AsNoTracking()
            .AnyAsync(course => course.CourseId == courseId, cancellationToken);

        if (!courseExists)
        {
            throw new NotFoundApiException($"Course with id {courseId} was not found.");
        }

        var query = _context.Assignments.AsNoTracking()
            .Where(assignment => assignment.CourseId == courseId);

        if (publishedOnly)
        {
            query = query.Where(assignment => assignment.IsPublished);
        }

        return await query
            .OrderBy(assignment => assignment.DueDate)
            .ThenBy(assignment => assignment.Title)
            .Select(assignment => new AssignmentDto
            {
                AssignmentId = assignment.AssignmentId,
                Title = assignment.Title,
                DueDate = assignment.DueDate,
                MaxPoints = assignment.MaxPoints,
                IsPublished = assignment.IsPublished,
                SubmissionCount = assignment.Submissions.Count()
            })
            .ToListAsync(cancellationToken);
    }
}
