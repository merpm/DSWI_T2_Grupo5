
using DSWI_T2.web.Data;
using DSWI_T2.web.Interfaces;
using DSWI_T2.web.Models;
using DSWI_T2.web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2.web.Controllers;

public class StudentsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IStudentService _studentService;

    public StudentsController(
        AppDbContext context,
        IStudentService studentService)
    {
        _context = context;
        _studentService = studentService;
    }

    // Mostrar formulario y cursos disponibles.
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new StudentCreateViewModel
        {
            Courses = await _context.Courses
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync()
        };

        return View(model);
    }

    // Recibir datos e insertar estudiante y cursos.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        StudentCreateViewModel model)
    {
        model.Courses = await _context.Courses
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        if (!ModelState.IsValid)
            return View(model);

        var student = new Student
        {
            Name = model.Name.Trim(),
            DateOfBirth = model.DateOfBirth!.Value,
            Email = model.Email.Trim()
        };

        try
        {
            await _studentService.RegistrarEstudianteConCursosAsync(
                student,
                model.SelectedCourseIds);

            TempData["Success"] =
                "Estudiante y cursos registrados correctamente.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "No se pudo guardar. Verifique que el correo no esté registrado.");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var students = await _context.Students
            .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        return View(students);
    }

    // Registro mediante Postman.
    [HttpPost("api/students/registrar")]
    public async Task<IActionResult> Registrar(
        [FromBody] Student student,
        [FromQuery] List<int> courseIds)
    {
        try
        {
            await _studentService
                .RegistrarEstudianteConCursosAsync(student, courseIds);

            return Ok(new
            {
                mensaje = "Estudiante y cursos registrados correctamente",
                id = student.Id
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