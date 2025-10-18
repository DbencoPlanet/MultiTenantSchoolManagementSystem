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
    public class SubjectsController : ControllerBase
    {
        private readonly IRepository<Subject> _repository;

        public SubjectsController(IRepository<Subject> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SubjectDto>>> GetAll()
        {
            var items = await _repository.GetAllAsync();
            return Ok(items.Select(s => new SubjectDto(s.Id, s.Name, s.Code)));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrUpdateSubjectDto dto)
        {
            var subject = new Subject { Id = Guid.NewGuid(), Name = dto.Name, Code = dto.Code };
            await _repository.AddAsync(subject);
            return Ok(subject);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
