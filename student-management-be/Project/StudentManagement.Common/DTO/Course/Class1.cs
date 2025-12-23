namespace StudentManagement.Common.DTOs
{
    public class CourseCreateDTO
    {
        public string CourseName { get; set; } = null!;
        public int DepartmentId { get; set; }
    }

    public class CourseUpdateDTO
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = null!;
        public int DepartmentId { get; set; }
    }

    public class CourseResponseDTO
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = null!;
        public int DepartmentId { get; set; }
     public string DepartmentName { get; set; } = null!;
    }
}
