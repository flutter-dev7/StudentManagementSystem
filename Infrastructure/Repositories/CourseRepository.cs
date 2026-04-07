using System;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly AppDbContext _context;

    public CourseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Course>> GetAllCoursesAsync()
    {
        return await _context.Courses.ToListAsync();
    }

    public async Task<Course?> GetCourseByIdAsync(int id)
    {
        return await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task CreateCourseAsync(Course request)
    {
        await _context.Courses.AddAsync(request);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCourseAsync(Course request)
    {
        _context.Courses.Update(request);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCourseAsync(Course request)
    {
        _context.Remove(request);
        await _context.SaveChangesAsync();
    }
}
