using StudentManagement.Business.Interfaces;
using StudentManagement.Common.DTOs;
using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Business.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _repository;

        public EnrollmentService(IEnrollmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EnrollmentResponseDTO>> GetAllAsync()
        {
            var enrollments = await _repository.GetAllAsync();

            return enrollments.Select(e => new EnrollmentResponseDTO
            {
                EnrollmentId = e.EnrollmentId,
                //StudentId = e.StudentId,
                //CourseId = e.CourseId
                StudentName = $"{e.Student.FirstName} {e.Student.LastName}",
                CourseName = e.Course.CourseName
            }).ToList();
        }

        public async Task<EnrollmentResponseDTO?> GetByIdAsync(int id)
        {
            var enrollment = await _repository.GetByIdAsync(id);
            if (enrollment == null) return null;

            return new EnrollmentResponseDTO
            {
                EnrollmentId = enrollment.EnrollmentId,
                //StudentId = enrollment.StudentId,
                //CourseId = enrollment.CourseId,
                StudentName = $"{enrollment.Student.FirstName} {enrollment.Student.LastName}",
                CourseName = enrollment.Course.CourseName
            };
        }

        public async Task<EnrollmentResponseDTO> CreateAsync(EnrollmentCreateDTO dto)
        {
            var enrollment = new Enrollment
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId
            };

            var result = await _repository.AddAsync(enrollment);

            return new EnrollmentResponseDTO
            {
                EnrollmentId = result.EnrollmentId,
                StudentId = result.StudentId,
                CourseId = result.CourseId
            };
        }

        public async Task<EnrollmentResponseDTO> UpdateAsync(EnrollmentUpdateDTO dto)
        {
            var enrollment = await _repository.GetByIdAsync(dto.EnrollmentId)
                ?? throw new Exception("Enrollment not found");

            enrollment.StudentId = dto.StudentId;
            enrollment.CourseId = dto.CourseId;

            var result = await _repository.UpdateAsync(enrollment);

            return new EnrollmentResponseDTO
            {
                EnrollmentId = result.EnrollmentId,
                StudentId = result.StudentId,
                CourseId = result.CourseId
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
