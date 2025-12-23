using Microsoft.EntityFrameworkCore;
using StudentManagement.Data.Context;
using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Data.Repositories
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly StudentDbContext _context;

        public EnrollmentRepository(StudentDbContext context)
        {
            _context = context;
        }

        //public async Task<List<Enrollment>> GetAllAsync()
        //{
        //    return await _context.Enrollment.ToListAsync();
        //}

        //public async Task<Enrollment?> GetByIdAsync(int id)
        //{
        //    return await _context.Enrollment
        //                         .FirstOrDefaultAsync(e => e.EnrollmentId == id);
        // }

        public async Task<List<Enrollment>> GetAllAsync()
        {
            return await _context.Enrollment
                .Include(e => e.Student)
                .Include(e => e.Course)
                .ToListAsync();
        }

        public async Task<Enrollment?> GetByIdAsync(int id)
        {
            return await _context.Enrollment
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.EnrollmentId == id);
        }


        public async Task<Enrollment> AddAsync(Enrollment enrollment)
        {
            _context.Enrollment.Add(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<Enrollment> UpdateAsync(Enrollment enrollment)
        {
            _context.Enrollment.Update(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var enrollment = await _context.Enrollment.FindAsync(id);
            if (enrollment == null)
                return false;

            _context.Enrollment.Remove(enrollment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
