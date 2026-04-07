using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Student
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(5, 100)]
    public int Age { get; set; }

    // Navigation properties
    public List<Enrollment> Enrollments { get; set; } = null!;
}
