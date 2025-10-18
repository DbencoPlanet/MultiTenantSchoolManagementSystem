using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Application.DTOs;
using MultiTenantSchoolManagementSystem.Domain.Entities;

namespace MultiTenantSchoolManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Requires a valid JWT to access
    public class StudentsController : ControllerBase
    {
        private readonly IRepository<Student> _repository;

        public StudentsController(IRepository<Student> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetAll()
        {
            var students = await _repository.GetAllAsync();
            return Ok(students.Select(s => new StudentDto(s.Id, s.FirstName, s.LastName, s.DateOfBirth, s.AdmissionNumber, s.SchoolClassId)));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetById(Guid id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null) return NotFound();
            return Ok(new StudentDto(student.Id, student.FirstName, student.LastName, student.DateOfBirth, student.AdmissionNumber, student.SchoolClassId));
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateOrUpdateStudentDto dto)
        {
            var student = new Student
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                AdmissionNumber = dto.AdmissionNumber
            };
            await _repository.AddAsync(student);
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, CreateOrUpdateStudentDto dto)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null) return NotFound();

            student.FirstName = dto.FirstName;
            student.LastName = dto.LastName;
            student.DateOfBirth = dto.DateOfBirth;
            student.AdmissionNumber = dto.AdmissionNumber;

            await _repository.UpdateAsync(student);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null) return NotFound();

            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
