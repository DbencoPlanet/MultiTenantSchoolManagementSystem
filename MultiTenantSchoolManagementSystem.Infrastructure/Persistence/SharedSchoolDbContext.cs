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
    public class SharedSchoolDbContext : AuditableSchoolDbContext
    {
        private readonly Guid _tenantId;

        public SharedSchoolDbContext(DbContextOptions<SharedSchoolDbContext> options, ITenantService tenantService)
            : base(options, tenantService)
        {
            var tenant = tenantService.GetCurrentTenant();
            if (tenant == null) throw new InvalidOperationException("Tenant could not be resolved for SharedDbContext.");
            _tenantId = tenant.Id;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasQueryFilter(e => e.TenantId == _tenantId);
            modelBuilder.Entity<Role>().HasQueryFilter(e => e.TenantId == _tenantId);
            modelBuilder.Entity<Student>().HasQueryFilter(e => e.TenantId == _tenantId);
            modelBuilder.Entity<Teacher>().HasQueryFilter(e => e.TenantId == _tenantId);
            modelBuilder.Entity<Subject>().HasQueryFilter(e => e.TenantId == _tenantId);
            modelBuilder.Entity<SchoolClass>().HasQueryFilter(e => e.TenantId == _tenantId);
            modelBuilder.Entity<Exam>().HasQueryFilter(e => e.TenantId == _tenantId);
            modelBuilder.Entity<Fee>().HasQueryFilter(e => e.TenantId == _tenantId);
            modelBuilder.Entity<AuditLog>().HasQueryFilter(e => e.TenantId == _tenantId);
        }
    }
}