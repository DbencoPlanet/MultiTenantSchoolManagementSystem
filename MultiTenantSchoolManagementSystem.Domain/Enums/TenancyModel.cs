using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Domain.Enums
{
    public enum TenancyModel
    {
        Isolated = 1, // Database-per-Tenant
        Shared = 2    // Shared Database with TenantId discriminator
    }
}