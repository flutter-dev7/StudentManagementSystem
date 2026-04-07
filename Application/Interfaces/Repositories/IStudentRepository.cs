using System;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IStudentRepository
{
    Task<List<Student>> GetAllStudentsAsync();
    Task<Student?> GetStudentByIdAsync(int id);
    Task CreateStudentAsync(Student request);
    Task UpdateStudentAsync(Student request);
    Task DeleteStudentAsync(Student request);
}
