using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.RequestModels;

public class StudentQueryRequest : BaseQueryRequest { }

public class StudentCreateRequest
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public DateTime DateOfBirth { get; set; }
}
