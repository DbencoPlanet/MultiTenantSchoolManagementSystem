using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Domain.Entities;
using MultiTenantSchoolManagementSystem.Infrastructure.Persistence;

namespace MultiTenantSchoolManagementSystem.Infrastructure.Services
{
    public class TenantService : ITenantService
    {
        private readonly MasterDbContext _masterDbContext;
        private readonly IMemoryCache _cache;
        private Tenant? _currentTenant;

        public TenantService(MasterDbContext masterDbContext, IMemoryCache cache)
        {
            _masterDbContext = masterDbContext;
            _cache = cache;
        }

        public Tenant? GetCurrentTenant() => _currentTenant;

        public async Task SetCurrentTenantAsync(Guid tenantId)
        {
            var cacheKey = $"tenant_{tenantId}";
            if (!_cache.TryGetValue(cacheKey, out Tenant? tenant))
            {
                var tenantInfo = await _masterDbContext.Tenants
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == tenantId && t.IsActive);

                if (tenantInfo != null)
                {
                    tenant = new Tenant
                    {
                        Id = tenantInfo.Id,
                        SchoolName = tenantInfo.SchoolName,
                        Model = tenantInfo.Model,
                        DbProvider = tenantInfo.DbProvider,
                        ConnectionString = tenantInfo.ConnectionString,
                        IsActive = tenantInfo.IsActive,
                        CreatedAt = tenantInfo.CreatedAt
                    };
                    _cache.Set(cacheKey, tenant, new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromMinutes(10)));
                }
            }
            _currentTenant = tenant;
        }
    }
}