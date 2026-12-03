using DSWI_T2.Api.Data;
using DSWI_T2.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2.Api.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly CursoBDContext _context;

        public CourseRepository(CursoBDContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _context.Courses
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
