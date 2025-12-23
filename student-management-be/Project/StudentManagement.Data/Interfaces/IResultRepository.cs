using StudentManagement.Data.Entities;

namespace StudentManagement.Data.Interfaces
{
    public interface IResultRepository
    {
        Task<List<Result>> GetAllAsync();
        Task<Result?> GetByIdAsync(int id);
        Task<Result?> GetByEnrollmentIdAsync(int enrollmentId);
        Task<Result> AddAsync(Result result);
        Task<Result> UpdateAsync(Result result);
        Task<bool> DeleteAsync(int id);
    }
}
