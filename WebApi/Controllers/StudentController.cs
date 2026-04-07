using System;
using Application.Common;
using Application.DTOs.Students.Request;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/students")]
public class StudentController : BaseController
{
    private readonly IStudentService _service;

    public StudentController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var students = await _service.GetAllStudentsAsync();

        return !students.IsSuccess ? HandleError(students) : Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var student = await _service.GetStudentByIdAsync(id);

        return !student.IsSuccess ? HandleError(student) : Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateStudentDto request)
    {
        var res = await _service.CreateStudentAsync(request);

        return !res.IsSuccess ? HandleError(res) : Created("", res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateStudentDto request)
    {
        var res = await _service.UpdateStudentAsync(id, request);

        return !res.IsSuccess ? HandleError(res) : Ok(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _service.DeleteStudentAsync(id);

        return !res.IsSuccess ? HandleError(res) : Ok(res);
    }
}
