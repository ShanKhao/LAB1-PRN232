namespace PRN232.LMS.Services.ResponseModels;

// ─── Semester ─────────────────────────────────────────────────────────────────

public class SemesterResponse
{
    public int SemesterId { get; set; }
    public string SemesterName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
    public int DurationDays { get; set; }
    public List<CourseResponse>? Courses { get; set; }
}

// ─── Course ───────────────────────────────────────────────────────────────────

public class CourseResponse
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int SemesterId { get; set; }
    public SemesterResponse? Semester { get; set; }
    public int? EnrollmentCount { get; set; }
}

// ─── Subject ──────────────────────────────────────────────────────────────────

public class SubjectResponse
{
    public int SubjectId { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int Credit { get; set; }
}

// ─── Student ──────────────────────────────────────────────────────────────────

public class StudentResponse
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public int Age { get; set; }
    public List<EnrollmentResponse>? Enrollments { get; set; }
}

// ─── Enrollment ───────────────────────────────────────────────────────────────

public class EnrollmentResponse
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrollDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public StudentResponse? Student { get; set; }
    public CourseResponse? Course { get; set; }
}
