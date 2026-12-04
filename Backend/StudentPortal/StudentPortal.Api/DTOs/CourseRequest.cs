using System.ComponentModel.DataAnnotations;

namespace StudentPortal.Api.DTOs;

public class CourseRequest
{
    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(1, 10)]
    public int Credits { get; set; }
}
