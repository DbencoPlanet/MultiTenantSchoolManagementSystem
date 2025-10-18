using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Domain.Entities;
using MultiTenantSchoolManagementSystem.Infrastructure.Persistence;
using MultiTenantSchoolManagementSystem.Infrastructure.Services;

namespace MultiTenantSchoolManagementSystem.Infrastructure
{

    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMemoryCache();
            services.AddHttpContextAccessor();

            services.AddDbContext<MasterDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("MasterDatabase")));

            services.AddScoped<ITenantService, TenantService>();
            services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();

            // Register the concrete repository implementations
            services.AddScoped(typeof(Repository<>));
            services.AddScoped(typeof(MongoRepository<>));
            services.AddScoped(typeof(FirestoreRepository<>));

            // Register the factory that resolves the correct repository
            services.AddScoped<IRepositoryFactory, RepositoryFactory>();

            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddSingleton<ITokenService, TokenService>();
            services.AddScoped<SeedingService>();
            services.AddScoped<MigrationService>();

            return services;

            //services.AddMemoryCache();
            //services.AddHttpContextAccessor(); // Needed for Audit Trail

            //// Register Master DbContext
            //services.AddDbContext<MasterDbContext>(options =>
            //    options.UseSqlServer(configuration.GetConnectionString("MasterDatabase")));

            ////services.AddDbContext<SharedSchoolDbContext>(options =>
            //// options.UseSqlServer(configuration.GetConnectionString("DefaultSharedDatabase")));

            ////services.AddDbContext<MasterDbContext>();
            //services.AddScoped<ITenantService, TenantService>();
            //services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();
            //services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            //// Register specific repository implementations
            //services.AddScoped(typeof(MongoRepository<>));
            //services.AddScoped(typeof(FirestoreRepository<>));

            //// Register the factory that resolves the correct repository
            //services.AddScoped<IRepositoryFactory, RepositoryFactory>();
            //services.AddScoped<IAuthenticationService, AuthenticationService>();
            //services.AddSingleton<ITokenService, TokenService>();
            //services.AddScoped<MigrationService>();
            //services.AddScoped<SeedingService>();

            //return services;
        }
    }
}