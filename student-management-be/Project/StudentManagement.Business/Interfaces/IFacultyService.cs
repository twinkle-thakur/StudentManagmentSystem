using StudentManagement.Common.DTOs;

namespace StudentManagement.Business.Interfaces
{
    public interface IFacultyService
    {
        Task<List<FacultyResponseDTO>> GetAllAsync();
        Task<FacultyResponseDTO?> GetByIdAsync(int id);
        Task<FacultyResponseDTO> CreateAsync(FacultyCreateDTO dto);
        Task<FacultyResponseDTO> UpdateAsync(FacultyUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
