using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.API.Controllers;

/// <summary>
/// Manages enrollment resources.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _service;

    public EnrollmentsController(IEnrollmentService service) => _service = service;

    /// <summary>
    /// Get a paginated list of enrollments.
    /// Supports: search, sort, page, pageSize, fields, expand (student, course).
    /// </summary>
    /// <example>GET /api/enrollments?search=active&amp;sort=-enrollDate&amp;page=1&amp;pageSize=20&amp;fields=enrollmentId,status&amp;expand=student,course</example>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<EnrollmentResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEnrollments([FromQuery] EnrollmentQueryRequest request)
    {
        var result = await _service.GetListAsync(request);
        return Ok(ApiResponse<PagedResponse<EnrollmentResponse>>.Ok(result));
    }

    /// <summary>Get an enrollment by ID including student and course details.</summary>
    /// <param name="id">Enrollment ID</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEnrollment(int id)
    {
        var enrollment = await _service.GetByIdAsync(id);
        if (enrollment is null)
            return NotFound(ApiResponse<object>.Fail($"Enrollment with ID {id} not found."));

        return Ok(ApiResponse<EnrollmentResponse>.Ok(enrollment));
    }

    /// <summary>Create a new enrollment.</summary>
    /// <param name="request">Enrollment creation data</param>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateEnrollment([FromBody] EnrollmentCreateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        try
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetEnrollment), new { id = created.EnrollmentId },
                ApiResponse<EnrollmentResponse>.Ok(created, "Enrollment created successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
    }
}
