namespace StudentManagement.Data.Entities
{
    public class Result
    {
        public int ResultId { get; set; }
        public int EnrollmentId { get; set; }
        public decimal? MarksObtained { get; set; }
        public string? Grade { get; set; }

        public Enrollment Enrollment { get; set; }
    }
}
