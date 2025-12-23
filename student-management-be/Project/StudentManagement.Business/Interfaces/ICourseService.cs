using StudentManagement.Common.DTOs;

namespace StudentManagement.Business.Interfaces
{
    public interface ICourseService
    {
        Task<List<CourseResponseDTO>> GetAllAsync();
        Task<CourseResponseDTO?> GetByIdAsync(int id);
        Task<CourseResponseDTO> CreateAsync(CourseCreateDTO dto);
        Task<CourseResponseDTO> UpdateAsync(CourseUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
