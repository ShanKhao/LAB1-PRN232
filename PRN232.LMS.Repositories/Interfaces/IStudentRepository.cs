using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Interfaces;

public interface IStudentRepository : IGenericRepository<Student>
{
    Task<Student?> GetByIdWithEnrollmentsAsync(int id);
    IQueryable<Student> GetQueryable();
}
