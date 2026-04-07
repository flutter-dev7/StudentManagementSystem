using System;
using Application.Common;
using Application.DTOs.Enrollments.Request;
using Application.DTOs.Enrollments.Response;

namespace Application.Interfaces.Services;

public interface IEnrollmentService
{
    Task<Result<List<GetEnrollmentDto>>> GetAllEnrollmentsAsync();
    Task<Result<GetEnrollmentDto?>> GetEnrollmentByIdAsync(int id);
    Task<Result<CreateEnrollmentResponseDto>> CreateEnrollmentAsync(CreateEnrollmentDto request);
    Task<Result<UpdateEnrollmentResponseDto>> UpdateEnrollmentAsync(int id, UpdateEnrollmentDto request);
    Task<Result<DeleteEnrollmentResponseDto>> DeleteEnrollmentAsync(int id);
}
