using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.API.Controllers;

/// <summary>Manages course resources.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _service;
    public CoursesController(ICourseService service) => _service = service;

    /// <summary>Get a paginated list of courses. Use expand=semester to include semester info.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<CourseResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCourses([FromQuery] CourseQueryRequest request)
        => Ok(ApiResponse<PagedResponse<CourseResponse>>.Ok(await _service.GetListAsync(request)));

    /// <summary>Get a course by ID including semester and enrollment details.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCourse(int id)
    {
        var course = await _service.GetByIdAsync(id);
        if (course is null)
            return NotFound(ApiResponse<object>.Fail($"Course with ID {id} not found."));
        return Ok(ApiResponse<CourseResponse>.Ok(course));
    }
}
