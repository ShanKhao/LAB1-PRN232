using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.API.Controllers;

/// <summary>
/// Manages semester resources.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/semesters")]
[Produces("application/json", "application/xml")]
public class SemestersController : ControllerBase
{
    private readonly ISemesterService _service;

    public SemestersController(ISemesterService service) => _service = service;

    /// <summary>Get a paginated list of semesters.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<SemesterResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSemesters([FromQuery] SemesterQueryRequest request)
    {
        var result = await _service.GetListAsync(request);
        return Ok(ApiResponse<PagedResponse<SemesterResponse>>.Ok(result));
    }

    /// <summary>Get a semester by ID with its courses.</summary>
    /// <param name="id">Semester ID</param>
    [HttpGet("{id:int}", Name = "GetSemesterById")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSemester([FromRoute] int id)
    {
        var semester = await _service.GetByIdAsync(id);
        if (semester is null)
            return NotFound(ApiResponse<object>.Fail($"Semester with ID {id} not found."));

        return Ok(ApiResponse<SemesterResponse>.Ok(semester));
    }

    /// <summary>Create a new semester. Requires authentication.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateSemester([FromBody] SemesterCreateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        var created = await _service.CreateAsync(request);
        return CreatedAtRoute("GetSemesterById", new { id = created.SemesterId, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "2.0" },
            ApiResponse<SemesterResponse>.Ok(created, "Semester created successfully."));
    }

    /// <summary>Update an existing semester. Requires authentication.</summary>
    /// <param name="id">Semester ID</param>
    /// <param name="request">Semester update data</param>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateSemester([FromRoute] int id, [FromBody] SemesterUpdateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        var updated = await _service.UpdateAsync(id, request);
        return Ok(ApiResponse<SemesterResponse>.Ok(updated, "Semester updated successfully."));
    }

    /// <summary>Delete a semester. Requires Admin role.</summary>
    /// <param name="id">Semester ID</param>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteSemester([FromRoute] int id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(null, "Semester deleted successfully."));
    }
}
