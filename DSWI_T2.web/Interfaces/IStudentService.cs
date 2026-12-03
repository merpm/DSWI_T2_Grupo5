using DSWI_T2.web.Models;

namespace DSWI_T2.Web.Interfaces
{
    public interface IStudentService
    {
        Task<Student> RegistrarEstudianteAsync(
            Student student, List<int> courseIds);
    }
}