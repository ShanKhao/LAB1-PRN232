using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;

namespace PRN232.LMS.Repositories.Implementations;

public class StudentRepository : GenericRepository<Student>, IStudentRepository
{
    public StudentRepository(LmsDbContext context) : base(context) { }

    public async Task<Student?> GetByIdWithEnrollmentsAsync(int id)
        => await _dbSet
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                    .ThenInclude(c => c.Semester)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudentId == id);

    public IQueryable<Student> GetQueryable()
        => _dbSet.AsNoTracking();
}
