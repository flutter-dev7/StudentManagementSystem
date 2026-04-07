using System;
using Application.Common;
using Application.DTOs.Students.Request;
using Application.DTOs.Students.Response;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services;

public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;

    public StudentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<GetStudentDto>>> GetAllStudentsAsync()
    {
        var students = await _unitOfWork.Students.GetAllStudentsAsync();

        var dto = students.Select(s => new GetStudentDto
        {
            Id = s.Id,
            Name = s.Name,
            Email = s.Email,
            Age = s.Age
        }).ToList();

        return Result<List<GetStudentDto>>.Ok(dto);
    }

    public async Task<Result<GetStudentDto?>> GetStudentByIdAsync(int id)
    {
        var student = await _unitOfWork.Students.GetStudentByIdAsync(id);

        if (student == null)
            return Result<GetStudentDto?>.Fail($"Student with Id = {id} not found", Domain.Enums.ErrorType.NotFound);

        return Result<GetStudentDto?>.Ok(new GetStudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            Age = student.Age
        });
    }

    public async Task<Result<CreateStudentResponseDto>> CreateStudentAsync(CreateStudentDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<CreateStudentResponseDto>.Fail("Name cannot be empty", Domain.Enums.ErrorType.Validation);

        if (!request.Email.Contains("@"))
            return Result<CreateStudentResponseDto>.Fail("Wrong email", Domain.Enums.ErrorType.Validation);

        if (request.Age < 5 && request.Age > 100)
            return Result<CreateStudentResponseDto>.Fail("Age must be betweeb 5 and 100", Domain.Enums.ErrorType.Validation);
        try
        {
            var student = new Student
            {
                Name = request.Name,
                Email = request.Email,
                Age = request.Age
            };

            await _unitOfWork.Students.CreateStudentAsync(student);

            return Result<CreateStudentResponseDto>.Ok(new CreateStudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age
            });
        }
        catch (System.Exception ex)
        {
            return Result<CreateStudentResponseDto>.Fail($"Error: {ex.Message}", Domain.Enums.ErrorType.Unknown);
        }
    }

    public async Task<Result<UpdateStudentResponseDto>> UpdateStudentAsync(int id, UpdateStudentDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<UpdateStudentResponseDto>.Fail("Name cannot be empty", Domain.Enums.ErrorType.Validation);

        if (!request.Email.Contains("@"))
            return Result<UpdateStudentResponseDto>.Fail("Wrong email", Domain.Enums.ErrorType.Validation);

        if (request.Age < 5 && request.Age > 100)
            return Result<UpdateStudentResponseDto>.Fail("Age must be betweeb 5 and 100", Domain.Enums.ErrorType.Validation);
        try
        {
            var student = await _unitOfWork.Students.GetStudentByIdAsync(id);

            if (student == null)
            {
                return Result<UpdateStudentResponseDto>.Fail($"Student with Id = {id} not found for update", Domain.Enums.ErrorType.NotFound);
            }

            student.Name = request.Name;
            student.Email = request.Email;
            student.Age = request.Age;

            await _unitOfWork.Students.UpdateStudentAsync(student);

            return Result<UpdateStudentResponseDto>.Ok(new UpdateStudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age
            });
        }
        catch (System.Exception ex)
        {
            return Result<UpdateStudentResponseDto>.Fail($"Error: {ex.Message}", Domain.Enums.ErrorType.Unknown);
        }
    }

    public async Task<Result<DeleteStudentResponseDto>> DeleteStudentAsync(int id)
    {
        try
        {
            var student = await _unitOfWork.Students.GetStudentByIdAsync(id);

            if (student == null)
            {
                return Result<DeleteStudentResponseDto>.Fail($"Student with Id = {id} not found for delete", Domain.Enums.ErrorType.NotFound);
            }

            await _unitOfWork.Students.DeleteStudentAsync(student);

            return Result<DeleteStudentResponseDto>.Ok(new DeleteStudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age
            });
        }
        catch (System.Exception ex)
        {
            return Result<DeleteStudentResponseDto>.Fail($"Error: {ex.Message}", Domain.Enums.ErrorType.Unknown);
        }
    }
}
