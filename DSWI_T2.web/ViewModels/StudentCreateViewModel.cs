
using System.ComponentModel.DataAnnotations;
using DSWI_T2.web.Models;

namespace DSWI_T2.web.ViewModels;

public class StudentCreateViewModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [DataType(DataType.Date)]
    public DateOnly? DateOfBirth { get; set; }

    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debe seleccionar al menos un curso.")]
    [MinLength(1, ErrorMessage = "Seleccione al menos un curso.")]
    public List<int> SelectedCourseIds { get; set; } = [];

    // Cursos disponibles para mostrar en la vista.
    public List<Course> Courses { get; set; } = [];
}
