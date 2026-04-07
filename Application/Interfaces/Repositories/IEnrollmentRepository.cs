using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IEnrollmentRepository
{
    Task<List<Enrollment>> GetAllEnrollmentsAsync();
    Task<Enrollment?> GetEnrollmentByIdAsync(int id);
    Task<Enrollment?> GetByStudentAndCourseAsync(int studentId, int courseId);
    Task CreateEnrollmentAsync(Enrollment request);
    Task UpdateEnrollmentAsync(Enrollment request);
    Task DeleteEnrollmentAsync(Enrollment request);
}
