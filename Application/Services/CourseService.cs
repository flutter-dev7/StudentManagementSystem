using System;
using Application.Common;
using Application.DTOs.Courses.Request;
using Application.DTOs.Courses.Response;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services;

public class CourseService : ICourseService
{
    private readonly IUnitOfWork _unitOfWork;

    public CourseService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<GetCourseDto>>> GetAllCoursesAsync()
    {
        var courses = await _unitOfWork.Courses.GetAllCoursesAsync();

        var dto = courses.Select(c => new GetCourseDto
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            Duration = c.Duration
        }).ToList();

        return Result<List<GetCourseDto>>.Ok(dto);
    }

    public async Task<Result<GetCourseDto?>> GetCourseByIdAsync(int id)
    {
        var course = await _unitOfWork.Courses.GetCourseByIdAsync(id);

        if (course == null)
            return Result<GetCourseDto?>.Fail($"Course with Id = {id} not found", Domain.Enums.ErrorType.NotFound);

        return Result<GetCourseDto?>.Ok(new GetCourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            Duration = course.Duration
        });
    }

    public async Task<Result<CreateCourseResponseDto>> CreateCourseAsync(CreateCourseDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return Result<CreateCourseResponseDto>.Fail("Title cannot be empty", Domain.Enums.ErrorType.Validation);

        if (request.Duration < 1)
            return Result<CreateCourseResponseDto>.Fail("Duration must be greater than 0", Domain.Enums.ErrorType.Validation);
        try
        {
            var course = new Course
            {
                Title = request.Title,
                Description = request.Description,
                Duration = request.Duration
            };

            await _unitOfWork.Courses.CreateCourseAsync(course);

            return Result<CreateCourseResponseDto>.Ok(new CreateCourseResponseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Duration = course.Duration
            });
        }
        catch (System.Exception ex)
        {
            return Result<CreateCourseResponseDto>.Fail($"Error: {ex.Message}", Domain.Enums.ErrorType.Unknown);
        }
    }

    public async Task<Result<UpdateCourseResponseDto>> UpdateCourseAsync(int id, UpdateCourseDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return Result<UpdateCourseResponseDto>.Fail("Title cannot be empty", Domain.Enums.ErrorType.Validation);

        if (request.Duration < 1)
            return Result<UpdateCourseResponseDto>.Fail("Duration must be more 1", Domain.Enums.ErrorType.Validation);
        try
        {
            var course = await _unitOfWork.Courses.GetCourseByIdAsync(id);

            if (course == null)
                return Result<UpdateCourseResponseDto>.Fail($"Course with Id = {id} not found for update", Domain.Enums.ErrorType.NotFound);

            course.Title = request.Title;
            course.Description = request.Description;
            course.Duration = request.Duration;

            await _unitOfWork.Courses.UpdateCourseAsync(course);

            return Result<UpdateCourseResponseDto>.Ok(new UpdateCourseResponseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Duration = course.Duration
            });
        }
        catch (System.Exception ex)
        {
            return Result<UpdateCourseResponseDto>.Fail($"Error: {ex.Message}", Domain.Enums.ErrorType.Unknown);
        }
    }

    public async Task<Result<DeleteCourseResponseDto>> DeleteCourseAsync(int id)
    {
        try
        {
            var course = await _unitOfWork.Courses.GetCourseByIdAsync(id);

            if (course == null)
                return Result<DeleteCourseResponseDto>.Fail($"Course with Id = {id} not found for delete", Domain.Enums.ErrorType.NotFound);

            await _unitOfWork.Courses.DeleteCourseAsync(course);

            return Result<DeleteCourseResponseDto>.Ok(new DeleteCourseResponseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Duration = course.Duration
            });

        }
        catch (System.Exception ex)
        {
            return Result<DeleteCourseResponseDto>.Fail($"Error: {ex.Message}", Domain.Enums.ErrorType.Unknown);
        }
    }
}
