using DSWI_T2.web.Models;

namespace DSWI_T2.web.Interfaces;

public interface IStudentService
{
    Task RegistrarEstudianteConCursosAsync(
        Student student,
        List<int> courseIds);
}