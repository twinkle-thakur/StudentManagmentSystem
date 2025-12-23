using StudentManagement.Business.Interfaces;
using StudentManagement.Common.DTOs;
using StudentManagement.Data.Entities;
using StudentManagement.Data.Interfaces;

namespace StudentManagement.Business.Services
{
    public class ResultService : IResultService
    {
        private readonly IResultRepository _repository;

        public ResultService(IResultRepository repository)
        {
            _repository = repository;
        }

        //public async Task<List<ResultResponseDTO>> GetAllAsync()
        //{
        //    var results = await _repository.GetAllAsync();

        //    return results.Select(r => new ResultResponseDTO
        //    {
        //        ResultId = r.ResultId,
        //        EnrollmentId = r.EnrollmentId,
        //        MarksObtained = r.MarksObtained,
        //        Grade = r.Grade
        //    }).ToList();
        //}


        public async Task<List<ResultResponseDTO>> GetAllAsync()
        {
            var results = await _repository.GetAllAsync();

            return results.Select(r => new ResultResponseDTO
            {
                ResultId = r.ResultId,
                StudentName = r.Enrollment.Student.FirstName + " " + r.Enrollment.Student.LastName,
                CourseName = r.Enrollment.Course.CourseName,
                EnrollmentId = r.EnrollmentId,
                DepartmentName = r.Enrollment.Course.Department.DepartmentName,
                MarksObtained = r.MarksObtained,
                Grade = r.Grade
            }).ToList();
        }

        //public async Task<ResultResponseDTO?> GetByIdAsync(int id)
        //{
        //    var result = await _repository.GetByIdAsync(id);
        //    if (result == null) return null;

        //    return new ResultResponseDTO
        //    {
        //        ResultId = result.ResultId,
        //        EnrollmentId = result.EnrollmentId,
        //        MarksObtained = result.MarksObtained,
        //        Grade = result.Grade
        //    };
        // }

        public async Task<ResultResponseDTO?> GetByIdAsync(int id)
        {
            var r = await _repository.GetByIdAsync(id);
            if (r == null) return null;

            return new ResultResponseDTO
            {
                ResultId = r.ResultId,
                StudentName = r.Enrollment.Student.FirstName + " " + r.Enrollment.Student.LastName,
                CourseName = r.Enrollment.Course.CourseName,
                EnrollmentId = r.EnrollmentId,
                DepartmentName = r.Enrollment.Course.Department.DepartmentName,
                MarksObtained = r.MarksObtained,
                Grade = r.Grade
            };
        }

        public async Task<ResultResponseDTO> CreateAsync(ResultCreateDTO dto)
        {
            var existing = await _repository.GetByEnrollmentIdAsync(dto.EnrollmentId);
            if (existing != null)
                throw new Exception("Result already exists for this enrollment");

            var result = new Result
            {
                EnrollmentId = dto.EnrollmentId,
                MarksObtained = (decimal)dto.MarksObtained,
                Grade = dto.Grade
            };

            var saved = await _repository.AddAsync(result);

            return new ResultResponseDTO
            {
                ResultId = saved.ResultId,
                EnrollmentId = saved.EnrollmentId,
                MarksObtained = saved.MarksObtained,
                Grade = saved.Grade
            };
        }

        public async Task<ResultResponseDTO> UpdateAsync(ResultUpdateDTO dto)
        {
            var result = await _repository.GetByIdAsync(dto.ResultId)
                ?? throw new Exception("Result not found");

            result.EnrollmentId = dto.EnrollmentId;
            result.MarksObtained = (decimal)dto.MarksObtained;
            result.Grade = dto.Grade;

            var updated = await _repository.UpdateAsync(result);

            return new ResultResponseDTO
            {
                ResultId = updated.ResultId,
                EnrollmentId = updated.EnrollmentId,
                MarksObtained = updated.MarksObtained,
                Grade = updated.Grade
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
