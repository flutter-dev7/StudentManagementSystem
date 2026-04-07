using System;
using Application.DTOs.Enrollments.Request;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace WebApi.Controllers;

[ApiController]
[Route("api/enrollments")]
public class EnrollmentController : BaseController
{
    private readonly IEnrollmentService _service;

    public EnrollmentController(IEnrollmentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var enrollments = await _service.GetAllEnrollmentsAsync();

        return !enrollments.IsSuccess ? HandleError(enrollments) : Ok(enrollments);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var enrollment = await _service.GetEnrollmentByIdAsync(id);

        return !enrollment.IsSuccess ? HandleError(enrollment) : Ok(enrollment);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateEnrollmentDto request)
    {
        var res = await _service.CreateEnrollmentAsync(request);

        return !res.IsSuccess ? HandleError(res) : Created("", res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateEnrollmentDto request)
    {
        var res = await _service.UpdateEnrollmentAsync(id, request);

        return !res.IsSuccess ? HandleError(res) : Ok(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var res = await _service.DeleteEnrollmentAsync(id);

        return !res.IsSuccess ? HandleError(res) : Ok(res);
    }
}
