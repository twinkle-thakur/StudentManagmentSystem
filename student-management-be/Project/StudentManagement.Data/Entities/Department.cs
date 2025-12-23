namespace StudentManagement.Data.Entities
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? DepartmentHeadId { get; set; }

        public Faculty DepartmentHead { get; set; }
        public ICollection<Faculty> Faculties { get; set; }
    }
}
