using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.Helpers;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.Services.Implementations;

public class EnrollmentService : IEnrollmentService
{
    private readonly IEnrollmentRepository _repo;
    private readonly IStudentRepository    _studentRepo;
    private readonly ICourseRepository     _courseRepo;

    public EnrollmentService(
        IEnrollmentRepository repo,
        IStudentRepository    studentRepo,
        ICourseRepository     courseRepo)
    {
        _repo        = repo;
        _studentRepo = studentRepo;
        _courseRepo  = courseRepo;
    }

    public async Task<PagedResponse<EnrollmentResponse>> GetListAsync(EnrollmentQueryRequest request)
    {
        var expands = request.GetExpandList();
        var fields  = request.GetFieldList();

        // Build base query with conditional includes for expand
        var query = _repo.GetQueryable();

        if (expands.Contains("student"))
            query = query.Include(e => e.Student);
        if (expands.Contains("course"))
            query = query.Include(e => e.Course).ThenInclude(c => c.Semester);

        // Search: by status, student name, course name
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var kw = request.Search.ToLower();
            query = query.Where(e =>
                e.Status.ToLower().Contains(kw) ||
                e.Student.FullName.ToLower().Contains(kw) ||
                e.Course.CourseName.ToLower().Contains(kw));
        }

        // Sort
        query = QueryHelper.ApplySort(query, request.Sort);

        // Page
        var paged = await QueryHelper.ApplyPagingAsync(
            query, request,
            q => q.CountAsync(),
            q => q.ToListAsync());

        var items = paged.Items.Select(e => MapToResponse(e, expands, fields)).ToList();

        return new PagedResponse<EnrollmentResponse>
        {
            Items      = items,
            Pagination = paged.Pagination
        };
    }

    public async Task<EnrollmentResponse?> GetByIdAsync(int id)
    {
        var e = await _repo.GetByIdWithDetailsAsync(id);
        if (e is null) return null;
        return MapToResponse(e, new List<string> { "student", "course" }, new List<string>());
    }

    public async Task<EnrollmentResponse> CreateAsync(EnrollmentCreateRequest request)
    {
        // Business logic: validate student & course exist
        var student = await _studentRepo.GetByIdAsync(request.StudentId)
            ?? throw new InvalidOperationException($"Student with ID {request.StudentId} not found.");
        var course = await _courseRepo.GetByIdAsync(request.CourseId)
            ?? throw new InvalidOperationException($"Course with ID {request.CourseId} not found.");

        // Business logic: prevent duplicate enrollment
        var duplicate = _repo.GetQueryable()
            .FirstOrDefault(e => e.StudentId == request.StudentId && e.CourseId == request.CourseId);
        if (duplicate is not null)
            throw new InvalidOperationException("Student is already enrolled in this course.");

        var entity = new Enrollment
        {
            StudentId  = request.StudentId,
            CourseId   = request.CourseId,
            EnrollDate = request.EnrollDate,
            Status     = request.Status
        };

        var created = await _repo.AddAsync(entity);
        return new EnrollmentResponse
        {
            EnrollmentId = created.EnrollmentId,
            StudentId    = created.StudentId,
            CourseId     = created.CourseId,
            EnrollDate   = created.EnrollDate,
            Status       = created.Status
        };
    }

    public async Task<EnrollmentResponse> UpdateAsync(int id, EnrollmentUpdateRequest request)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException($"Enrollment with ID {id} not found.");

        // Validate student and course exist
        var student = await _studentRepo.GetByIdAsync(request.StudentId)
            ?? throw new InvalidOperationException($"Student with ID {request.StudentId} not found.");
        var course = await _courseRepo.GetByIdAsync(request.CourseId)
            ?? throw new InvalidOperationException($"Course with ID {request.CourseId} not found.");

        // Validate uniqueness of (StudentId, CourseId) pair if changing either
        if (entity.StudentId != request.StudentId || entity.CourseId != request.CourseId)
        {
            var duplicate = _repo.GetQueryable()
                .FirstOrDefault(e => e.StudentId == request.StudentId && e.CourseId == request.CourseId);
            if (duplicate is not null)
                throw new InvalidOperationException("Student is already enrolled in this course.");
        }

        entity.StudentId = request.StudentId;
        entity.CourseId  = request.CourseId;
        entity.EnrollDate = request.EnrollDate;
        entity.Status    = request.Status;

        var updated = await _repo.UpdateAsync(entity);
        return new EnrollmentResponse
        {
            EnrollmentId = updated.EnrollmentId,
            StudentId    = updated.StudentId,
            CourseId     = updated.CourseId,
            EnrollDate   = updated.EnrollDate,
            Status       = updated.Status
        };
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException($"Enrollment with ID {id} not found.");

        await _repo.DeleteAsync(id);
    }

    // ─── Mapping ──────────────────────────────────────────────────────────────

    private static EnrollmentResponse MapToResponse(
        Enrollment e, List<string> expands, List<string> fields)
    {
        var full = fields.Count == 0;
        var resp = new EnrollmentResponse
        {
            EnrollmentId = e.EnrollmentId,
            StudentId    = e.StudentId,
            CourseId     = e.CourseId,
            EnrollDate   = full || fields.Contains("enrolldate")  ? e.EnrollDate : default,
            Status       = full || fields.Contains("status")      ? e.Status     : string.Empty
        };

        if (expands.Contains("student") && e.Student is not null)
            resp.Student = new StudentResponse
            {
                StudentId   = e.Student.StudentId,
                FullName    = e.Student.FullName,
                Email       = e.Student.Email,
                DateOfBirth = e.Student.DateOfBirth,
                Age         = DateTime.UtcNow.Year - e.Student.DateOfBirth.Year
            };

        if (expands.Contains("course") && e.Course is not null)
            resp.Course = new CourseResponse
            {
                CourseId   = e.Course.CourseId,
                CourseName = e.Course.CourseName,
                SemesterId = e.Course.SemesterId,
                Semester   = e.Course.Semester is null ? null : new SemesterResponse
                {
                    SemesterId   = e.Course.Semester.SemesterId,
                    SemesterName = e.Course.Semester.SemesterName,
                    StartDate    = e.Course.Semester.StartDate,
                    EndDate      = e.Course.Semester.EndDate,
                    IsActive     = DateTime.UtcNow >= e.Course.Semester.StartDate && DateTime.UtcNow <= e.Course.Semester.EndDate,
                    DurationDays = (e.Course.Semester.EndDate - e.Course.Semester.StartDate).Days
                }
            };

        return resp;
    }
}
