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

        public async Task<Student> RegistrarEstudianteAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            return student;
        }
    }
}