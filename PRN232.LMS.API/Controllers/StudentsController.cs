using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.API.Controllers;

/// <summary>
/// Manages student resources.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/students")]
[Produces("application/json", "application/xml")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentsController(IStudentService service) => _service = service;

    /// <summary>Get a paginated list of students with search, sort, and field selection.</summary>
    /// <param name="request">Query parameters: search, sort, page, pageSize, fields</param>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<StudentResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStudents([FromQuery] StudentQueryRequest request)
    {
        var result = await _service.GetListAsync(request);
        return Ok(ApiResponse<PagedResponse<StudentResponse>>.Ok(result));
    }

    /// <summary>Get a student by ID including their enrollment history.</summary>
    /// <param name="id">Student ID</param>
    [HttpGet("{id:int}", Name = "GetStudentById")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStudent([FromRoute] int id)
    {
        var student = await _service.GetByIdAsync(id);
        if (student is null)
            return NotFound(ApiResponse<object>.Fail($"Student with ID {id} not found."));

        return Ok(ApiResponse<StudentResponse>.Ok(student));
    }

    /// <summary>Create a new student. Requires authentication.</summary>
    /// <param name="request">Student creation data</param>
    /// <param name="xRequestId">Optional request trace ID</param>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateStudent(
        [FromBody] StudentCreateRequest request,
        [FromHeader(Name = "X-Request-Id")] string? xRequestId = null)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        var created = await _service.CreateAsync(request);
        return CreatedAtRoute("GetStudentById", new { id = created.StudentId, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "2.0" },
            ApiResponse<StudentResponse>.Ok(created, "Student created successfully."));
    }

    /// <summary>Update an existing student. Requires authentication.</summary>
    /// <param name="id">Student ID</param>
    /// <param name="request">Student update data</param>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateStudent([FromRoute] int id, [FromBody] StudentUpdateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        var updated = await _service.UpdateAsync(id, request);
        return Ok(ApiResponse<StudentResponse>.Ok(updated, "Student updated successfully."));
    }

    /// <summary>Delete a student. Requires Admin role.</summary>
    /// <param name="id">Student ID</param>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteStudent([FromRoute] int id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(null, "Student deleted successfully."));
    }
}
