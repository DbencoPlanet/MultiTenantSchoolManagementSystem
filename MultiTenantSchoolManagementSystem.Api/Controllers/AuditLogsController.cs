using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Application.DTOs;
using MultiTenantSchoolManagementSystem.Domain.Entities;

namespace MultiTenantSchoolManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/audit-logs")]
    [Authorize] // Should have a strict policy, e.g., [Authorize(Roles = "Admin")]
    public class AuditLogsController : ControllerBase
    {
        private readonly IRepository<AuditLog> _repository;

        public AuditLogsController(IRepository<AuditLog> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuditLogDto>>> GetAuditLogs()
        {
            var logs = await _repository.GetAllAsync();
            var dtos = logs.Select(a => new AuditLogDto(a.Id, a.UserId, a.EntityType, a.ActionType, a.Timestamp, a.KeyValues, a.OldValues, a.NewValues));
            return Ok(dtos);
        }
    }
}