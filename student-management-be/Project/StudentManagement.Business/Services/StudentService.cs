using StudentManagement.Business.Interfaces;
using StudentManagement.Common.DTOs.Student;

using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Business.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<StudentResponseDTO>> GetAllAsync()
        {
            var students = await _repository.GetAllAsync();

            return students.Select(s => new StudentResponseDTO
            {
                StudentId = s.StudentId,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                EnrollMentNumber = s.EnrollMentNumber,
                Phone = s.Phone,
                DOB = s.DOB,
                Gender = s.Gender,
                Address = s.Address,
                DepartmentId = s.DepartmentId,
                DepartmentName = s.Department.DepartmentName
            }).ToList();
        }

        public async Task<StudentResponseDTO?> GetByIdAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null) return null;

            return new StudentResponseDTO
            {
                StudentId = student.StudentId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                EnrollMentNumber = student.EnrollMentNumber,
                Phone = student.Phone,
                DOB = student.DOB,
                Gender = student.Gender,
                Address = student.Address,
                DepartmentId = student.DepartmentId
            };
        }

        public async Task<StudentResponseDTO> CreateAsync(StudentCreateDTO dto)
        {
            if (await _repository.GetByEmailAsync(dto.Email) != null)
                throw new Exception("Email already exists");

            if (await _repository.GetByEnrollmentNumberAsync(dto.EnrollMentNumber) != null)
                throw new Exception("Enrollment number already exists");

            var student = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                EnrollMentNumber = dto.EnrollMentNumber,
                Phone = dto.Phone,
                DOB = dto.DOB,
                Gender = dto.Gender,
                Address = dto.Address,
                DepartmentId = dto.DepartmentId
            };

            var saved = await _repository.AddAsync(student);

            return new StudentResponseDTO
            {
                StudentId = saved.StudentId,
                FirstName = saved.FirstName,
                LastName = saved.LastName,
                Email = saved.Email,
                EnrollMentNumber = saved.EnrollMentNumber,
                Phone = saved.Phone,
                DOB = saved.DOB,
                Gender = saved.Gender,
                Address = saved.Address,
                DepartmentId = saved.DepartmentId
            };
        }

        public async Task<StudentResponseDTO> UpdateAsync(StudentUpdateDTO dto)
        {
            var student = await _repository.GetByIdAsync(dto.StudentId)
                ?? throw new Exception("Student not found");

            student.FirstName = dto.FirstName;
            student.LastName = dto.LastName;
            student.Email = dto.Email;
            student.EnrollMentNumber = dto.EnrollMentNumber;
            student.Phone = dto.Phone;
            student.DOB = dto.DOB;
            student.Gender = dto.Gender;
            student.Address = dto.Address;
            student.DepartmentId = dto.DepartmentId;

            var updated = await _repository.UpdateAsync(student);

            return new StudentResponseDTO
            {
                StudentId = updated.StudentId,
                FirstName = updated.FirstName,
                LastName = updated.LastName,
                Email = updated.Email,
                EnrollMentNumber = updated.EnrollMentNumber,
                Phone = updated.Phone,
                DOB = updated.DOB,
                Gender = updated.Gender,
                Address = updated.Address,
                DepartmentId = updated.DepartmentId
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
