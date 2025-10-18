using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Application.DTOs;
using MultiTenantSchoolManagementSystem.Domain.Entities;

namespace MultiTenantSchoolManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TeachersController : ControllerBase
    {
        private readonly IRepository<Teacher> _repository;

        public TeachersController(IRepository<Teacher> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeacherDto>>> GetAll()
        {
            var teachers = await _repository.GetAllAsync();
            return Ok(teachers.Select(t => new TeacherDto(t.Id, t.FirstName, t.LastName, t.EmployeeId, t.Qualification)));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TeacherDto>> GetById(Guid id)
        {
            var teacher = await _repository.GetByIdAsync(id);
            if (teacher == null) return NotFound();
            return Ok(new TeacherDto(teacher.Id, teacher.FirstName, teacher.LastName, teacher.EmployeeId, teacher.Qualification));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrUpdateTeacherDto dto)
        {
            var teacher = new Teacher
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                EmployeeId = dto.EmployeeId,
                Qualification = dto.Qualification
            };
            await _repository.AddAsync(teacher);
            return CreatedAtAction(nameof(GetById), new { id = teacher.Id }, teacher);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, CreateOrUpdateTeacherDto dto)
        {
            var teacher = await _repository.GetByIdAsync(id);
            if (teacher == null) return NotFound();

            teacher.FirstName = dto.FirstName;
            teacher.LastName = dto.LastName;
            teacher.EmployeeId = dto.EmployeeId;
            teacher.Qualification = dto.Qualification;

            await _repository.UpdateAsync(teacher);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}