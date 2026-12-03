using DSWI_T2.Api.Models;

namespace DSWI_T2.Api.Repositories
{
    public interface ICourseRepository
    {
        Task<IEnumerable<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(int id);

        /*L. YUPA*/
        Task<Course> AddAsync(Course course);
        Task<Course?> UpdateAsync(int id, Course course);
    }
}
