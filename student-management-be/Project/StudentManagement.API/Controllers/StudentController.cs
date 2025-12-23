using Microsoft.AspNetCore.Mvc;
using StudentManagement.Business.Interfaces;
using StudentManagement.Common.DTOs.Student;

namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _service.GetAllAsync();
            return Ok(students);
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _service.GetByIdAsync(id);
            if (student == null)
                return NotFound(new { message = "Student not found" });

            return Ok(student);
        }

       
        [HttpPost]
        public async Task<IActionResult> Create(StudentCreateDTO dto)
        {
            try
            {
                var student = await _service.CreateAsync(dto);
                return Ok(student);
            }
            catch (Exception ex)
            {
               
                return BadRequest(new { message = ex.Message });
            }
        }

      
        [HttpPut]
        public async Task<IActionResult> Update(StudentUpdateDTO dto)
        {
            try
            {
                var student = await _service.UpdateAsync(dto);
                return Ok(student);
            }
            catch (Exception ex)
            {
               
                return BadRequest(new { message = ex.Message });
            }
        }

      
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                if (!deleted)
                    return NotFound(new { message = "Student not found" });

                return Ok(new { message = "Student deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
