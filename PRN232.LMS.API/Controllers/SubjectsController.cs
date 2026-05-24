using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.API.Controllers;

/// <summary>Manages subject resources.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SubjectsController : ControllerBase
{
    private readonly ISubjectService _service;
    public SubjectsController(ISubjectService service) => _service = service;

    /// <summary>Get a paginated list of subjects with search and sort support.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<SubjectResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubjects([FromQuery] SubjectQueryRequest request)
        => Ok(ApiResponse<PagedResponse<SubjectResponse>>.Ok(await _service.GetListAsync(request)));

    /// <summary>Get a subject by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSubject(int id)
    {
        var subject = await _service.GetByIdAsync(id);
        if (subject is null)
            return NotFound(ApiResponse<object>.Fail($"Subject with ID {id} not found."));
        return Ok(ApiResponse<SubjectResponse>.Ok(subject));
    }
}
