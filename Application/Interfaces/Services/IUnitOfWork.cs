using System;
using Application.Interfaces.Repositories;

namespace Application.Interfaces.Services;

public interface IUnitOfWork
{
    IStudentRepository Students { get; }
    ICourseRepository Courses { get; }
    IEnrollmentRepository Enrollments { get; }

    Task<int> CommitAsync();
}
