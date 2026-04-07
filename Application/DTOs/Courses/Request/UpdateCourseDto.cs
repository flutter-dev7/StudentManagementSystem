using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Courses.Request;

public class UpdateCourseDto
{
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
    public int Duration { get; set; }
}
