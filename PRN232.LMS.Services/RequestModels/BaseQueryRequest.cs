namespace PRN232.LMS.Services.RequestModels;

/// <summary>
/// Base query request shared across all list endpoints.
/// Supports: search, sort, paging, field selection, expansion.
/// </summary>
public class BaseQueryRequest
{
    /// <summary>Keyword search across relevant fields.</summary>
    public string? Search { get; set; }

    /// <summary>
    /// Sort fields separated by comma. Prefix with '-' for descending.
    /// Example: "fullName,-dateOfBirth"
    /// </summary>
    public string? Sort { get; set; }

    /// <summary>Page number (1-based).</summary>
    public int Page { get; set; } = 1;

    /// <summary>Number of items per page.</summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Comma-separated field names to return.
    /// Example: "studentId,fullName,email"
    /// </summary>
    public string? Fields { get; set; }

    /// <summary>
    /// Comma-separated related entities to include.
    /// Example: "student,course"
    /// </summary>
    public string? Expand { get; set; }

    public List<string> GetFieldList()
        => Fields?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                  .Select(f => f.Trim().ToLower())
                  .ToList() ?? new List<string>();

    public List<string> GetExpandList()
        => Expand?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                  .Select(e => e.Trim().ToLower())
                  .ToList() ?? new List<string>();
}
