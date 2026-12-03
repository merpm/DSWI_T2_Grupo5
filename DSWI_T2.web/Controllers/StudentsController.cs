using DSWI_T2.web.Models;
using DSWI_T2.Web.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2.web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar(
            [FromBody] Student student,
            [FromQuery] List<int> courseIds)
        {
            try
            {
                var resultado = await _studentService
                    .RegistrarEstudianteAsync(student, courseIds);

                return Ok(new
                {
                    mensaje = "Estudiante y cursos registrados correctamente",
                    id = resultado.Id
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    mensaje = "Error en el registro de estudiante y cursos."
                });
            }
        }
    }
}