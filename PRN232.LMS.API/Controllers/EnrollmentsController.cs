using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.API.Controllers;

/// <summary>
/// Manages enrollment resources.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/enrollments")]
[Produces("application/json", "application/xml")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _service;

    public EnrollmentsController(IEnrollmentService service) => _service = service;

    /// <summary>
    /// Get a paginated list of enrollments.
    /// Supports: search, sort, page, pageSize, fields, expand (student, course).
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<EnrollmentResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEnrollments([FromQuery] EnrollmentQueryRequest request)
    {
        var result = await _service.GetListAsync(request);
        return Ok(ApiResponse<PagedResponse<EnrollmentResponse>>.Ok(result));
    }

    /// <summary>Get an enrollment by ID including student and course details.</summary>
    /// <param name="id">Enrollment ID</param>
    [HttpGet("{id:int}", Name = "GetEnrollmentById")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEnrollment([FromRoute] int id)
    {
        var enrollment = await _service.GetByIdAsync(id);
        if (enrollment is null)
            return NotFound(ApiResponse<object>.Fail($"Enrollment with ID {id} not found."));

        return Ok(ApiResponse<EnrollmentResponse>.Ok(enrollment));
    }

    /// <summary>Create a new enrollment. Requires authentication.</summary>
    /// <param name="request">Enrollment creation data</param>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateEnrollment([FromBody] EnrollmentCreateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        var created = await _service.CreateAsync(request);
        return CreatedAtRoute("GetEnrollmentById", new { id = created.EnrollmentId, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "2.0" },
            ApiResponse<EnrollmentResponse>.Ok(created, "Enrollment created successfully."));
    }

    /// <summary>Update an existing enrollment. Requires authentication.</summary>
    /// <param name="id">Enrollment ID</param>
    /// <param name="request">Enrollment update data</param>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateEnrollment([FromRoute] int id, [FromBody] EnrollmentUpdateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        var updated = await _service.UpdateAsync(id, request);
        return Ok(ApiResponse<EnrollmentResponse>.Ok(updated, "Enrollment updated successfully."));
    }

    /// <summary>Delete an enrollment. Requires Admin role.</summary>
    /// <param name="id">Enrollment ID</param>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteEnrollment([FromRoute] int id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(null, "Enrollment deleted successfully."));
    }
}
