using Microsoft.AspNetCore.Mvc;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Services;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/submissions")]
public sealed class SubmissionsController : ControllerBase
{
    private readonly ISubmissionService _submissionService;

    public SubmissionsController(ISubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    [HttpGet("{idSubmission:int}")]
    public async Task<ActionResult<SubmissionDto>> GetById([FromRoute] int idSubmission, CancellationToken cancellationToken = default)
    {
        var submission = await _submissionService.GetByIdAsync(idSubmission, cancellationToken);
        return Ok(submission);
    }

    [HttpPost]
    public async Task<ActionResult<SubmissionDto>> Create([FromBody] CreateSubmissionDto dto, CancellationToken cancellationToken = default)
    {
        var submission = await _submissionService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { idSubmission = submission.SubmissionId }, submission);
    }

    [HttpPut("{idSubmission:int}/grade")]
    public async Task<ActionResult<SubmissionDto>> Grade([FromRoute] int idSubmission, [FromBody] GradeSubmissionDto dto, CancellationToken cancellationToken = default)
    {
        var submission = await _submissionService.GradeAsync(idSubmission, dto, cancellationToken);
        return Ok(submission);
    }

    [HttpDelete("{idSubmission:int}")]
    public async Task<IActionResult> Delete([FromRoute] int idSubmission, CancellationToken cancellationToken = default)
    {
        await _submissionService.DeleteAsync(idSubmission, cancellationToken);
        return NoContent();
    }
}
