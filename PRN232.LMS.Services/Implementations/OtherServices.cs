using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;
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

    public async Task<SemesterResponse> CreateAsync(SemesterCreateRequest request)
    {
        var entity = new Semester
        {
            SemesterName = request.SemesterName,
            StartDate    = request.StartDate,
            EndDate      = request.EndDate
        };

        var created = await _repo.AddAsync(entity);
        return new SemesterResponse
        {
            SemesterId   = created.SemesterId,
            SemesterName = created.SemesterName,
            StartDate    = created.StartDate,
            EndDate      = created.EndDate,
            IsActive     = DateTime.UtcNow >= created.StartDate && DateTime.UtcNow <= created.EndDate,
            DurationDays = (created.EndDate - created.StartDate).Days
        };
    }

    public async Task<SemesterResponse> UpdateAsync(int id, SemesterUpdateRequest request)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException($"Semester with ID {id} not found.");

        entity.SemesterName = request.SemesterName;
        entity.StartDate    = request.StartDate;
        entity.EndDate      = request.EndDate;

        var updated = await _repo.UpdateAsync(entity);
        return new SemesterResponse
        {
            SemesterId   = updated.SemesterId,
            SemesterName = updated.SemesterName,
            StartDate    = updated.StartDate,
            EndDate      = updated.EndDate,
            IsActive     = DateTime.UtcNow >= updated.StartDate && DateTime.UtcNow <= updated.EndDate,
            DurationDays = (updated.EndDate - updated.StartDate).Days
        };
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException($"Semester with ID {id} not found.");

        await _repo.DeleteAsync(id);
    }
}

// ─── Course Service ───────────────────────────────────────────────────────────

public class CourseService : ICourseService
{
    private readonly ICourseRepository _repo;
    private readonly ISemesterRepository _semesterRepo;

    public CourseService(ICourseRepository repo, ISemesterRepository semesterRepo)
    {
        _repo         = repo;
        _semesterRepo = semesterRepo;
    }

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

    public async Task<CourseResponse> CreateAsync(CourseCreateRequest request)
    {
        // Validate Semester exists
        var semester = await _semesterRepo.GetByIdAsync(request.SemesterId)
            ?? throw new InvalidOperationException($"Semester with ID {request.SemesterId} not found.");

        var entity = new Course
        {
            CourseName = request.CourseName,
            SemesterId = request.SemesterId
        };

        var created = await _repo.AddAsync(entity);
        return new CourseResponse
        {
            CourseId   = created.CourseId,
            CourseName = created.CourseName,
            SemesterId = created.SemesterId
        };
    }

    public async Task<CourseResponse> UpdateAsync(int id, CourseUpdateRequest request)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException($"Course with ID {id} not found.");

        // Validate Semester exists
        var semester = await _semesterRepo.GetByIdAsync(request.SemesterId)
            ?? throw new InvalidOperationException($"Semester with ID {request.SemesterId} not found.");

        entity.CourseName = request.CourseName;
        entity.SemesterId = request.SemesterId;

        var updated = await _repo.UpdateAsync(entity);
        return new CourseResponse
        {
            CourseId   = updated.CourseId,
            CourseName = updated.CourseName,
            SemesterId = updated.SemesterId
        };
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException($"Course with ID {id} not found.");

        await _repo.DeleteAsync(id);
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

    public async Task<SubjectResponse> CreateAsync(SubjectCreateRequest request)
    {
        // Business logic: validate unique SubjectCode
        var existing = _repo.GetQueryable().FirstOrDefault(s => s.SubjectCode == request.SubjectCode);
        if (existing is not null)
            throw new InvalidOperationException($"SubjectCode '{request.SubjectCode}' is already registered.");

        var entity = new Subject
        {
            SubjectCode = request.SubjectCode,
            SubjectName = request.SubjectName,
            Credit      = request.Credit
        };

        var created = await _repo.AddAsync(entity);
        return new SubjectResponse
        {
            SubjectId   = created.SubjectId,
            SubjectCode = created.SubjectCode,
            SubjectName = created.SubjectName,
            Credit      = created.Credit
        };
    }

    public async Task<SubjectResponse> UpdateAsync(int id, SubjectUpdateRequest request)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException($"Subject with ID {id} not found.");

        // Validate SubjectCode uniqueness if it has changed
        if (!string.Equals(entity.SubjectCode, request.SubjectCode, StringComparison.OrdinalIgnoreCase))
        {
            var existing = _repo.GetQueryable().FirstOrDefault(s => s.SubjectCode == request.SubjectCode);
            if (existing is not null)
                throw new InvalidOperationException($"SubjectCode '{request.SubjectCode}' is already registered.");
        }

        entity.SubjectCode = request.SubjectCode;
        entity.SubjectName = request.SubjectName;
        entity.Credit      = request.Credit;

        var updated = await _repo.UpdateAsync(entity);
        return new SubjectResponse
        {
            SubjectId   = updated.SubjectId,
            SubjectCode = updated.SubjectCode,
            SubjectName = updated.SubjectName,
            Credit      = updated.Credit
        };
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException($"Subject with ID {id} not found.");

        await _repo.DeleteAsync(id);
    }
}
