using Microsoft.EntityFrameworkCore;
using StudentManagement.Data.Context;
using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Data.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly StudentDbContext _context;

        public DepartmentRepository(StudentDbContext context)
        {
            _context = context;
        }

        //public async Task<List<Department>> GetAllAsync()
        //{
        //    return await _context.Departments.ToListAsync();
        //}

        //public async Task<Department?> GetByIdAsync(int id)
        //{
        //    return await _context.Departments
        //                         .FirstOrDefaultAsync(d => d.DepartmentId == id);
        //}

        public async Task<List<Department>> GetAllAsync()
        {
            return await _context.Departments
                .Include(d => d.DepartmentHead)
                .ToListAsync();
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            return await _context.Departments
                .Include(d => d.DepartmentHead)
                .FirstOrDefaultAsync(d => d.DepartmentId == id);
        }


        public async Task<Department> AddAsync(Department department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            return department;
        }

        public async Task<Department> UpdateAsync(Department department)
        {
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
            return department;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
                return false;

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
