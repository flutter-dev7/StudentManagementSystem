using System;
using Application.Common;
using Application.DTOs.Courses.Request;
using Application.DTOs.Courses.Response;

namespace Application.Interfaces.Services;

public interface ICourseService
{
    Task<Result<List<GetCourseDto>>> GetAllCoursesAsync();
    Task<Result<GetCourseDto?>> GetCourseByIdAsync(int id);
    Task<Result<CreateCourseResponseDto>> CreateCourseAsync(CreateCourseDto request);
    Task<Result<UpdateCourseResponseDto>> UpdateCourseAsync(int id, UpdateCourseDto request);
    Task<Result<DeleteCourseResponseDto>> DeleteCourseAsync(int id);
}
