using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.RequestModels;

public class EnrollmentQueryRequest : BaseQueryRequest { }

public class EnrollmentCreateRequest
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "StudentId must be a positive integer.")]
    public int StudentId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "CourseId must be a positive integer.")]
    public int CourseId { get; set; }

    [Required]
    public DateTime EnrollDate { get; set; }

    [Required]
    [RegularExpression("^(Active|Completed|Dropped)$", ErrorMessage = "Status must be Active, Completed, or Dropped.")]
    public string Status { get; set; } = "Active";
}

public class EnrollmentUpdateRequest
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "StudentId must be a positive integer.")]
    public int StudentId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "CourseId must be a positive integer.")]
    public int CourseId { get; set; }

    [Required]
    public DateTime EnrollDate { get; set; }

    [Required]
    [RegularExpression("^(Active|Completed|Dropped)$", ErrorMessage = "Status must be Active, Completed, or Dropped.")]
    public string Status { get; set; } = "Active";
}
