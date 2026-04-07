using System;
using Application.Common;
using Application.DTOs.Enrollments.Request;
using Application.DTOs.Enrollments.Response;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly IUnitOfWork _unitOfWork;

    public EnrollmentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<GetEnrollmentDto>>> GetAllEnrollmentsAsync()
    {
        var enrollments = await _unitOfWork.Enrollments.GetAllEnrollmentsAsync();

        var dto = enrollments.Select(e => new GetEnrollmentDto
        {
            Id = e.Id,
            StudentId = e.StudentId,
            StudentName = e.Student.Name,
            CourseId = e.CourseId,
            CourseTitle = e.Course.Title,
            EnrolledAt = e.EnrolledAt
        }).ToList();

        return Result<List<GetEnrollmentDto>>.Ok(dto);
    }

    public async Task<Result<GetEnrollmentDto?>> GetEnrollmentByIdAsync(int id)
    {
        var enrollment = await _unitOfWork.Enrollments.GetEnrollmentByIdAsync(id);

        if (enrollment == null)
            return Result<GetEnrollmentDto?>.Fail($"Enrollment with Id = {id} not found", ErrorType.NotFound);

        return Result<GetEnrollmentDto?>.Ok(new GetEnrollmentDto
        {
            Id = enrollment.Id,
            StudentId = enrollment.StudentId,
            StudentName = enrollment.Student.Name,
            CourseId = enrollment.CourseId,
            CourseTitle = enrollment.Course.Title,
            EnrolledAt = enrollment.EnrolledAt
        });
    }

    public async Task<Result<CreateEnrollmentResponseDto>> CreateEnrollmentAsync(CreateEnrollmentDto request)
    {
        var student = await _unitOfWork.Students.GetStudentByIdAsync(request.StudentId);
        if (student == null)
            return Result<CreateEnrollmentResponseDto>.Fail($"Student with Id = {request.StudentId} not found", ErrorType.NotFound);

        var course = await _unitOfWork.Courses.GetCourseByIdAsync(request.CourseId);
        if (course == null)
            return Result<CreateEnrollmentResponseDto>.Fail($"Course with Id = {request.CourseId} not found", ErrorType.NotFound);

        var existing = await _unitOfWork.Enrollments.GetByStudentAndCourseAsync(request.StudentId, request.CourseId);

        if (existing != null)
            return Result<CreateEnrollmentResponseDto>.Fail("Student already enrolled in this course", ErrorType.Conflict);

        try
        {
            var enrollment = new Enrollment
            {
                StudentId = request.StudentId,
                CourseId = request.CourseId,
                EnrolledAt = DateTime.UtcNow
            };

            await _unitOfWork.Enrollments.CreateEnrollmentAsync(enrollment);

            return Result<CreateEnrollmentResponseDto>.Ok(new CreateEnrollmentResponseDto
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrolledAt = enrollment.EnrolledAt
            });
        }
        catch (System.Exception ex)
        {
            return Result<CreateEnrollmentResponseDto>.Fail($"Error: {ex.Message}", ErrorType.Unknown);
        }
    }

    public async Task<Result<UpdateEnrollmentResponseDto>> UpdateEnrollmentAsync(int id, UpdateEnrollmentDto request)
    {
        var student = await _unitOfWork.Students.GetStudentByIdAsync(request.StudentId);
        if (student == null)
            return Result<UpdateEnrollmentResponseDto>.Fail($"Student with Id = {request.StudentId} not found", ErrorType.NotFound);

        var course = await _unitOfWork.Courses.GetCourseByIdAsync(request.CourseId);
        if (course == null)
            return Result<UpdateEnrollmentResponseDto>.Fail($"Course with Id = {request.CourseId} not found", ErrorType.NotFound);

        var existing = await _unitOfWork.Enrollments.GetByStudentAndCourseAsync(request.StudentId, request.CourseId);

        if (existing != null && existing.Id != id)
            return Result<UpdateEnrollmentResponseDto>.Fail("Student already enrolled in this course", ErrorType.Conflict);

        try
        {
            var enrollment = await _unitOfWork.Enrollments.GetEnrollmentByIdAsync(id);

            if (enrollment == null)
                return Result<UpdateEnrollmentResponseDto>.Fail($"Enrollment with Id = {id} not found for update", ErrorType.NotFound);

            enrollment.StudentId = request.StudentId;
            enrollment.CourseId = request.CourseId;

            await _unitOfWork.Enrollments.UpdateEnrollmentAsync(enrollment);

            return Result<UpdateEnrollmentResponseDto>.Ok(new UpdateEnrollmentResponseDto
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrolledAt = enrollment.EnrolledAt
            });
        }
        catch (System.Exception ex)
        {
            return Result<UpdateEnrollmentResponseDto>.Fail($"Error: {ex.Message}", ErrorType.Unknown);
        }
    }

    public async Task<Result<DeleteEnrollmentResponseDto>> DeleteEnrollmentAsync(int id)
    {
        try
        {
            var enrollment = await _unitOfWork.Enrollments.GetEnrollmentByIdAsync(id);

            if (enrollment == null)
                return Result<DeleteEnrollmentResponseDto>.Fail($"Enrollment with Id = {id} not found for delete", ErrorType.NotFound);

            await _unitOfWork.Enrollments.DeleteEnrollmentAsync(enrollment);

            return Result<DeleteEnrollmentResponseDto>.Ok(new DeleteEnrollmentResponseDto
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrolledAt = enrollment.EnrolledAt
            });
        }
        catch (System.Exception ex)
        {
            return Result<DeleteEnrollmentResponseDto>.Fail($"Error: {ex.Message}", ErrorType.Unknown);
        }
    }
}
