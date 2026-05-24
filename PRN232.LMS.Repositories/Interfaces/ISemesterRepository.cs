using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Interfaces;

public interface ISemesterRepository : IGenericRepository<Semester>
{
    Task<Semester?> GetByIdWithCoursesAsync(int id);
    IQueryable<Semester> GetQueryable();
}
