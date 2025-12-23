using Microsoft.EntityFrameworkCore;
using StudentManagement.Data.Context;
using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Data.Repositories
{
    public class ResultRepository : IResultRepository
    {
        private readonly StudentDbContext _context;

        public ResultRepository(StudentDbContext context)
        {
            _context = context;
        }

        //public async Task<List<Result>> GetAllAsync()
        //{
        //    return await _context.Result.ToListAsync();
        //}

        public async Task<List<Result>> GetAllAsync()
        {
            return await _context.Result
                .Include(r => r.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(r => r.Enrollment)
                    .ThenInclude(e => e.Course)
                        .ThenInclude(c => c.Department)
                .ToListAsync();
        }

        //public async Task<Result?> GetByIdAsync(int id)
        //{
        //    return await _context.Result
        //        .FirstOrDefaultAsync(r => r.ResultId == id);
        //}

        public async Task<Result?> GetByIdAsync(int id)
        {
            return await _context.Result
                .Include(r => r.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(r => r.Enrollment)
                    .ThenInclude(e => e.Course)
                        .ThenInclude(c => c.Department)
                .FirstOrDefaultAsync(r => r.ResultId == id);
        }
        public async Task<Result?> GetByEnrollmentIdAsync(int enrollmentId)
        {
            return await _context.Result
                .FirstOrDefaultAsync(r => r.EnrollmentId == enrollmentId);
        }

        public async Task<Result> AddAsync(Result result)
        {
            _context.Result.Add(result);
            await _context.SaveChangesAsync();
            return result;
        }

        public async Task<Result> UpdateAsync(Result result)
        {
            _context.Result.Update(result);
            await _context.SaveChangesAsync();
            return result;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var result = await _context.Result.FindAsync(id);
            if (result == null)
                return false;

            _context.Result.Remove(result);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
