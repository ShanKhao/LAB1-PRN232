using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.API.Controllers;

/// <summary>Manages semester resources.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SemestersController : ControllerBase
{
    private readonly ISemesterService _service;
    public SemestersController(ISemesterService service) => _service = service;

    /// <summary>Get a paginated list of semesters. Use expand=courses to include courses.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<SemesterResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSemesters([FromQuery] SemesterQueryRequest request)
        => Ok(ApiResponse<PagedResponse<SemesterResponse>>.Ok(await _service.GetListAsync(request)));

    /// <summary>Get a semester by ID including its courses.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSemester(int id)
    {
        var semester = await _service.GetByIdAsync(id);
        if (semester is null)
            return NotFound(ApiResponse<object>.Fail($"Semester with ID {id} not found."));
        return Ok(ApiResponse<SemesterResponse>.Ok(semester));
    }
}
