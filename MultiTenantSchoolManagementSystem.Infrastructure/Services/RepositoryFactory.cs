using Microsoft.Extensions.DependencyInjection;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Domain.Entities;
using MultiTenantSchoolManagementSystem.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Infrastructure.Services
{
    public class RepositoryFactory : IRepositoryFactory
    {
        private readonly ITenantService _tenantService;
        private readonly IServiceProvider _serviceProvider;

        public RepositoryFactory(ITenantService tenantService, IServiceProvider serviceProvider)
        {
            _tenantService = tenantService;
            _serviceProvider = serviceProvider;
        }

        public IRepository<T> GetRepository<T>() where T : BaseEntity
        {
            var tenant = _tenantService.GetCurrentTenant();
            if (tenant == null)
            {
                throw new InvalidOperationException("Tenant context is not available.");
            }

            return tenant.DbProvider.ToUpper() switch
            {
                "MSSQL" or "POSTGRESQL" or "MYSQL" or "ORACLE" or "SQLITE" =>
                    _serviceProvider.GetRequiredService<Repository<T>>(),
                "MONGODB" =>
                    _serviceProvider.GetRequiredService<MongoRepository<T>>(),
                "FIRESTORE" =>
                    _serviceProvider.GetRequiredService<FirestoreRepository<T>>(),
                _ => throw new NotSupportedException($"Database provider '{tenant.DbProvider}' is not supported.")
            };
        }
    }
}