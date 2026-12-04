using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentPortal.Api.Data;
using StudentPortal.Api.DTOs;
using StudentPortal.Api.Models;

namespace StudentPortal.Api.Controllers;

/// <summary>Students and Teachers can read. Only Teachers can create, update and delete.</summary>
[ApiController]
[Route("api/courses")]
[Authorize]
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _courses;

    public CoursesController(ICourseRepository courses)
    {
        _courses = courses;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            return Ok(await _courses.GetAllAsync());
        }
        catch (SqlException)
        {
            return ServerError();
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var course = await _courses.GetByIdAsync(id);
            return course is null ? NotFound(new { message = "Course not found." }) : Ok(course);
        }
        catch (SqlException)
        {
            return ServerError();
        }
    }

    [HttpPost]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<IActionResult> Create([FromBody] CourseRequest? request)
    {
        var error = Validate(request);
        if (error is not null)
            return BadRequest(new { message = error });

        try
        {
            int? teacherId = int.TryParse(User.FindFirst("sub")?.Value, out var parsed) ? parsed : null;
            var course = new Course
            {
                Title = request!.Title.Trim(),
                Description = request.Description?.Trim(),
                Credits = request.Credits,
                CreatedBy = teacherId
            };
            course.CourseId = await _courses.CreateAsync(course);

            return CreatedAtAction(nameof(GetById), new { id = course.CourseId }, course);
        }
        catch (SqlException)
        {
            return ServerError();
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<IActionResult> Update(int id, [FromBody] CourseRequest? request)
    {
        var error = Validate(request);
        if (error is not null)
            return BadRequest(new { message = error });

        try
        {
            var updated = await _courses.UpdateAsync(new Course
            {
                CourseId = id,
                Title = request!.Title.Trim(),
                Description = request.Description?.Trim(),
                Credits = request.Credits
            });
            return updated ? Ok(new { message = "Course updated." }) : NotFound(new { message = "Course not found." });
        }
        catch (SqlException)
        {
            return ServerError();
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _courses.DeleteAsync(id);
            return deleted ? NoContent() : NotFound(new { message = "Course not found." });
        }
        catch (SqlException)
        {
            return ServerError();
        }
    }

    private static string? Validate(CourseRequest? request)
    {
        if (request is null) return "Request body is required.";
        if (string.IsNullOrWhiteSpace(request.Title)) return "Title is required.";
        if (request.Credits < 1 || request.Credits > 10) return "Credits must be between 1 and 10.";
        return null;
    }

    private ObjectResult ServerError() =>
        StatusCode(StatusCodes.Status500InternalServerError, new { message = "A database error occurred." });
}
