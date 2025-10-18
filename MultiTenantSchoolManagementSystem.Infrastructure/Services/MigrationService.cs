using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Domain.Enums;
using MultiTenantSchoolManagementSystem.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Infrastructure.Services
{

    public class MigrationService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<MigrationService> _logger;

        public MigrationService(IServiceProvider serviceProvider, ILogger<MigrationService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task ApplyAllMigrationsAsync()
        {
            _logger.LogInformation("Starting database migration process...");
            using var scope = _serviceProvider.CreateScope();

            // 1. Migrate Master Database
            _logger.LogInformation("Applying migrations to Master database...");
            var masterDbContext = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
            await masterDbContext.Database.MigrateAsync();
            _logger.LogInformation("Master database migrations applied successfully.");

            // 2. Migrate Shared Database
            var tenants = await masterDbContext.Tenants.ToListAsync();
            if (tenants.Any(t => t.Model == TenancyModel.Shared))
            {
                _logger.LogInformation("Shared tenants found. Applying migrations to the default shared database...");
                var tenantService = scope.ServiceProvider.GetRequiredService<ITenantService>();
                var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

                var optionsBuilder = new DbContextOptionsBuilder<SharedSchoolDbContext>();
                optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultSharedDatabase"));

                var dummyTenantId = tenants.First(t => t.Model == TenancyModel.Shared).Id;
                await tenantService.SetCurrentTenantAsync(dummyTenantId);

                await using var sharedDbContext = new SharedSchoolDbContext(optionsBuilder.Options, tenantService);
                await sharedDbContext.Database.MigrateAsync();
                _logger.LogInformation("Shared database migrations applied successfully.");
            }

            // 3. Migrate Isolated Databases
            var isolatedTenants = tenants.Where(t => t.Model == TenancyModel.Isolated && t.IsActive);
            foreach (var tenant in isolatedTenants)
            {
                await using var tenantScope = _serviceProvider.CreateAsyncScope();
                var tenantServiceProvider = tenantScope.ServiceProvider;

                try
                {
                    _logger.LogInformation("Applying migration for isolated tenant: {TenantName} ({TenantId})", tenant.SchoolName, tenant.Id);
                    if (string.IsNullOrEmpty(tenant.ConnectionString))
                    {
                        _logger.LogWarning("Skipping isolated tenant {TenantId} due to missing connection string.", tenant.Id);
                        continue;
                    }

                    var tenantService = tenantServiceProvider.GetRequiredService<ITenantService>();
                    await tenantService.SetCurrentTenantAsync(tenant.Id);

                    var optionsBuilder = new DbContextOptionsBuilder<IsolatedSchoolDbContext>();
                    switch (tenant.DbProvider.ToUpper())
                    {
                        case "MSSQL":
                            optionsBuilder.UseSqlServer(tenant.ConnectionString);
                            break;
                        case "POSTGRESQL":
                            optionsBuilder.UseNpgsql(tenant.ConnectionString);
                            break;
                        case "MYSQL":
                            optionsBuilder.UseMySql(tenant.ConnectionString, ServerVersion.AutoDetect(tenant.ConnectionString));
                            break;
                        case "ORACLE":
                            optionsBuilder.UseOracle(tenant.ConnectionString);
                            break;
                        case "SQLITE":
                            optionsBuilder.UseSqlite(tenant.ConnectionString);
                            break;
                    }

                    await using var isolatedDbContext = new IsolatedSchoolDbContext(optionsBuilder.Options, tenantService);
                    await isolatedDbContext.Database.MigrateAsync();
                    _logger.LogInformation("Successfully applied migration for isolated tenant: {TenantId}", tenant.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to apply migration for isolated tenant {TenantId}", tenant.Id);
                }
            }
        }
    }

    //public class MigrationService
    //{
    //    private readonly IServiceProvider _serviceProvider;
    //    private readonly ILogger<MigrationService> _logger;

    //    public MigrationService(IServiceProvider serviceProvider, ILogger<MigrationService> logger)
    //    {
    //        _serviceProvider = serviceProvider;
    //        _logger = logger;
    //    }

    //    public async Task ApplyAllMigrationsAsync()
    //    {
    //        _logger.LogInformation("Starting database migration process...");
    //        using var scope = _serviceProvider.CreateScope();

    //        // 1. Migrate Master Database
    //        _logger.LogInformation("Applying migrations to Master database...");
    //        var masterDbContext = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
    //        await masterDbContext.Database.MigrateAsync();
    //        _logger.LogInformation("Master database migrations applied successfully.");

    //        // 2. Migrate Shared Database
    //        var tenants = await masterDbContext.Tenants.ToListAsync();
    //        if (tenants.Any(t => t.Model == TenancyModel.Shared))
    //        {
    //            _logger.LogInformation("Shared tenants found. Applying migrations to the default shared database...");
    //            var tenantService = scope.ServiceProvider.GetRequiredService<ITenantService>();
    //            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    //            var optionsBuilder = new DbContextOptionsBuilder<SharedSchoolDbContext>();
    //            optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultSharedDatabase"));

    //            var dummyTenantId = tenants.First(t => t.Model == TenancyModel.Shared).Id;
    //            await tenantService.SetCurrentTenantAsync(dummyTenantId);

    //            await using var sharedDbContext = new SharedSchoolDbContext(optionsBuilder.Options, tenantService);
    //            await sharedDbContext.Database.MigrateAsync();
    //            _logger.LogInformation("Shared database migrations applied successfully.");
    //        }

    //        // 3. Migrate Isolated Databases
    //        var isolatedTenants = tenants.Where(t => t.Model == TenancyModel.Isolated && t.IsActive);
    //        foreach (var tenant in isolatedTenants)
    //        {
    //            await using var tenantScope = _serviceProvider.CreateAsyncScope();
    //            var tenantServiceProvider = tenantScope.ServiceProvider;

    //            try
    //            {
    //                _logger.LogInformation("Applying migration for isolated tenant: {TenantName} ({TenantId})", tenant.SchoolName, tenant.Id);
    //                if (string.IsNullOrEmpty(tenant.ConnectionString))
    //                {
    //                    _logger.LogWarning("Skipping isolated tenant {TenantId} due to missing connection string.", tenant.Id);
    //                    continue;
    //                }

    //                var tenantService = tenantServiceProvider.GetRequiredService<ITenantService>();
    //                await tenantService.SetCurrentTenantAsync(tenant.Id);

    //                var optionsBuilder = new DbContextOptionsBuilder<IsolatedSchoolDbContext>();
    //                switch (tenant.DbProvider.ToUpper())
    //                {
    //                    case "MSSQL":
    //                        optionsBuilder.UseSqlServer(tenant.ConnectionString);
    //                        break;
    //                    case "POSTGRESQL":
    //                        optionsBuilder.UseNpgsql(tenant.ConnectionString);
    //                        break;
    //                    case "MYSQL":
    //                        optionsBuilder.UseMySql(tenant.ConnectionString, ServerVersion.AutoDetect(tenant.ConnectionString));
    //                        break;
    //                    case "ORACLE":
    //                        optionsBuilder.UseOracle(tenant.ConnectionString);
    //                        break;
    //                    case "SQLITE":
    //                        optionsBuilder.UseSqlite(tenant.ConnectionString);
    //                        break;
    //                }

    //                await using var isolatedDbContext = new IsolatedSchoolDbContext(optionsBuilder.Options, tenantService);
    //                await isolatedDbContext.Database.MigrateAsync();
    //                _logger.LogInformation("Successfully applied migration for isolated tenant: {TenantId}", tenant.Id);
    //            }
    //            catch (Exception ex)
    //            {
    //                _logger.LogError(ex, "Failed to apply migration for isolated tenant {TenantId}", tenant.Id);
    //            }
    //        }
    //    }
    //}

    //public class MigrationService
    //{
    //    private readonly IServiceProvider _serviceProvider;
    //    private readonly ILogger<MigrationService> _logger;

    //    public MigrationService(IServiceProvider serviceProvider, ILogger<MigrationService> logger)
    //    {
    //        _serviceProvider = serviceProvider;
    //        _logger = logger;
    //    }

    //    public async Task ApplyAllMigrationsAsync()
    //    {
    //        _logger.LogInformation("Starting database migration process...");
    //        using var scope = _serviceProvider.CreateScope();

    //        // 1. Migrate Master Database
    //        _logger.LogInformation("Applying migrations to Master database...");
    //        var masterDbContext = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
    //        await masterDbContext.Database.MigrateAsync();
    //        _logger.LogInformation("Master database migrations applied successfully.");

    //        // 2. Migrate Shared Database
    //        var tenants = await masterDbContext.Tenants.ToListAsync();
    //        if (tenants.Any(t => t.Model == TenancyModel.Shared))
    //        {
    //            _logger.LogInformation("Shared tenants found. Applying migrations to the default shared database...");
    //            var tenantService = scope.ServiceProvider.GetRequiredService<ITenantService>();
    //            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    //            var optionsBuilder = new DbContextOptionsBuilder<SharedSchoolDbContext>();
    //            optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultSharedDatabase"));

    //            var dummyTenantId = tenants.First(t => t.Model == TenancyModel.Shared).Id;
    //            await tenantService.SetCurrentTenantAsync(dummyTenantId);

    //            await using var sharedDbContext = new SharedSchoolDbContext(optionsBuilder.Options, tenantService);
    //            await sharedDbContext.Database.MigrateAsync();
    //            _logger.LogInformation("Shared database migrations applied successfully.");
    //        }

    //        // 3. Migrate Isolated Databases
    //        var isolatedTenants = tenants.Where(t => t.Model == TenancyModel.Isolated && t.IsActive);
    //        foreach (var tenant in isolatedTenants)
    //        {
    //            await using var tenantScope = _serviceProvider.CreateAsyncScope();
    //            var tenantServiceProvider = tenantScope.ServiceProvider;

    //            try
    //            {
    //                _logger.LogInformation("Applying migration for isolated tenant: {TenantName} ({TenantId})", tenant.SchoolName, tenant.Id);
    //                if (string.IsNullOrEmpty(tenant.ConnectionString))
    //                {
    //                    _logger.LogWarning("Skipping isolated tenant {TenantId} due to missing connection string.", tenant.Id);
    //                    continue;
    //                }

    //                var tenantService = tenantServiceProvider.GetRequiredService<ITenantService>();
    //                await tenantService.SetCurrentTenantAsync(tenant.Id);

    //                var optionsBuilder = new DbContextOptionsBuilder<IsolatedSchoolDbContext>();
    //                switch (tenant.DbProvider.ToUpper())
    //                {
    //                    case "MSSQL":
    //                        optionsBuilder.UseSqlServer(tenant.ConnectionString);
    //                        break;
    //                    case "POSTGRESQL":
    //                        optionsBuilder.UseNpgsql(tenant.ConnectionString);
    //                        break;
    //                    case "MYSQL":
    //                        optionsBuilder.UseMySql(tenant.ConnectionString, ServerVersion.AutoDetect(tenant.ConnectionString));
    //                        break;
    //                    case "ORACLE":
    //                        optionsBuilder.UseOracle(tenant.ConnectionString);
    //                        break;
    //                    case "SQLITE":
    //                        optionsBuilder.UseSqlite(tenant.ConnectionString);
    //                        break;
    //                }

    //                await using var isolatedDbContext = new IsolatedSchoolDbContext(optionsBuilder.Options, tenantService);
    //                await isolatedDbContext.Database.MigrateAsync();
    //                _logger.LogInformation("Successfully applied migration for isolated tenant: {TenantId}", tenant.Id);
    //            }
    //            catch (Exception ex)
    //            {
    //                _logger.LogError(ex, "Failed to apply migration for isolated tenant {TenantId}", tenant.Id);
    //            }
    //        }
    //    }
    //}

    //public class MigrationService
    //{
    //    private readonly IServiceProvider _serviceProvider;
    //    private readonly ILogger<MigrationService> _logger;

    //    public MigrationService(IServiceProvider serviceProvider, ILogger<MigrationService> logger)
    //    {
    //        _serviceProvider = serviceProvider;
    //        _logger = logger;
    //    }

    //    public async Task ApplyAllMigrationsAsync()
    //    {
    //        _logger.LogInformation("Starting database migration process...");
    //        using var scope = _serviceProvider.CreateScope();

    //        // 1. Migrate Master Database
    //        _logger.LogInformation("Applying migrations to Master database...");
    //        var masterDbContext = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
    //        await masterDbContext.Database.MigrateAsync();
    //        _logger.LogInformation("Master database migrations applied successfully.");

    //        // 2. Migrate Shared Database
    //        var tenants = await masterDbContext.Tenants.ToListAsync();
    //        if (tenants.Any(t => t.Model == TenancyModel.Shared))
    //        {
    //            _logger.LogInformation("Shared tenants found. Applying migrations to the default shared database...");
    //            var tenantService = scope.ServiceProvider.GetRequiredService<ITenantService>();
    //            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    //            var optionsBuilder = new DbContextOptionsBuilder<SharedSchoolDbContext>();
    //            optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultSharedDatabase"));

    //            var dummyTenantId = tenants.First(t => t.Model == TenancyModel.Shared).Id;
    //            await tenantService.SetCurrentTenantAsync(dummyTenantId);

    //            await using var sharedDbContext = new SharedSchoolDbContext(optionsBuilder.Options, tenantService);
    //            await sharedDbContext.Database.MigrateAsync();
    //            _logger.LogInformation("Shared database migrations applied successfully.");
    //        }

    //        // 3. Migrate Isolated Databases
    //        var isolatedTenants = tenants.Where(t => t.Model == TenancyModel.Isolated && t.IsActive);
    //        foreach (var tenant in isolatedTenants)
    //        {
    //            await using var tenantScope = _serviceProvider.CreateAsyncScope();
    //            var tenantServiceProvider = tenantScope.ServiceProvider;

    //            try
    //            {
    //                _logger.LogInformation("Applying migration for isolated tenant: {TenantName} ({TenantId})", tenant.SchoolName, tenant.Id);
    //                if (string.IsNullOrEmpty(tenant.ConnectionString))
    //                {
    //                    _logger.LogWarning("Skipping isolated tenant {TenantId} due to missing connection string.", tenant.Id);
    //                    continue;
    //                }

    //                var tenantService = tenantServiceProvider.GetRequiredService<ITenantService>();
    //                await tenantService.SetCurrentTenantAsync(tenant.Id);

    //                var optionsBuilder = new DbContextOptionsBuilder<IsolatedSchoolDbContext>();

    //                switch (tenant.DbProvider)
    //                {
    //                    case "MSSQL":
    //                        optionsBuilder.UseSqlServer(tenant.ConnectionString);
    //                        break;
    //                    case "POSTGRESQL":
    //                        optionsBuilder.UseNpgsql(tenant.ConnectionString);
    //                        break;
    //                    case "MYSQL":
    //                        optionsBuilder.UseMySql(tenant.ConnectionString, ServerVersion.AutoDetect(tenant.ConnectionString));
    //                        break;
    //                    case "ORACLE":
    //                        optionsBuilder.UseOracle(tenant.ConnectionString);
    //                        break;
    //                    case "SQLITE":
    //                        optionsBuilder.UseSqlite(tenant.ConnectionString);
    //                        break;
    //                }

    //                var dbContextFactory = tenantServiceProvider.GetRequiredService<ITenantDbContextFactory>();
    //                await using var isolatedDbContext = (IsolatedSchoolDbContext)dbContextFactory.CreateDbContext();
    //                await isolatedDbContext.Database.MigrateAsync();
    //                _logger.LogInformation("Successfully applied migration for isolated tenant: {TenantId}", tenant.Id);
    //            }
    //            catch (Exception ex)
    //            {
    //                _logger.LogError(ex, "Failed to apply migration for isolated tenant {TenantId}", tenant.Id);
    //            }
    //        }
    //    }
    //}

    //public class MigrationService
    //{
    //    private readonly IServiceProvider _serviceProvider;
    //    private readonly ILogger<MigrationService> _logger;

    //    public MigrationService(IServiceProvider serviceProvider, ILogger<MigrationService> logger)
    //    {
    //        _serviceProvider = serviceProvider;
    //        _logger = logger;
    //    }

    //    public async Task ApplyAllMigrationsAsync()
    //    {
    //        try
    //        {
    //            _logger.LogInformation("Starting database migration process...");
    //            using var scope = _serviceProvider.CreateScope();

    //            // 1. Migrate Master Database
    //            _logger.LogInformation("Applying migrations to Master database...");
    //            var masterDbContext = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
    //            await masterDbContext.Database.MigrateAsync();
    //            _logger.LogInformation("Master database migrations applied successfully.");

    //            // 2. Migrate Shared Database (if any shared tenants exist)
    //            var tenants = await masterDbContext.Tenants.ToListAsync();
    //            if (tenants.Any(t => t.Model == TenancyModel.Shared))
    //            {
    //                _logger.LogInformation("Shared tenants found. Applying migrations to the default shared database...");
    //                var tenantService = scope.ServiceProvider.GetRequiredService<ITenantService>();
    //                var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    //                var optionsBuilder = new DbContextOptionsBuilder<SharedSchoolDbContext>();
    //                optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultSharedDatabase"));

    //                var dummyTenantId = tenants.First(t => t.Model == TenancyModel.Shared).Id;
    //                await tenantService.SetCurrentTenantAsync(dummyTenantId);

    //                await using var sharedDbContext = new SharedSchoolDbContext(optionsBuilder.Options, tenantService);
    //                await sharedDbContext.Database.MigrateAsync();
    //                _logger.LogInformation("Shared database migrations applied successfully.");
    //            }

    //            // 3. Migrate Isolated Databases
    //            var isolatedTenants = tenants.Where(t => t.Model == TenancyModel.Isolated && t.IsActive);
    //            foreach (var tenant in isolatedTenants)
    //            {
    //                _logger.LogInformation("Applying migration for isolated tenant: {TenantName} ({TenantId})", tenant.SchoolName, tenant.Id);
    //                if (string.IsNullOrEmpty(tenant.ConnectionString))
    //                {
    //                    _logger.LogWarning("Skipping isolated tenant {TenantId} due to missing connection string.", tenant.Id);
    //                    continue;
    //                }

    //                var tenantService = scope.ServiceProvider.GetRequiredService<ITenantService>();
    //                await tenantService.SetCurrentTenantAsync(tenant.Id);

    //                var dbContextFactory = scope.ServiceProvider.GetRequiredService<ITenantDbContextFactory>();
    //                await using var isolatedDbContext = (IsolatedSchoolDbContext)dbContextFactory.CreateDbContext();
    //                await isolatedDbContext.Database.MigrateAsync();
    //                _logger.LogInformation("Successfully applied migration for isolated tenant: {TenantId}", tenant.Id);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError($"{ex.Message}");
    //        }
    //    }
    //}

    //public class MigrationService
    //{
    //    private readonly IServiceProvider _serviceProvider;
    //    private readonly ILogger<MigrationService> _logger;

    //    public MigrationService(IServiceProvider serviceProvider, ILogger<MigrationService> logger)
    //    {
    //        _serviceProvider = serviceProvider;
    //        _logger = logger;
    //    }

    //    public async Task ApplyAllMigrationsAsync()
    //    {
    //        _logger.LogInformation("Starting database migration process...");
    //        using var scope = _serviceProvider.CreateScope();

    //        // 1. Migrate Master Database
    //        _logger.LogInformation("Applying migrations to Master database...");
    //        var masterDbContext = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
    //        await masterDbContext.Database.MigrateAsync();
    //        _logger.LogInformation("Master database migrations applied successfully.");

    //        // 2. Migrate Shared Database (if any shared tenants exist)
    //        var tenants = await masterDbContext.Tenants.ToListAsync();
    //        if (tenants.Any(t => t.Model == TenancyModel.Shared))
    //        {
    //            _logger.LogInformation("Shared tenants found. Applying migrations to the default shared database...");
    //            var tenantService = scope.ServiceProvider.GetRequiredService<ITenantService>();
    //            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    //            // Create a temporary context for the shared DB
    //            var optionsBuilder = new DbContextOptionsBuilder<SharedSchoolDbContext>();
    //            optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultSharedDatabase"));

    //            // Set a dummy tenant context to satisfy constructor
    //            var dummyTenantId = tenants.First(t => t.Model == TenancyModel.Shared).Id;
    //            await tenantService.SetCurrentTenantAsync(dummyTenantId);

    //            await using var sharedDbContext = new SharedSchoolDbContext(optionsBuilder.Options, tenantService);
    //            await sharedDbContext.Database.MigrateAsync();
    //            _logger.LogInformation("Shared database migrations applied successfully.");
    //        }

    //        // 3. Migrate Isolated Databases
    //        var isolatedTenants = tenants.Where(t => t.Model == TenancyModel.Isolated && t.IsActive);
    //        foreach (var tenant in isolatedTenants)
    //        {
    //            _logger.LogInformation("Applying migration for isolated tenant: {TenantName} ({TenantId})", tenant.SchoolName, tenant.Id);
    //            if (string.IsNullOrEmpty(tenant.ConnectionString))
    //            {
    //                _logger.LogWarning("Skipping isolated tenant {TenantId} due to missing connection string.", tenant.Id);
    //                continue;
    //            }

    //            var tenantService = scope.ServiceProvider.GetRequiredService<ITenantService>();
    //            await tenantService.SetCurrentTenantAsync(tenant.Id);

    //            var dbContextFactory = scope.ServiceProvider.GetRequiredService<ITenantDbContextFactory>();
    //            await using var isolatedDbContext = (IsolatedSchoolDbContext)dbContextFactory.CreateDbContext();
    //            await isolatedDbContext.Database.MigrateAsync();
    //            _logger.LogInformation("Successfully applied migration for isolated tenant: {TenantId}", tenant.Id);
    //        }
    //    }
    //}

    //public class MigrationService
    //{
    //    private readonly MasterDbContext _masterDbContext;
    //    private readonly ILogger<MigrationService> _logger;

    //    public MigrationService(MasterDbContext masterDbContext, ILogger<MigrationService> logger)
    //    {
    //        _masterDbContext = masterDbContext;
    //        _logger = logger;
    //    }

    //    public async Task ApplyMigrationsForAllTenantsAsync()
    //    {
    //        var tenants = await _masterDbContext.Tenants.Where(t => t.IsActive).ToListAsync();
    //        _logger.LogInformation("Found {TenantCount} active tenants to migrate.", tenants.Count);

    //        foreach (var tenant in tenants)
    //        {
    //            _logger.LogInformation("Applying migration for Tenant: {TenantId} ({TenantName})", tenant.Id, tenant.SchoolName);

    //            // Only run migrations for SQL-based providers
    //            var dbProvider = tenant.DbProvider.ToUpper();
    //            if (dbProvider != "MSSQL" && dbProvider != "POSTGRESQL" && dbProvider != "MYSQL" && dbProvider != "ORACLE" && dbProvider != "SQLITE")
    //            {
    //                _logger.LogInformation("Skipping migration for NoSQL Tenant: {TenantId} ({Provider})", tenant.Id, tenant.DbProvider);
    //                continue;
    //            }

    //            var optionsBuilder = new DbContextOptionsBuilder<SchoolDbContext>();

    //            try
    //            {
    //                switch (dbProvider)
    //                {
    //                    case "MSSQL":
    //                        optionsBuilder.UseSqlServer(tenant.ConnectionString);
    //                        break;
    //                    case "POSTGRESQL":
    //                        optionsBuilder.UseNpgsql(tenant.ConnectionString);
    //                        break;
    //                    case "MYSQL":
    //                        optionsBuilder.UseMySql(tenant.ConnectionString, ServerVersion.AutoDetect(tenant.ConnectionString));
    //                        break;
    //                    case "ORACLE":
    //                        optionsBuilder.UseOracle(tenant.ConnectionString);
    //                        break;
    //                    case "SQLITE":
    //                        optionsBuilder.UseSqlite(tenant.ConnectionString);
    //                        break;
    //                }

    //                await using var tenantContext = new SchoolDbContext(optionsBuilder.Options, null);
    //                await tenantContext.Database.MigrateAsync();
    //                _logger.LogInformation("Successfully applied migration for Tenant: {TenantId}", tenant.Id);
    //            }
    //            catch (Exception ex)
    //            {
    //                _logger.LogError(ex, "Failed to apply migration for Tenant: {TenantId}", tenant.Id);
    //            }
    //        }
    //    }
    //}

}