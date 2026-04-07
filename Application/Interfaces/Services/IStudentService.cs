using System;
using Application.Common;
using Application.DTOs.Students.Request;
using Application.DTOs.Students.Response;

namespace Application.Interfaces.Services;

public interface IStudentService
{
    Task<Result<List<GetStudentDto>>> GetAllStudentsAsync();
    Task<Result<GetStudentDto?>> GetStudentByIdAsync(int id);
    Task<Result<CreateStudentResponseDto>> CreateStudentAsync(CreateStudentDto request);
    Task<Result<UpdateStudentResponseDto>> UpdateStudentAsync(int id, UpdateStudentDto request);
    Task<Result<DeleteStudentResponseDto>> DeleteStudentAsync(int id);
}
