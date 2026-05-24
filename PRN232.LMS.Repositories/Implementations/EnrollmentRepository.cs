using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;

namespace PRN232.LMS.Repositories.Implementations;

public class EnrollmentRepository : GenericRepository<Enrollment>, IEnrollmentRepository
{
    public EnrollmentRepository(LmsDbContext context) : base(context) { }

    public async Task<Enrollment?> GetByIdWithDetailsAsync(int id)
        => await _dbSet
            .Include(e => e.Student)
            .Include(e => e.Course)
                .ThenInclude(c => c.Semester)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EnrollmentId == id);

    public IQueryable<Enrollment> GetQueryable()
        => _dbSet.AsNoTracking();
}
