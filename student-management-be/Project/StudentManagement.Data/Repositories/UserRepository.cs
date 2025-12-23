using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data.Context;


namespace StudentManagement.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly StudentDbContext _context;
        public UserRepository(StudentDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User> AddUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
