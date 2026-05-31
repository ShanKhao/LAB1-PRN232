using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.Services.Interfaces;

public interface IStudentService
{
    Task<PagedResponse<StudentResponse>> GetListAsync(StudentQueryRequest request);
    Task<StudentResponse?> GetByIdAsync(int id);
    Task<StudentResponse> CreateAsync(StudentCreateRequest request);
    Task<StudentResponse> UpdateAsync(int id, StudentUpdateRequest request);
    Task DeleteAsync(int id);
}
