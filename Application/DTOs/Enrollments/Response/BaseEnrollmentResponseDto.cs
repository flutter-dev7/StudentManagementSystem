using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Enrollments.Response;

public class BaseEnrollmentResponseDto
{
    [Key]
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrolledAt { get; set; }
}
