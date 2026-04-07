using System;
using Application.Common;
using Application.DTOs.Courses.Request;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/courses")]
public class CourseController : BaseController
{
    private readonly ICourseService _service;

    public CourseController(ICourseService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var courses = await _service.GetAllCoursesAsync();

        return !courses.IsSuccess ? HandleError(courses) : Ok(courses);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var student = await _service.GetCourseByIdAsync(id);

        return !student.IsSuccess ? HandleError(student) : Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateCourseDto request)
    {
        var res = await _service.CreateCourseAsync(request);

        return !res.IsSuccess ? HandleError(res) : Created("", res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateCourseDto request)
    {
        var res = await _service.UpdateCourseAsync(id, request);

        return !res.IsSuccess ? HandleError(res) : Ok(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _service.DeleteCourseAsync(id);

        return !res.IsSuccess ? HandleError(res) : Ok(res);
    }
}
