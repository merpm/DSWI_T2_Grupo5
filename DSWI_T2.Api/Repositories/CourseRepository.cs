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

        /*L. YUPA*/
        public async Task<Course> AddAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<Course?> UpdateAsync(int id, Course course)
        {
            var existingCourse = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (existingCourse is null)
            {
                return null;
            }

            existingCourse.Name = course.Name;
            existingCourse.Credit = course.Credit;
            existingCourse.Description = course.Description;

            await _context.SaveChangesAsync();
            return existingCourse;
        }
    }
}
