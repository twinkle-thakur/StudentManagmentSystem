using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagement.Common.DTO.Department
{
    public class DepartmentCreateDTO
    {
        public string DepartmentName { get; set; } = null!;
        public int? DepartmentHeadId { get; set; }
    }

    public class DepartmentUpdateDTO
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
        public int? DepartmentHeadId { get; set; }
    }

    public class DepartmentResponseDTO
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
        public int? DepartmentHeadId { get; set; }
        public string? DepartmentHeadName { get; set; }
    }
}

