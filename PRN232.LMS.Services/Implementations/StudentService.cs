using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.BusinessModels;
using PRN232.LMS.Services.Helpers;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.Services.Implementations;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;

    public StudentService(IStudentRepository repo) => _repo = repo;

    public async Task<PagedResponse<StudentResponse>> GetListAsync(StudentQueryRequest request)
    {
        // 1. Start with queryable (data access - no business logic in repo)
        var query = _repo.GetQueryable();

        // 2. Business logic: Search
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var kw = request.Search.ToLower();
            query = query.Where(s =>
                s.FullName.ToLower().Contains(kw) ||
                s.Email.ToLower().Contains(kw));
        }

        // 3. Business logic: Sort
        query = QueryHelper.ApplySort(query, request.Sort);

        // 4. Pagination with async materialization
        var paged = await QueryHelper.ApplyPagingAsync(
            query, request,
            q  => q.CountAsync(),
            q  => q.ToListAsync());

        // 5. Map Entity → Business → Response
        var items = paged.Items.Select(s => MapToResponse(s, request)).ToList();

        return new PagedResponse<StudentResponse>
        {
            Items      = items,
            Pagination = paged.Pagination
        };
    }

    public async Task<StudentResponse?> GetByIdAsync(int id)
    {
        var student = await _repo.GetByIdWithEnrollmentsAsync(id);
        if (student is null) return null;

        // Map with full enrollments included
        return new StudentResponse
        {
            StudentId   = student.StudentId,
            FullName    = student.FullName,
            Email       = student.Email,
            DateOfBirth = student.DateOfBirth,
            Age         = DateTime.UtcNow.Year - student.DateOfBirth.Year,
            Enrollments = student.Enrollments.Select(e => new EnrollmentResponse
            {
                EnrollmentId = e.EnrollmentId,
                StudentId    = e.StudentId,
                CourseId     = e.CourseId,
                EnrollDate   = e.EnrollDate,
                Status       = e.Status,
                Course = e.Course is null ? null : new CourseResponse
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
                }
            }).ToList()
        };
    }

    public async Task<StudentResponse> CreateAsync(StudentCreateRequest request)
    {
        // Business logic: validate email uniqueness
        var existing = _repo.GetQueryable().FirstOrDefault(s => s.Email == request.Email);
        if (existing is not null)
            throw new InvalidOperationException($"Email '{request.Email}' is already registered.");

        var entity = new Student
        {
            FullName    = request.FullName,
            Email       = request.Email,
            DateOfBirth = request.DateOfBirth
        };

        var created = await _repo.AddAsync(entity);
        return new StudentResponse
        {
            StudentId   = created.StudentId,
            FullName    = created.FullName,
            Email       = created.Email,
            DateOfBirth = created.DateOfBirth,
            Age         = DateTime.UtcNow.Year - created.DateOfBirth.Year
        };
    }

    public async Task<StudentResponse> UpdateAsync(int id, StudentUpdateRequest request)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException($"Student with ID {id} not found.");

        // Validate email uniqueness if email has changed
        if (!string.Equals(entity.Email, request.Email, StringComparison.OrdinalIgnoreCase))
        {
            var existing = _repo.GetQueryable().FirstOrDefault(s => s.Email == request.Email);
            if (existing is not null)
                throw new InvalidOperationException($"Email '{request.Email}' is already registered.");
        }

        entity.FullName = request.FullName;
        entity.Email = request.Email;
        entity.DateOfBirth = request.DateOfBirth;

        var updated = await _repo.UpdateAsync(entity);
        return new StudentResponse
        {
            StudentId   = updated.StudentId,
            FullName    = updated.FullName,
            Email       = updated.Email,
            DateOfBirth = updated.DateOfBirth,
            Age         = DateTime.UtcNow.Year - updated.DateOfBirth.Year
        };
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException($"Student with ID {id} not found.");

        await _repo.DeleteAsync(id);
    }

    // ─── Private Mapping ──────────────────────────────────────────────────────

    private static StudentResponse MapToResponse(Student s, StudentQueryRequest request)
    {
        var fields = request.GetFieldList();
        // If no fields requested, return full object
        var full = fields.Count == 0;

        return new StudentResponse
        {
            StudentId   = s.StudentId,
            FullName    = full || fields.Contains("fullname")    ? s.FullName    : string.Empty,
            Email       = full || fields.Contains("email")       ? s.Email       : string.Empty,
            DateOfBirth = full || fields.Contains("dateofbirth") ? s.DateOfBirth : default,
            Age         = full || fields.Contains("age")
                ? DateTime.UtcNow.Year - s.DateOfBirth.Year : 0
        };
    }
}
