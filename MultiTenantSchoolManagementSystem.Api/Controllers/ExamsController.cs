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
    public class ExamsController : ControllerBase
    {
        private readonly IRepository<Exam> _repository;

        public ExamsController(IRepository<Exam> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExamDto>>> GetAll()
        {
            var exams = await _repository.GetAllAsync();
            return Ok(exams.Select(e => new ExamDto(e.Id, e.Title, e.StartDate, e.EndDate)));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrUpdateExamDto dto)
        {
            var exam = new Exam
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate
            };
            await _repository.AddAsync(exam);
            return Ok(new ExamDto(exam.Id, exam.Title, exam.StartDate, exam.EndDate));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}