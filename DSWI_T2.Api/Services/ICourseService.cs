using DSWI_T2.Api.Dtos;

namespace DSWI_T2.Api.Services
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetAllAsync();
        Task<CourseDto?> GetByIdAsync(int id);

        /*L. YUPA*/
        Task<CourseDto> CreateAsync(CreateCourseDto dto);
        Task<CourseDto?> UpdateAsync(int id, UpdateCourseDto dto);
    }
}
