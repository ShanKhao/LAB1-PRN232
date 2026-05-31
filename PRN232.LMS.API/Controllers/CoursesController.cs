using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.API.Controllers;

/// <summary>
/// Manages course resources.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/courses")]
[Produces("application/json", "application/xml")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _service;

    public CoursesController(ICourseService service) => _service = service;

    /// <summary>Get a paginated list of courses with optional semester expansion.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<CourseResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCourses([FromQuery] CourseQueryRequest request)
    {
        var result = await _service.GetListAsync(request);
        return Ok(ApiResponse<PagedResponse<CourseResponse>>.Ok(result));
    }

    /// <summary>Get a course by ID with semester and enrollment details.</summary>
    /// <param name="id">Course ID</param>
    [HttpGet("{id:int}", Name = "GetCourseById")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCourse([FromRoute] int id)
    {
        var course = await _service.GetByIdAsync(id);
        if (course is null)
            return NotFound(ApiResponse<object>.Fail($"Course with ID {id} not found."));

        return Ok(ApiResponse<CourseResponse>.Ok(course));
    }

    /// <summary>Get students enrolled in a specific course (nested resource route).</summary>
    /// <param name="courseId">Course ID</param>
    [HttpGet("{courseId:int}/students")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCourseStudents([FromRoute] int courseId)
    {
        var course = await _service.GetByIdAsync(courseId);
        if (course is null)
            return NotFound(ApiResponse<object>.Fail($"Course with ID {courseId} not found."));

        return Ok(ApiResponse<object>.Ok(new { courseId, message = "Use /api/v1/enrollments?courseId={id} for enrollment details." }));
    }

    /// <summary>Create a new course. Requires authentication.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateCourse([FromBody] CourseCreateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        var created = await _service.CreateAsync(request);
        return CreatedAtRoute("GetCourseById", new { id = created.CourseId, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "2.0" },
            ApiResponse<CourseResponse>.Ok(created, "Course created successfully."));
    }

    /// <summary>Update an existing course. Requires authentication.</summary>
    /// <param name="id">Course ID</param>
    /// <param name="request">Course update data</param>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateCourse([FromRoute] int id, [FromBody] CourseUpdateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        var updated = await _service.UpdateAsync(id, request);
        return Ok(ApiResponse<CourseResponse>.Ok(updated, "Course updated successfully."));
    }

    /// <summary>Delete a course. Requires Admin role.</summary>
    /// <param name="id">Course ID</param>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteCourse([FromRoute] int id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(null, "Course deleted successfully."));
    }
}
