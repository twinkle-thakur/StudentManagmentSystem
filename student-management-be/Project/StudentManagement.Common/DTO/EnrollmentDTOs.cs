namespace StudentManagement.Common.DTOs
{
    public class EnrollmentCreateDTO
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
    }

    public class EnrollmentUpdateDTO
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
    }

    public class EnrollmentResponseDTO
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public string StudentName { get; set; } = null!;
        public string CourseName { get; set; } = null!;
    }
}
