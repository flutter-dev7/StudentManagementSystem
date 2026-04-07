using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Course
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
    public int Duration { get; set; }

    // Navigation properties
    public List<Enrollment> Enrollments { get; set; } = null!;
}
