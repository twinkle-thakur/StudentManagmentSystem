using StudentManagement.Business.Interfaces;
using StudentManagement.Common.DTOs;
using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Business.Services
{
    public class FacultyService : IFacultyService
    {
        private readonly IFacultyRepository _repository;

        public FacultyService(IFacultyRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<FacultyResponseDTO>> GetAllAsync()
        {
            var facultyList = await _repository.GetAllAsync();

            return facultyList.Select(f => new FacultyResponseDTO
            {
                FacultyId = f.FacultyId,
                FirstName = f.FirstName,
                LastName = f.LastName,
                Email = f.Email,
                Phone = f.Phone,
                DepartmentId = f.DepartmentId,
                 DepartmentName = f.Department.DepartmentName
            }).ToList();
        }

        public async Task<FacultyResponseDTO?> GetByIdAsync(int id)
        {
            var faculty = await _repository.GetByIdAsync(id);
            if (faculty == null) return null;

            return new FacultyResponseDTO
            {
                FacultyId = faculty.FacultyId,
                FirstName = faculty.FirstName,
                LastName = faculty.LastName,
                Email = faculty.Email,
                Phone = faculty.Phone,
                DepartmentId = faculty.DepartmentId,
                DepartmentName = faculty.Department.DepartmentName

            };
        }

        public async Task<FacultyResponseDTO> CreateAsync(FacultyCreateDTO dto)
        {
            var faculty = new Faculty
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                DepartmentId = dto.DepartmentId
            };

            var result = await _repository.AddAsync(faculty);

            return new FacultyResponseDTO
            {
                FacultyId = result.FacultyId,
                FirstName = result.FirstName,
                LastName = result.LastName,
                Email = result.Email,
                Phone = result.Phone,
                DepartmentId = result.DepartmentId
            };
        }

        public async Task<FacultyResponseDTO> UpdateAsync(FacultyUpdateDTO dto)
        {
            var faculty = await _repository.GetByIdAsync(dto.FacultyId)
                ?? throw new Exception("Faculty not found");

            faculty.FirstName = dto.FirstName;
            faculty.LastName = dto.LastName;
            faculty.Email = dto.Email;
            faculty.Phone = dto.Phone;
            faculty.DepartmentId = dto.DepartmentId;

            var result = await _repository.UpdateAsync(faculty);

            return new FacultyResponseDTO
            {
                FacultyId = result.FacultyId,
                FirstName = result.FirstName,
                LastName = result.LastName,
                Email = result.Email,
                Phone = result.Phone,
                DepartmentId = result.DepartmentId
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
