namespace PRN232.LMS.Services.BusinessModels;

public class StudentBusiness
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public int Age => DateTime.UtcNow.Year - DateOfBirth.Year;
    public List<EnrollmentBusiness> Enrollments { get; set; } = new();
}
