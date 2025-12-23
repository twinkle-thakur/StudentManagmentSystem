using StudentManagement.Common.DTOs;

namespace StudentManagement.Business.Interfaces
{
    public interface IResultService
    {
        Task<List<ResultResponseDTO>> GetAllAsync();
        Task<ResultResponseDTO?> GetByIdAsync(int id);
        Task<ResultResponseDTO> CreateAsync(ResultCreateDTO dto);
        Task<ResultResponseDTO> UpdateAsync(ResultUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
