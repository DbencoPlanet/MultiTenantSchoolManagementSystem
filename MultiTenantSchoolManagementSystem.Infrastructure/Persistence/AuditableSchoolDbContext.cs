using Microsoft.EntityFrameworkCore;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Infrastructure.Persistence
{
    // This new base class centralizes the TenantId stamping logic.
    public abstract class AuditableSchoolDbContext : SchoolDbContextBase
    {
        private readonly ITenantService _tenantService;
        protected AuditableSchoolDbContext(DbContextOptions options, ITenantService tenantService) : base(options)
        {
            _tenantService = tenantService;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var tenantId = _tenantService.GetCurrentTenant()?.Id;
            if (tenantId == null) throw new InvalidOperationException("Could not determine TenantId for saving changes.");

            foreach (var entry in ChangeTracker.Entries<BaseEntity>().Where(e => e.State == EntityState.Added))
            {
                entry.Entity.TenantId = tenantId.Value;
            }
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}