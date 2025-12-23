// StudentManagement.Business/Services/UserService.cs
using StudentManagement.Business.Interfaces;
using StudentManagement.Common.DTOs.Student;


using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Business.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Register user
        public async Task<UserResponseDTO> RegisterAsync(UserRegisterDTO dto)
        {
            var existing = await _userRepository.GetByUsernameAsync(dto.Username);
            if (existing != null)
                throw new Exception("Username already exists!");

            var user = new User
            {
                Username = dto.Username,
                Password = dto.Password, // store plain text
                Role = dto.Role
            };

            var addedUser = await _userRepository.AddUserAsync(user);

            return new UserResponseDTO
            {
                UserId = addedUser.UserId,
                Username = addedUser.Username,
                Role = addedUser.Role
            };
        }

        // Login user
        public async Task<UserResponseDTO> LoginAsync(UserLoginDTO dto)
        {
            var user = await _userRepository.GetByUsernameAsync(dto.Username);
            if (user == null || user.Password != dto.Password)
                throw new Exception("Invalid credentials!");

            return new UserResponseDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Role = user.Role
            };
        }
    }
}
