using StudentManagement.Common.DTOs;

namespace StudentManagement.Business.Interfaces
{
    public interface IEnrollmentService
    {
        Task<List<EnrollmentResponseDTO>> GetAllAsync();
        Task<EnrollmentResponseDTO?> GetByIdAsync(int id);
        Task<EnrollmentResponseDTO> CreateAsync(EnrollmentCreateDTO dto);
        Task<EnrollmentResponseDTO> UpdateAsync(EnrollmentUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
