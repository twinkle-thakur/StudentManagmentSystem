using StudentManagement.Common.DTOs.Student;


namespace StudentManagement.Business.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDTO> RegisterAsync(UserRegisterDTO dto);
        Task<UserResponseDTO> LoginAsync(UserLoginDTO dto);
    }
}