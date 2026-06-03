using System.ComponentModel.DataAnnotations;

namespace UniversityTasksDbFirstApi.DTOs;

public sealed class CreateSubmissionDto
{
    [Range(1, int.MaxValue, ErrorMessage = "AssignmentId must be greater than zero.")]
    public int AssignmentId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "StudentId must be greater than zero.")]
    public int StudentId { get; set; }

    [Required]
    [StringLength(300, MinimumLength = 1)]
    public string RepositoryUrl { get; set; } = string.Empty;
}
