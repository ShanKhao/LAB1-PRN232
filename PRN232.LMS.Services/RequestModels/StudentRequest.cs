using System.ComponentModel.DataAnnotations;
using PRN232.LMS.Services.Validators;

namespace PRN232.LMS.Services.RequestModels;

public class StudentQueryRequest : BaseQueryRequest { }

public class StudentCreateRequest
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [StringLength(100, ErrorMessage = "Email must not exceed 100 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required.")]
    public DateTime DateOfBirth { get; set; }

    /// <summary>
    /// Optional FPTU student code (e.g. SE19886, CE18793).
    /// Custom validation attribute: must match pattern XX99999.
    /// </summary>
    [FptuStudentCode]
    [StringLength(7, MinimumLength = 7, ErrorMessage = "Student code must be exactly 7 characters.")]
    public string? StudentCode { get; set; }

    /// <summary>
    /// Optional phone number.
    /// </summary>
    [Phone(ErrorMessage = "Invalid phone number format.")]
    [StringLength(15, ErrorMessage = "Phone number must not exceed 15 characters.")]
    public string? Phone { get; set; }
}

public class StudentUpdateRequest
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [StringLength(100, ErrorMessage = "Email must not exceed 100 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required.")]
    public DateTime DateOfBirth { get; set; }

    [Phone(ErrorMessage = "Invalid phone number format.")]
    [StringLength(15, ErrorMessage = "Phone number must not exceed 15 characters.")]
    public string? Phone { get; set; }
}
