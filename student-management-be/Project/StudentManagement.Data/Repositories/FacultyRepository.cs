using Microsoft.EntityFrameworkCore;
using StudentManagement.Data.Context;
using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Data.Repositories
{
    public class FacultyRepository : IFacultyRepository
    {
        private readonly StudentDbContext _context;

        public FacultyRepository(StudentDbContext context)
        {
            _context = context;
        }

        public async Task<List<Faculty>> GetAllAsync()
        {
            return await _context.Faculty.Include(f => f.Department).ToListAsync();
        }

        public async Task<Faculty?> GetByIdAsync(int id)
        {
            return await _context.Faculty.Include(f => f.Department)
                                 .FirstOrDefaultAsync(f => f.FacultyId == id);
        }



        public async Task<Faculty> AddAsync(Faculty faculty)
        {
            _context.Faculty.Add(faculty);
            await _context.SaveChangesAsync();
            return faculty;
        }

        public async Task<Faculty> UpdateAsync(Faculty faculty)
        {
            _context.Faculty.Update(faculty);
            await _context.SaveChangesAsync();
            return faculty;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var faculty = await _context.Faculty.FindAsync(id);
            if (faculty == null)
                return false;

            _context.Faculty.Remove(faculty);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
