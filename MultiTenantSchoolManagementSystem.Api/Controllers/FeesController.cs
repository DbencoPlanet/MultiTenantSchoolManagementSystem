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
    public class FeesController : ControllerBase
    {
        private readonly IRepository<Fee> _repository;

        public FeesController(IRepository<Fee> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FeeDto>>> GetAll()
        {
            var fees = await _repository.GetAllAsync();
            return Ok(fees.Select(f => new FeeDto(f.Id, f.FeeType, f.Amount, f.DueDate)));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrUpdateFeeDto dto)
        {
            var fee = new Fee
            {
                Id = Guid.NewGuid(),
                FeeType = dto.FeeType,
                Amount = dto.Amount,
                DueDate = dto.DueDate
            };
            await _repository.AddAsync(fee);
            return Ok(new FeeDto(fee.Id, fee.FeeType, fee.Amount, fee.DueDate));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
