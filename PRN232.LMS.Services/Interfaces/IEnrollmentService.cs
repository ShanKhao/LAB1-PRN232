using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.Services.Interfaces;

public interface IEnrollmentService
{
    Task<PagedResponse<EnrollmentResponse>> GetListAsync(EnrollmentQueryRequest request);
    Task<EnrollmentResponse?> GetByIdAsync(int id);
    Task<EnrollmentResponse> CreateAsync(EnrollmentCreateRequest request);
    Task<EnrollmentResponse> UpdateAsync(int id, EnrollmentUpdateRequest request);
    Task DeleteAsync(int id);
}
