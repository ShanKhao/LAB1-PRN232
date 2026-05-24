namespace PRN232.LMS.Services.BusinessModels;

/// <summary>
/// Business Model: dùng nội bộ trong Service layer để xử lý logic.
/// Không expose ra ngoài, không map trực tiếp với DB.
/// </summary>
public class SemesterBusiness
{
    public int SemesterId { get; set; }
    public string SemesterName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive => DateTime.UtcNow >= StartDate && DateTime.UtcNow <= EndDate;
    public int DurationDays => (EndDate - StartDate).Days;
    public List<CourseBusiness> Courses { get; set; } = new();
}
