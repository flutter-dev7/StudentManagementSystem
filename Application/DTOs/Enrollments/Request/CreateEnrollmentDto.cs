using System;

namespace Application.DTOs.Enrollments.Request;

public class CreateEnrollmentDto
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
}
