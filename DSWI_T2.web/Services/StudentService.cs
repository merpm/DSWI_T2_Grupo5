using DSWI_T2.web.Data;
using DSWI_T2.web.Models;
using DSWI_T2.Web.Interfaces;

namespace DSWI_T2.web.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Student> RegistrarEstudianteAsync(
            Student student, List<int> courseIds)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Registrar estudiante
                await _context.Students.AddAsync(student);
                await _context.SaveChangesAsync();

                // Registrar los cursos seleccionados
                foreach (int courseId in courseIds)
                {
                    var studentCourse = new StudentCourse
                    {
                        StudentId = student.Id,
                        CourseId = courseId
                    };

                    await _context.StudentCourses.AddAsync(studentCourse);
                }

                await _context.SaveChangesAsync();

                // Confirmar las operaciones
                await transaction.CommitAsync();

                return student;
            }
            catch
            {
                // Revertir las operaciones si ocurre un error
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}