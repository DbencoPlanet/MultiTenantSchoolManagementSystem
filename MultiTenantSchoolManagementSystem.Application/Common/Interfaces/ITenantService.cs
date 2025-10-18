using MultiTenantSchoolManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Application.Common.Interfaces
{
    public interface ITenantService
    {
        Tenant? GetCurrentTenant();
        Task SetCurrentTenantAsync(Guid tenantId);
    }
}