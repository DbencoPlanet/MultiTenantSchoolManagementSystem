using MultiTenantSchoolManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Application.DTOs
{
    public record AuditLogDto(Guid Id, Guid UserId, string EntityType, AuditType ActionType, DateTime Timestamp, string KeyValues, string? OldValues, string? NewValues);
}