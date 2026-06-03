using Microsoft.AspNetCore.Mvc;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Services;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/courses")]
public sealed class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseDto>>> GetCourses([FromQuery] bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var courses = await _courseService.GetCoursesAsync(activeOnly, cancellationToken);
        return Ok(courses);
    }

    [HttpGet("{idCourse:int}/assignments")]
    public async Task<ActionResult<IReadOnlyList<AssignmentDto>>> GetAssignments([FromRoute] int idCourse, [FromQuery] bool publishedOnly = false, CancellationToken cancellationToken = default)
    {
        var assignments = await _courseService.GetAssignmentsAsync(idCourse, publishedOnly, cancellationToken);
        return Ok(assignments);
    }
}
