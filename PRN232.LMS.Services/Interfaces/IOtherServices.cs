using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.Services.Interfaces;

public interface ISemesterService
{
    Task<PagedResponse<SemesterResponse>> GetListAsync(SemesterQueryRequest request);
    Task<SemesterResponse?> GetByIdAsync(int id);
    Task<SemesterResponse> CreateAsync(SemesterCreateRequest request);
    Task<SemesterResponse> UpdateAsync(int id, SemesterUpdateRequest request);
    Task DeleteAsync(int id);
}

public interface ICourseService
{
    Task<PagedResponse<CourseResponse>> GetListAsync(CourseQueryRequest request);
    Task<CourseResponse?> GetByIdAsync(int id);
    Task<CourseResponse> CreateAsync(CourseCreateRequest request);
    Task<CourseResponse> UpdateAsync(int id, CourseUpdateRequest request);
    Task DeleteAsync(int id);
}

public interface ISubjectService
{
    Task<PagedResponse<SubjectResponse>> GetListAsync(SubjectQueryRequest request);
    Task<SubjectResponse?> GetByIdAsync(int id);
    Task<SubjectResponse> CreateAsync(SubjectCreateRequest request);
    Task<SubjectResponse> UpdateAsync(int id, SubjectUpdateRequest request);
    Task DeleteAsync(int id);
}
