using System.ComponentModel.DataAnnotations;

namespace UniversityTasksDbFirstApi.DTOs;

public sealed class GradeSubmissionDto
{
    [Range(0, int.MaxValue, ErrorMessage = "Score cannot be lower than 0.")]
    public int Score { get; set; }

    [StringLength(1000)]
    public string? Feedback { get; set; }
}
