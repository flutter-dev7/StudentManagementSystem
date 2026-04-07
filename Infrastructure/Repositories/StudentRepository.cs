using System;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Student>> GetAllStudentsAsync()
    {
        return await _context.Students.ToListAsync();
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        return await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
    }
    public async Task CreateStudentAsync(Student request)
    {
        await _context.Students.AddAsync(request);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateStudentAsync(Student request)
    {
        _context.Update(request);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteStudentAsync(Student request)
    {
        _context.Remove(request);
        await _context.SaveChangesAsync();
    }
}
