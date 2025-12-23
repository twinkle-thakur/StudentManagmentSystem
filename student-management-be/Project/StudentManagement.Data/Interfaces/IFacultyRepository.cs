using StudentManagement.Data.Entities;

namespace StudentManagement.Data.Interfaces
{
    public interface IFacultyRepository
    {
        Task<List<Faculty>> GetAllAsync();
        Task<Faculty?> GetByIdAsync(int id);
        Task<Faculty> AddAsync(Faculty faculty);
        Task<Faculty> UpdateAsync(Faculty faculty);
        Task<bool> DeleteAsync(int id);
    }
}
