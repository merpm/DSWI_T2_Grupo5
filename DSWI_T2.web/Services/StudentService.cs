
using DSWI_T2.web.Data;
using DSWI_T2.web.Interfaces;
using DSWI_T2.web.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2.web.Services;

public class StudentService : IStudentService
{
    private readonly AppDbContext _context;

    public StudentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task RegistrarEstudianteConCursosAsync(
        Student student,
        List<int> courseIds)
    {
        var selectedIds = courseIds.Distinct().ToList();

        if (selectedIds.Count == 0)
        {
            throw new InvalidOperationException(
                "Debe seleccionar al menos un curso.");
        }

        var existingCourseIds = await _context.Courses
            .Where(c => selectedIds.Contains(c.Id))
            .Select(c => c.Id)
            .ToListAsync();

        if (existingCourseIds.Count != selectedIds.Count)
        {
            throw new InvalidOperationException(
                "Uno o más cursos seleccionados no existen.");
        }

        // Iniciar transaccion.
        using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            // 1. Insertar estudiante.
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            // 2. Insertar las relaciones con los cursos.
            var studentCourses = selectedIds.Select(courseId =>
                new StudentCourse
                {
                    StudentId = student.Id,
                    CourseId = courseId
                });

            await _context.StudentCourses.AddRangeAsync(studentCourses);
            await _context.SaveChangesAsync();

            // Confirmar ambas inserciones.
            await transaction.CommitAsync();
        }
        catch
        {
            // Revertir ambas inserciones si ocurre un error.
            await transaction.RollbackAsync();
            throw;
        }
    }
}
