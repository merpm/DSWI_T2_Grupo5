using DSWI_T2.Api.Dtos;
using DSWI_T2.Api.Models;
using DSWI_T2.Api.Repositories;

namespace DSWI_T2.Api.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<IEnumerable<CourseDto>> GetAllAsync()
        {
            var courses = await _courseRepository.GetAllAsync();
            return courses.Select(MapToDto);
        }

        public async Task<CourseDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            var course = await _courseRepository.GetByIdAsync(id);
            return course is null ? null : MapToDto(course);
        }

        private static CourseDto MapToDto(Course course) => new()
        {
            Id = course.Id,
            Name = course.Name,
            Credit = course.Credit,
            Description = course.Description
        };


        /*L. YUPA*/
        public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
        {
            var course = new Course
            {
                Name = dto.Name.Trim(),
                Credit = dto.Credit,
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim()
            };

            var created = await _courseRepository.AddAsync(course);
            return MapToDto(created);
        }

        public async Task<CourseDto?> UpdateAsync(int id, UpdateCourseDto dto)
        {
            if (id <= 0)
            {
                return null;
            }

            var courseToUpdate = new Course
            {
                Name = dto.Name.Trim(),
                Credit = dto.Credit,
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim()
            };

            var updated = await _courseRepository.UpdateAsync(id, courseToUpdate);
            return updated is null ? null : MapToDto(updated);
        }

    }
}
