using System;
using System.Collections.Generic;
using System.Text;

using StudentManagement.Data.Entities;

namespace StudentManagement.Data.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User> AddUserAsync(User user);
    }
}
