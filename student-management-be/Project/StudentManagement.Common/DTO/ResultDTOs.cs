namespace StudentManagement.Common.DTOs
{
    public class ResultCreateDTO
    {
        public int EnrollmentId { get; set; }
        public decimal? MarksObtained { get; set; }
        public string? Grade { get; set; }
    }

    public class ResultUpdateDTO
    {
        public int ResultId { get; set; }
        public int EnrollmentId { get; set; }
        public decimal? MarksObtained { get; set; }
        public string? Grade { get; set; }
    }

    public class ResultResponseDTO
    {
        public int ResultId { get; set; }

        public string StudentName { get; set; } = null!;
        public string CourseName { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        public int EnrollmentId { get; set; }
        public decimal? MarksObtained { get; set; }
        public string? Grade { get; set; }
    }
}
