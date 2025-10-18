using Microsoft.EntityFrameworkCore;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Infrastructure.Persistence
{
    public class IsolatedSchoolDbContext : AuditableSchoolDbContext
    {
        public IsolatedSchoolDbContext(DbContextOptions<IsolatedSchoolDbContext> options, ITenantService tenantService)
            : base(options, tenantService) { }
    }
}