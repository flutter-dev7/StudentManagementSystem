using System;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly AppDbContext _context;

    public EnrollmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Enrollment>> GetAllEnrollmentsAsync()
    {
        return await _context.Enrollments
        .Include(e => e.Course)
        .Include(e => e.Student)
        .ToListAsync();
    }

    public async Task<Enrollment?> GetByStudentAndCourseAsync(int studentId, int courseId)
    {
        return await _context.Enrollments
        .Include(e => e.Course)
        .Include(e => e.Student)
        .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);
    }

    public async Task<Enrollment?> GetEnrollmentByIdAsync(int id)
    {
        return await _context.Enrollments
        .Include(e => e.Course)
        .Include(e => e.Student)
        .FirstOrDefaultAsync(e => e.Id == id);
    }
    public async Task CreateEnrollmentAsync(Enrollment request)
    {
        await _context.Enrollments.AddAsync(request);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateEnrollmentAsync(Enrollment request)
    {
        _context.Enrollments.Update(request);
        await _context.SaveChangesAsync();
    }

     public async Task DeleteEnrollmentAsync(Enrollment request)
    {
        _context.Enrollments.Remove(request);
        await _context.SaveChangesAsync();
    }
}
