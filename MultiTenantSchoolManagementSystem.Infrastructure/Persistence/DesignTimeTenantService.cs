using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Domain.Entities;
using MultiTenantSchoolManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Infrastructure.Persistence
{
    // Mock Tenant Service for design-time
    public class DesignTimeTenantService : ITenantService
    {
        public Tenant? GetCurrentTenant()
        {
            // Return a dummy tenant configuration for the tools to use
            return new Tenant
            {
                Id = Guid.NewGuid(),
                DbProvider = "MSSQL",
                ConnectionString = "Server=.;Database=DesignTimeSchoolDb;Trusted_Connection=True;TrustServerCertificate=True;",
                Model = TenancyModel.Isolated
            };
        }
        public Task SetCurrentTenantAsync(Guid tenantId) => Task.CompletedTask;
    }

    // Factory for IsolatedSchoolDbContext
    public class IsolatedSchoolDbContextFactory : IDesignTimeDbContextFactory<IsolatedSchoolDbContext>
    {
        public IsolatedSchoolDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<IsolatedSchoolDbContext>();
            // Use a dummy connection string; it's only for schema creation, not for data access.
            optionsBuilder.UseSqlServer("Server=.;Database=DesignTimeSchoolDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new IsolatedSchoolDbContext(optionsBuilder.Options, new DesignTimeTenantService());
        }
    }

    // Factory for SharedSchoolDbContext
    public class SharedSchoolDbContextFactory : IDesignTimeDbContextFactory<SharedSchoolDbContext>
    {
        public SharedSchoolDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SharedSchoolDbContext>();
            optionsBuilder.UseSqlServer("Server=.;Database=DesignTimeSharedDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new SharedSchoolDbContext(optionsBuilder.Options, new DesignTimeTenantService());
        }
    }
}