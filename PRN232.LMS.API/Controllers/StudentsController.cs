using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.API.Controllers;

/// <summary>
/// Manages student resources.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentsController(IStudentService service) => _service = service;

    /// <summary>Get a paginated list of students with search, sort, and field selection.</summary>
    /// <param name="request">Query parameters: search, sort, page, pageSize, fields</param>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<StudentResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStudents([FromQuery] StudentQueryRequest request)
    {
        var result = await _service.GetListAsync(request);
        return Ok(ApiResponse<PagedResponse<StudentResponse>>.Ok(result));
    }

    /// <summary>Get a student by ID including their enrollment history.</summary>
    /// <param name="id">Student ID</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStudent(int id)
    {
        var student = await _service.GetByIdAsync(id);
        if (student is null)
            return NotFound(ApiResponse<object>.Fail($"Student with ID {id} not found."));

        return Ok(ApiResponse<StudentResponse>.Ok(student));
    }

    /// <summary>Create a new student.</summary>
    /// <param name="request">Student creation data</param>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateStudent([FromBody] StudentCreateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        try
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetStudent), new { id = created.StudentId },
                ApiResponse<StudentResponse>.Ok(created, "Student created successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
    }
}
