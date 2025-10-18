using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Domain.Entities;
using MultiTenantSchoolManagementSystem.Infrastructure.Persistence;

namespace MultiTenantSchoolManagementSystem.Infrastructure.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ITokenService _tokenService;
        private readonly ITenantService _tenantService;
        private readonly MasterDbContext _masterDbContext;


        public AuthenticationService(IServiceProvider serviceProvider, ITokenService tokenService, ITenantService tenantService, MasterDbContext masterDbContext)
        {
            _serviceProvider = serviceProvider;
            _tokenService = tokenService;
            _tenantService = tenantService;
            _masterDbContext = masterDbContext;
        }

        public async Task<string?> AuthenticateAsync(string username, string password)
        {
            var tenants = await _masterDbContext.Tenants.AsNoTracking().Where(t => t.IsActive).ToListAsync();

            foreach (var tenant in tenants)
            {
                await using var scope = _serviceProvider.CreateAsyncScope();
                var scopedTenantService = scope.ServiceProvider.GetRequiredService<ITenantService>();
                await scopedTenantService.SetCurrentTenantAsync(tenant.Id);

                var repositoryFactory = scope.ServiceProvider.GetRequiredService<IRepositoryFactory>();
                var userRepository = repositoryFactory.GetRepository<User>();

                var users = await userRepository.FindAsync(u => u.Username == username);
                var tenantUser = users.FirstOrDefault();

                if (tenantUser != null)
                {
                    if (BCrypt.Net.BCrypt.Verify(password, tenantUser.PasswordHash))
                    {
                        await _tenantService.SetCurrentTenantAsync(tenant.Id);
                        return _tokenService.GenerateToken(tenantUser);
                    }
                    // Do not fail fast. Continue checking other tenants.
                }
            }
            return null; // User not found in any tenant database or password was incorrect for all matches
        }

        public async Task<User?> RegisterAsync(string username, string email, string password)
        {
            var currentTenant = _tenantService.GetCurrentTenant();
            if (currentTenant == null) throw new InvalidOperationException("Tenant context must be set before registering a user.");

            var userRepository = _serviceProvider.GetRequiredService<IRepositoryFactory>().GetRepository<User>();
            var existingUser = (await userRepository.FindAsync(u => u.Username == username)).FirstOrDefault();
            if (existingUser != null) return null; // Username already exists in this tenant

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = username,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                TenantId = currentTenant.Id
            };
            await userRepository.AddAsync(user);

            return user;
        }
    }
}