using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Infrastructure.Persistence
{
    public class TenantDbContextFactory : ITenantDbContextFactory
    {
        private readonly ITenantService _tenantService;
        private readonly IConfiguration _configuration;
        private readonly IServiceProvider _serviceProvider;

        public TenantDbContextFactory(ITenantService tenantService, IConfiguration configuration, IServiceProvider serviceProvider)
        {
            _tenantService = tenantService;
            _configuration = configuration;
            _serviceProvider = serviceProvider;
        }

        public DbContext CreateDbContext()
        {
            var tenant = _tenantService.GetCurrentTenant();
            if (tenant == null)
            {
                throw new InvalidOperationException("Tenant context not available.");
            }

            if (tenant.Model == TenancyModel.Shared)
            {
                // For shared tenants, use the default connection string from appsettings.json
                var optionsBuilder = new DbContextOptionsBuilder<SharedSchoolDbContext>();
                var connectionString = _configuration.GetConnectionString("DefaultSharedDatabase");
                optionsBuilder.UseSqlServer(connectionString); // Assuming shared DB is MSSQL
                return new SharedSchoolDbContext(optionsBuilder.Options, _tenantService);
            }
            else // TenancyModel.Isolated
            {
                // For isolated tenants, use their specific connection string
                var optionsBuilder = new DbContextOptionsBuilder<IsolatedSchoolDbContext>();
                if (string.IsNullOrEmpty(tenant.ConnectionString)) throw new InvalidOperationException("Isolated tenant has no connection string.");

                switch (tenant.DbProvider.ToUpper())
                {
                    case "MSSQL":
                        optionsBuilder.UseSqlServer(tenant.ConnectionString);
                        break;
                    case "MYSQL":
                        optionsBuilder.UseMySql(tenant.ConnectionString, ServerVersion.AutoDetect(tenant.ConnectionString));
                        break;
                    case "POSTGRESQL":
                        optionsBuilder.UseNpgsql(tenant.ConnectionString);
                        break;
                    case "ORACLE":
                        optionsBuilder.UseOracle(tenant.ConnectionString);
                        break;
                    case "SQLITE":
                        optionsBuilder.UseSqlite(tenant.ConnectionString);
                        break;
                    default:
                        throw new NotSupportedException($"Provider {tenant.DbProvider} is not supported for isolated tenants.");
                }
                return new IsolatedSchoolDbContext(optionsBuilder.Options, _tenantService);
            }
        }
    }

}