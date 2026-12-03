namespace DSWI_T2.Api.Dtos
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Credit { get; set; }
        public string? Description { get; set; }
    }
}
