using System.ComponentModel.DataAnnotations;

namespace DSWI_T2.Api.Dtos
{
    public class CreateCourseDto
    {
        [Required(ErrorMessage = "El nombre del curso es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Range(1, 30, ErrorMessage = "Los créditos deben ser mayores a cero.")]
        public int Credit { get; set; }

        [StringLength(255, ErrorMessage = "La descripción no puede superar los 255 caracteres.")]
        public string? Description { get; set; }
    }
}
