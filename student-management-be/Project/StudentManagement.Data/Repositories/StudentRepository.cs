using Microsoft.EntityFrameworkCore;
using StudentManagement.Data.Context;
using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Data.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly StudentDbContext _context;

        public StudentRepository(StudentDbContext context)
        {
            _context = context;
        }

        //public async Task<List<Student>> GetAllAsync()
        //{
        //    return await _context.Students.ToListAsync();
        //}

        //public async Task<Student?> GetByIdAsync(int id)
        //{
        //    return await _context.Students
        //        .FirstOrDefaultAsync(s => s.StudentId == id);
        //}

        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students
                .Include(s => s.Department)
                .ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.StudentId == id);
        }


        public async Task<Student?> GetByEmailAsync(string email)
        {
            return await _context.Students
                .FirstOrDefaultAsync(s => s.Email == email);
        }

        public async Task<Student?> GetByEnrollmentNumberAsync(string enrollmentNumber)
        {
            return await _context.Students
                .FirstOrDefaultAsync(s => s.EnrollMentNumber == enrollmentNumber);
        }

        public async Task<Student> AddAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student> UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return false;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
