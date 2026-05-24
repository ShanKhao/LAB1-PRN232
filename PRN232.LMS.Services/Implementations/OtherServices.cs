using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.Helpers;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.Services.Implementations;

// ─── Semester Service ─────────────────────────────────────────────────────────

public class SemesterService : ISemesterService
{
    private readonly ISemesterRepository _repo;
    public SemesterService(ISemesterRepository repo) => _repo = repo;

    public async Task<PagedResponse<SemesterResponse>> GetListAsync(SemesterQueryRequest request)
    {
        var expands = request.GetExpandList();
        var query   = _repo.GetQueryable();

        if (expands.Contains("courses"))
            query = query.Include(s => s.Courses);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var kw = request.Search.ToLower();
            query = query.Where(s => s.SemesterName.ToLower().Contains(kw));
        }

        query = QueryHelper.ApplySort(query, request.Sort);

        var paged = await QueryHelper.ApplyPagingAsync(
            query, request,
            q => q.CountAsync(),
            q => q.ToListAsync());

        var items = paged.Items.Select(s => new SemesterResponse
        {
            SemesterId   = s.SemesterId,
            SemesterName = s.SemesterName,
            StartDate    = s.StartDate,
            EndDate      = s.EndDate,
            IsActive     = DateTime.UtcNow >= s.StartDate && DateTime.UtcNow <= s.EndDate,
            DurationDays = (s.EndDate - s.StartDate).Days,
            Courses      = expands.Contains("courses")
                ? s.Courses.Select(c => new CourseResponse { CourseId = c.CourseId, CourseName = c.CourseName, SemesterId = c.SemesterId }).ToList()
                : null
        }).ToList();

        return new PagedResponse<SemesterResponse> { Items = items, Pagination = paged.Pagination };
    }

    public async Task<SemesterResponse?> GetByIdAsync(int id)
    {
        var s = await _repo.GetByIdWithCoursesAsync(id);
        if (s is null) return null;
        return new SemesterResponse
        {
            SemesterId   = s.SemesterId,
            SemesterName = s.SemesterName,
            StartDate    = s.StartDate,
            EndDate      = s.EndDate,
            IsActive     = DateTime.UtcNow >= s.StartDate && DateTime.UtcNow <= s.EndDate,
            DurationDays = (s.EndDate - s.StartDate).Days,
            Courses      = s.Courses.Select(c => new CourseResponse { CourseId = c.CourseId, CourseName = c.CourseName, SemesterId = c.SemesterId }).ToList()
        };
    }
}

// ─── Course Service ───────────────────────────────────────────────────────────

public class CourseService : ICourseService
{
    private readonly ICourseRepository _repo;
    public CourseService(ICourseRepository repo) => _repo = repo;

    public async Task<PagedResponse<CourseResponse>> GetListAsync(CourseQueryRequest request)
    {
        var expands = request.GetExpandList();
        var query   = _repo.GetQueryable();

        if (expands.Contains("semester"))
            query = query.Include(c => c.Semester);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var kw = request.Search.ToLower();
            query = query.Where(c => c.CourseName.ToLower().Contains(kw));
        }

        query = QueryHelper.ApplySort(query, request.Sort);

        var paged = await QueryHelper.ApplyPagingAsync(
            query, request,
            q => q.CountAsync(),
            q => q.ToListAsync());

        var items = paged.Items.Select(c => new CourseResponse
        {
            CourseId        = c.CourseId,
            CourseName      = c.CourseName,
            SemesterId      = c.SemesterId,
            EnrollmentCount = c.Enrollments.Count,
            Semester        = expands.Contains("semester") && c.Semester is not null
                ? new SemesterResponse
                {
                    SemesterId   = c.Semester.SemesterId,
                    SemesterName = c.Semester.SemesterName,
                    StartDate    = c.Semester.StartDate,
                    EndDate      = c.Semester.EndDate,
                    IsActive     = DateTime.UtcNow >= c.Semester.StartDate && DateTime.UtcNow <= c.Semester.EndDate,
                    DurationDays = (c.Semester.EndDate - c.Semester.StartDate).Days
                } : null
        }).ToList();

        return new PagedResponse<CourseResponse> { Items = items, Pagination = paged.Pagination };
    }

    public async Task<CourseResponse?> GetByIdAsync(int id)
    {
        var c = await _repo.GetByIdWithDetailsAsync(id);
        if (c is null) return null;
        return new CourseResponse
        {
            CourseId        = c.CourseId,
            CourseName      = c.CourseName,
            SemesterId      = c.SemesterId,
            EnrollmentCount = c.Enrollments.Count,
            Semester = c.Semester is null ? null : new SemesterResponse
            {
                SemesterId   = c.Semester.SemesterId,
                SemesterName = c.Semester.SemesterName,
                StartDate    = c.Semester.StartDate,
                EndDate      = c.Semester.EndDate,
                IsActive     = DateTime.UtcNow >= c.Semester.StartDate && DateTime.UtcNow <= c.Semester.EndDate,
                DurationDays = (c.Semester.EndDate - c.Semester.StartDate).Days
            }
        };
    }
}

// ─── Subject Service ──────────────────────────────────────────────────────────

public class SubjectService : ISubjectService
{
    private readonly ISubjectRepository _repo;
    public SubjectService(ISubjectRepository repo) => _repo = repo;

    public async Task<PagedResponse<SubjectResponse>> GetListAsync(SubjectQueryRequest request)
    {
        var query = _repo.GetQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var kw = request.Search.ToLower();
            query = query.Where(s =>
                s.SubjectName.ToLower().Contains(kw) ||
                s.SubjectCode.ToLower().Contains(kw));
        }

        query = QueryHelper.ApplySort(query, request.Sort);

        var paged = await QueryHelper.ApplyPagingAsync(
            query, request,
            q => q.CountAsync(),
            q => q.ToListAsync());

        var items = paged.Items.Select(s => new SubjectResponse
        {
            SubjectId   = s.SubjectId,
            SubjectCode = s.SubjectCode,
            SubjectName = s.SubjectName,
            Credit      = s.Credit
        }).ToList();

        return new PagedResponse<SubjectResponse> { Items = items, Pagination = paged.Pagination };
    }

    public async Task<SubjectResponse?> GetByIdAsync(int id)
    {
        var s = await _repo.GetByIdAsync(id);
        if (s is null) return null;
        return new SubjectResponse
        {
            SubjectId   = s.SubjectId,
            SubjectCode = s.SubjectCode,
            SubjectName = s.SubjectName,
            Credit      = s.Credit
        };
    }
}
