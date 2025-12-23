using StudentManagement.Business.Interfaces;
using StudentManagement.Common.DTO.Department;

using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Business.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repository;

        public DepartmentService(IDepartmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<DepartmentResponseDTO>> GetAllAsync()
        {
            var departments = await _repository.GetAllAsync();

            return departments.Select(d => new DepartmentResponseDTO
            {
                DepartmentId = d.DepartmentId,
                DepartmentName = d.DepartmentName,
                DepartmentHeadId = d.DepartmentHeadId,
                  DepartmentHeadName = d.DepartmentHead != null
            ? $"{d.DepartmentHead.FirstName} {d.DepartmentHead.LastName}"
            : null
            }).ToList();
        }

        public async Task<DepartmentResponseDTO?> GetByIdAsync(int id)
        {
            var department = await _repository.GetByIdAsync(id);
            if (department == null) return null;

            return new DepartmentResponseDTO
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                DepartmentHeadId = department.DepartmentHeadId
            };
        }

        public async Task<DepartmentResponseDTO> CreateAsync(DepartmentCreateDTO dto)
        {
            var department = new Department
            {
                DepartmentName = dto.DepartmentName,
                DepartmentHeadId = dto.DepartmentHeadId
            };

            var result = await _repository.AddAsync(department);

            return new DepartmentResponseDTO
            {
                DepartmentId = result.DepartmentId,
                DepartmentName = result.DepartmentName,
                DepartmentHeadId = result.DepartmentHeadId
            };
        }

        public async Task<DepartmentResponseDTO> UpdateAsync(DepartmentUpdateDTO dto)
        {
            var department = await _repository.GetByIdAsync(dto.DepartmentId)
                ?? throw new Exception("Department not found");

            department.DepartmentName = dto.DepartmentName;
            department.DepartmentHeadId = dto.DepartmentHeadId;

            var result = await _repository.UpdateAsync(department);

            return new DepartmentResponseDTO
            {
                DepartmentId = result.DepartmentId,
                DepartmentName = result.DepartmentName,
                DepartmentHeadId = result.DepartmentHeadId
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
