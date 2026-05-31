using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.API.Controllers;

/// <summary>
/// Manages subject resources.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/subjects")]
[Produces("application/json", "application/xml")]
public class SubjectsController : ControllerBase
{
    private readonly ISubjectService _service;

    public SubjectsController(ISubjectService service) => _service = service;

    /// <summary>Get a paginated list of subjects.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<SubjectResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubjects([FromQuery] SubjectQueryRequest request)
    {
        var result = await _service.GetListAsync(request);
        return Ok(ApiResponse<PagedResponse<SubjectResponse>>.Ok(result));
    }

    /// <summary>Get a subject by ID.</summary>
    /// <param name="id">Subject ID</param>
    [HttpGet("{id:int}", Name = "GetSubjectById")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSubject([FromRoute] int id)
    {
        var subject = await _service.GetByIdAsync(id);
        if (subject is null)
            return NotFound(ApiResponse<object>.Fail($"Subject with ID {id} not found."));

        return Ok(ApiResponse<SubjectResponse>.Ok(subject));
    }

    /// <summary>Create a new subject. Requires authentication.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateSubject([FromBody] SubjectCreateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        var created = await _service.CreateAsync(request);
        return CreatedAtRoute("GetSubjectById", new { id = created.SubjectId, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "2.0" },
            ApiResponse<SubjectResponse>.Ok(created, "Subject created successfully."));
    }

    /// <summary>Update an existing subject. Requires authentication.</summary>
    /// <param name="id">Subject ID</param>
    /// <param name="request">Subject update data</param>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateSubject([FromRoute] int id, [FromBody] SubjectUpdateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed.", ModelState));

        var updated = await _service.UpdateAsync(id, request);
        return Ok(ApiResponse<SubjectResponse>.Ok(updated, "Subject updated successfully."));
    }

    /// <summary>Delete a subject. Requires Admin role.</summary>
    /// <param name="id">Subject ID</param>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteSubject([FromRoute] int id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(null, "Subject deleted successfully."));
    }
}
