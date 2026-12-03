using DSWI_T2.Api.Dtos;
using DSWI_T2.Api.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    // api/courses //
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetAll()
    {
        var courses = await _courseService.GetAllAsync();
        return Ok(courses);
    }

    // api/courses/{id} //
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseDto>> GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "El ID del curso debe ser mayor que cero." });
        }

        var course = await _courseService.GetByIdAsync(id);
        if (course is null)
        {
            return NotFound(new { message = $"Curso con ID {id} no encontrado." });
        }

        return Ok(course);
    }

    /*L. YUPA*/
    // api/courses //
    [HttpPost]
    public async Task<ActionResult<CourseDto>> Create([FromBody] CreateCourseDto dto)
    {
        var created = await _courseService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // api/courses/{id} //
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CourseDto>> Update(int id, [FromBody] UpdateCourseDto dto)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "El ID del curso debe ser mayor que cero." });
        }

        var updated = await _courseService.UpdateAsync(id, dto);
        if (updated is null)
        {
            return NotFound(new { message = $"Curso con ID {id} no encontrado." });
        }

        return Ok(updated);
    }

}