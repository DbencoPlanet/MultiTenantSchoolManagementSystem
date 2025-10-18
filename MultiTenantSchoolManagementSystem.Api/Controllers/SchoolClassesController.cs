using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Application.DTOs;
using MultiTenantSchoolManagementSystem.Domain.Entities;

namespace MultiTenantSchoolManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/classes")]
    [Authorize]
    public class SchoolClassesController : ControllerBase
    {
        private readonly IRepository<SchoolClass> _repository;

        public SchoolClassesController(IRepository<SchoolClass> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SchoolClassDto>>> GetAll()
        {
            var items = await _repository.GetAllAsync();
            return Ok(items.Select(s => new SchoolClassDto(s.Id, s.Name, s.Year)));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrUpdateSchoolClassDto dto)
        {
            var schoolClass = new SchoolClass { Id = Guid.NewGuid(), Name = dto.Name, Year = dto.Year };
            await _repository.AddAsync(schoolClass);
            return Ok(schoolClass);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}