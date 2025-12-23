using StudentManagement.Common.DTO.Department;


namespace StudentManagement.Business.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<DepartmentResponseDTO>> GetAllAsync();
        Task<DepartmentResponseDTO?> GetByIdAsync(int id);
        Task<DepartmentResponseDTO> CreateAsync(DepartmentCreateDTO dto);
        Task<DepartmentResponseDTO> UpdateAsync(DepartmentUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
