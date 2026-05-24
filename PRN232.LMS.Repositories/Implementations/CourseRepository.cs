using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;

namespace PRN232.LMS.Repositories.Implementations;

public class CourseRepository : GenericRepository<Course>, ICourseRepository
{
    public CourseRepository(LmsDbContext context) : base(context) { }

    public async Task<Course?> GetByIdWithDetailsAsync(int id)
        => await _dbSet
            .Include(c => c.Semester)
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CourseId == id);

    public IQueryable<Course> GetQueryable()
        => _dbSet.AsNoTracking();
}
