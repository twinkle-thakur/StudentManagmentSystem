using StudentManagement.Common.DTOs.Student;


namespace StudentManagement.Business.Interfaces
{
    public interface IStudentService
    {
        Task<List<StudentResponseDTO>> GetAllAsync();
        Task<StudentResponseDTO?> GetByIdAsync(int id);
        Task<StudentResponseDTO> CreateAsync(StudentCreateDTO dto);
        Task<StudentResponseDTO> UpdateAsync(StudentUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
