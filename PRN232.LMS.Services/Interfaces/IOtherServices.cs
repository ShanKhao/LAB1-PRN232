using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.Services.Interfaces;

public interface ISemesterService
{
    Task<PagedResponse<SemesterResponse>> GetListAsync(SemesterQueryRequest request);
    Task<SemesterResponse?> GetByIdAsync(int id);
}

public interface ICourseService
{
    Task<PagedResponse<CourseResponse>> GetListAsync(CourseQueryRequest request);
    Task<CourseResponse?> GetByIdAsync(int id);
}

public interface ISubjectService
{
    Task<PagedResponse<SubjectResponse>> GetListAsync(SubjectQueryRequest request);
    Task<SubjectResponse?> GetByIdAsync(int id);
}
