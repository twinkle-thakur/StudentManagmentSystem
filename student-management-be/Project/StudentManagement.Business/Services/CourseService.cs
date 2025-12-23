using StudentManagement.Business.Interfaces;
using StudentManagement.Common.DTOs;
using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Business.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repository;

        public CourseService(ICourseRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CourseResponseDTO>> GetAllAsync()
        {
            var courses = await _repository.GetAllAsync();

            return courses.Select(c => new CourseResponseDTO
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                DepartmentId = c.DepartmentId,
                DepartmentName = c.Department.DepartmentName
            }).ToList();
        }

        public async Task<CourseResponseDTO?> GetByIdAsync(int id)
        {
            var course = await _repository.GetByIdAsync(id);
            if (course == null) return null;

            return new CourseResponseDTO
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                DepartmentId = course.DepartmentId,
                DepartmentName = course.Department.DepartmentName
            };
        }

        public async Task<CourseResponseDTO> CreateAsync(CourseCreateDTO dto)
        {
            var course = new Course
            {
                CourseName = dto.CourseName,
                DepartmentId = dto.DepartmentId
            };

            var result = await _repository.AddAsync(course);

            return new CourseResponseDTO
            {
                CourseId = result.CourseId,
                CourseName = result.CourseName,
                DepartmentId = result.DepartmentId
            };
        }

        public async Task<CourseResponseDTO> UpdateAsync(CourseUpdateDTO dto)
        {
            var course = await _repository.GetByIdAsync(dto.CourseId)
                ?? throw new Exception("Course not found");

            course.CourseName = dto.CourseName;
            course.DepartmentId = dto.DepartmentId;

            var result = await _repository.UpdateAsync(course);

            return new CourseResponseDTO
            {
                CourseId = result.CourseId,
                CourseName = result.CourseName,
                DepartmentId = result.DepartmentId
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
