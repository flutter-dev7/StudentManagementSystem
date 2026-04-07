using System;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Infrastructure.Data;

namespace Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IStudentRepository Students { get; } = null!;

    public ICourseRepository Courses { get; } = null!;

    public IEnrollmentRepository Enrollments {get; } = null!;

    public UnitOfWork(AppDbContext context, IStudentRepository studentRepository, ICourseRepository courseRepository, IEnrollmentRepository enrollmentRepository)
    {
        _context = context;
        Students = studentRepository;
        Courses = courseRepository;
        Enrollments = enrollmentRepository;
    }

    public async Task<int> CommitAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
