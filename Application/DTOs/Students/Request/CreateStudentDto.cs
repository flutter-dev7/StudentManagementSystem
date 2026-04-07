using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Students.Request;

public class CreateStudentDto
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(5, 100)]
    public int Age { get; set; }
}
