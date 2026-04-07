using System;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICourseRepository
{
    Task<List<Course>> GetAllCoursesAsync();
    Task<Course?> GetCourseByIdAsync(int id);
    Task CreateCourseAsync(Course request);
    Task UpdateCourseAsync(Course request);
    Task DeleteCourseAsync(Course request);
    
}
