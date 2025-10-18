using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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
    public class SeedingService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<SeedingService> _logger;
        private readonly MigrationService _migrationService;

        public SeedingService(IServiceProvider serviceProvider, ILogger<SeedingService> logger, MigrationService migrationService)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _migrationService = migrationService;
        }
        public async Task SeedAllDataAsync()
        {
            _logger.LogInformation("Starting database seeding process...");

            await _migrationService.ApplyAllMigrationsAsync();
            _logger.LogInformation("All database migrations have been applied.");

            using var scope = _serviceProvider.CreateScope();
            var masterDbContext = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
            await SeedData.SeedMasterDbAsync(masterDbContext);
            _logger.LogInformation("Master database seeding completed.");

            var tenants = await masterDbContext.Tenants.Where(t => t.IsActive).ToListAsync();
            _logger.LogInformation("Found {TenantCount} active tenants to seed.", tenants.Count);

            foreach (var tenant in tenants)
            {
                await using var tenantScope = _serviceProvider.CreateAsyncScope();
                var tenantServiceProvider = tenantScope.ServiceProvider;
                var tenantService = tenantServiceProvider.GetRequiredService<ITenantService>();
                await tenantService.SetCurrentTenantAsync(tenant.Id);

                _logger.LogInformation("Seeding data for Tenant: {TenantId} ({TenantName})", tenant.Id, tenant.SchoolName);

                var dbContextFactory = tenantServiceProvider.GetRequiredService<ITenantDbContextFactory>();
                await using var tenantContext = (SchoolDbContextBase)dbContextFactory.CreateDbContext();

                if (await tenantContext.Users.AnyAsync())
                {
                    _logger.LogInformation("Tenant {TenantId} database already seeded.", tenant.Id);
                    continue;
                }
                try
                {
                    await SeedSchoolDataAsync(tenantContext);
                    _logger.LogInformation("Successfully seeded data for Tenant: {TenantId}", tenant.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to seed data for Tenant: {TenantId}", tenant.Id);
                }
            }
            _logger.LogInformation("Database seeding process finished.");
        }

        private async Task SeedSchoolDataAsync(SchoolDbContextBase context)
        {
            var adminRole = new Role { Name = "Admin" };
            var teacherRole = new Role { Name = "Teacher" };
            await context.Roles.AddRangeAsync(adminRole, teacherRole);

            var adminUser = new User { Username = "admin", Email = "admin@school.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password") };
            adminUser.Roles.Add(adminRole);
            await context.Users.AddAsync(adminUser);

            var teacher1 = new Teacher { FirstName = "John", LastName = "Doe", EmployeeId = "T001", Qualification = "M.Sc. Physics" };
            var subject1 = new Subject { Name = "Physics", Code = "PHY101" };
            teacher1.Subjects.Add(subject1);
            await context.Teachers.AddAsync(teacher1);

            var class1 = new SchoolClass { Name = "Grade 10 - A", Year = DateTime.UtcNow.Year };
            var student1 = new Student { FirstName = "Alice", LastName = "Williams", AdmissionNumber = "S001", DateOfBirth = new DateTime(2009, 5, 10), SchoolClass = class1 };
            await context.Students.AddAsync(student1);

            await context.SaveChangesAsync();
        }
    }

    //public class SeedingService
    //{
    //    private readonly IServiceProvider _serviceProvider;
    //    private readonly ILogger<SeedingService> _logger;
    //    private readonly MigrationService _migrationService;

    //    public SeedingService(IServiceProvider serviceProvider, ILogger<SeedingService> logger, MigrationService migrationService)
    //    {
    //        _serviceProvider = serviceProvider;
    //        _logger = logger;
    //        _migrationService = migrationService;
    //    }
    //    public async Task SeedAllDataAsync()
    //    {
    //        _logger.LogInformation("Starting database seeding process...");

    //        await _migrationService.ApplyAllMigrationsAsync();
    //        _logger.LogInformation("All database migrations have been applied.");

    //        using var scope = _serviceProvider.CreateScope();
    //        var masterDbContext = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
    //        await SeedData.SeedMasterDbAsync(masterDbContext);
    //        _logger.LogInformation("Master database seeding completed.");

    //        var tenants = await masterDbContext.Tenants.Where(t => t.IsActive).ToListAsync();
    //        _logger.LogInformation("Found {TenantCount} active tenants to seed.", tenants.Count);

    //        foreach (var tenant in tenants)
    //        {
    //            await using var tenantScope = _serviceProvider.CreateAsyncScope();
    //            var tenantServiceProvider = tenantScope.ServiceProvider;
    //            var tenantService = tenantServiceProvider.GetRequiredService<ITenantService>();
    //            await tenantService.SetCurrentTenantAsync(tenant.Id);

    //            _logger.LogInformation("Seeding data for Tenant: {TenantId} ({TenantName})", tenant.Id, tenant.SchoolName);

    //            var dbContextFactory = tenantServiceProvider.GetRequiredService<ITenantDbContextFactory>();
    //            await using var tenantContext = (SchoolDbContextBase)dbContextFactory.CreateDbContext();

    //            if (await tenantContext.Users.AnyAsync())
    //            {
    //                _logger.LogInformation("Tenant {TenantId} database already seeded.", tenant.Id);
    //                continue;
    //            }
    //            try
    //            {
    //                await SeedSchoolDataAsync(tenantContext);
    //                _logger.LogInformation("Successfully seeded data for Tenant: {TenantId}", tenant.Id);
    //            }
    //            catch (Exception ex)
    //            {
    //                _logger.LogError(ex, "Failed to seed data for Tenant: {TenantId}", tenant.Id);
    //            }
    //        }
    //        _logger.LogInformation("Database seeding process finished.");
    //    }

    //    private async Task SeedSchoolDataAsync(SchoolDbContextBase context)
    //    {
    //        var adminRole = new Role { Name = "Admin" };
    //        var teacherRole = new Role { Name = "Teacher" };
    //        await context.Roles.AddRangeAsync(adminRole, teacherRole);

    //        var adminUser = new User { Username = "admin", Email = "admin@school.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password") };
    //        adminUser.Roles.Add(adminRole);
    //        await context.Users.AddAsync(adminUser);

    //        var teacher1 = new Teacher { FirstName = "John", LastName = "Doe", EmployeeId = "T001", Qualification = "M.Sc. Physics" };
    //        var subject1 = new Subject { Name = "Physics", Code = "PHY101" };
    //        teacher1.Subjects.Add(subject1);
    //        await context.Teachers.AddAsync(teacher1);

    //        var class1 = new SchoolClass { Name = "Grade 10 - A", Year = DateTime.UtcNow.Year };
    //        var student1 = new Student { FirstName = "Alice", LastName = "Williams", AdmissionNumber = "S001", DateOfBirth = new DateTime(2009, 5, 10), SchoolClass = class1 };
    //        await context.Students.AddAsync(student1);

    //        await context.SaveChangesAsync();
    //    }
    //}

    //public class SeedingService
    //{
    //    private readonly IServiceProvider _serviceProvider;
    //    private readonly ILogger<SeedingService> _logger;
    //    public SeedingService(IServiceProvider serviceProvider, ILogger<SeedingService> logger)
    //    {
    //        _serviceProvider = serviceProvider;
    //        _logger = logger;
    //    }
    //    public async Task SeedAllDataAsync()
    //    {
    //        try
    //        {
    //            _logger.LogInformation("Starting database seeding process...");
    //            using var scope = _serviceProvider.CreateScope();

    //            var masterDbContext = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
    //            await SeedData.SeedMasterDbAsync(masterDbContext);
    //            _logger.LogInformation("Master database seeding completed.");

    //            var tenants = await masterDbContext.Tenants.Where(t => t.IsActive).ToListAsync();
    //            _logger.LogInformation("Found {TenantCount} active tenants to seed.", tenants.Count);

    //            foreach (var tenant in tenants)
    //            {
    //                var tenantService = scope.ServiceProvider.GetRequiredService<ITenantService>();
    //                await tenantService.SetCurrentTenantAsync(tenant.Id);

    //                _logger.LogInformation("Seeding data for Tenant: {TenantId} ({TenantName})", tenant.Id, tenant.SchoolName);

    //                var dbContextFactory = scope.ServiceProvider.GetRequiredService<ITenantDbContextFactory>();
    //                await using var tenantContext = (SchoolDbContextBase)dbContextFactory.CreateDbContext();

    //                //await tenantContext.Database.EnsureCreatedAsync();

    //                //await tenantContext.Database.MigrateAsync();

    //                await using var tenantScope = _serviceProvider.CreateAsyncScope();
    //                var tenantServiceProvider = tenantScope.ServiceProvider;

    //                try
    //                {
    //                    _logger.LogInformation("Applying migration for isolated tenant: {TenantName} ({TenantId})", tenant.SchoolName, tenant.Id);
    //                    if (string.IsNullOrEmpty(tenant.ConnectionString))
    //                    {
    //                        _logger.LogWarning("Skipping isolated tenant {TenantId} due to missing connection string.", tenant.Id);
    //                        continue;
    //                    }

    //                    //await tenantService.SetCurrentTenantAsync(tenant.Id);

    //                    var optionsBuilder = new DbContextOptionsBuilder<IsolatedSchoolDbContext>();
    //                    switch (tenant.DbProvider.ToUpper())
    //                    {
    //                        case "MSSQL":
    //                            optionsBuilder.UseSqlServer(tenant.ConnectionString);
    //                            break;
    //                        case "POSTGRESQL":
    //                            optionsBuilder.UseNpgsql(tenant.ConnectionString);
    //                            break;
    //                        case "MYSQL":
    //                            optionsBuilder.UseMySql(tenant.ConnectionString, ServerVersion.AutoDetect(tenant.ConnectionString));
    //                            break;
    //                        case "ORACLE":
    //                            optionsBuilder.UseOracle(tenant.ConnectionString);
    //                            break;
    //                        case "SQLITE":
    //                            optionsBuilder.UseSqlite(tenant.ConnectionString);
    //                            break;
    //                    }

    //                    await using var isolatedDbContext = new IsolatedSchoolDbContext(optionsBuilder.Options, tenantService);
    //                    await isolatedDbContext.Database.MigrateAsync();
    //                    await tenantContext.Database.EnsureCreatedAsync();
    //                    _logger.LogInformation("Successfully applied migration for isolated tenant: {TenantId}", tenant.Id);


    //                    //if (await tenantContext.Users.AnyAsync(u => u.TenantId == tenant.Id))
    //                    //{
    //                    //    _logger.LogInformation("Tenant {TenantId} database already seeded.", tenant.Id);
    //                    //    continue;
    //                    //}

    //                    try
    //                    {
    //                        await SeedSchoolDataAsync(tenantContext, tenant.Id);
    //                        _logger.LogInformation("Successfully seeded data for Tenant: {TenantId}", tenant.Id);
    //                    }
    //                    catch (Exception ex)
    //                    {
    //                        _logger.LogError(ex, "Failed to seed data for Tenant: {TenantId}", tenant.Id);
    //                    }
    //                }
    //                catch (Exception ex)
    //                {
    //                    _logger.LogError(ex, "Failed to apply migration for isolated tenant {TenantId}", tenant.Id);
    //                }

    //            }
    //            _logger.LogInformation("Database seeding process finished.");
    //        }
    //        catch (Exception ex) 
    //        { 
    //            _logger.LogError($"{ex.Message}");
    //        }
    //    }

    //    private async Task SeedSchoolDataAsync(SchoolDbContextBase context, Guid tenantId)
    //    {
    //        try
    //        {
    //            var adminRole = new Role { Name = "Admin", TenantId = tenantId };
    //            var teacherRole = new Role { Name = "Teacher", TenantId = tenantId };
    //            await context.Roles.AddRangeAsync(adminRole, teacherRole);

    //            var adminUser = new User { Username = "admin", Email = "admin@school.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"), TenantId = tenantId };
    //            adminUser.Roles.Add(adminRole);
    //            await context.Users.AddAsync(adminUser);

    //            var teacher1 = new Teacher { FirstName = "John", LastName = "Doe", EmployeeId = "T001", Qualification = "M.Sc. Physics", TenantId = tenantId };
    //            var subject1 = new Subject { Name = "Physics", Code = "PHY101", TenantId = tenantId };
    //            teacher1.Subjects.Add(subject1);
    //            await context.Teachers.AddAsync(teacher1);

    //            var class1 = new SchoolClass { Name = "Grade 10 - A", Year = DateTime.UtcNow.Year, TenantId = tenantId };
    //            var student1 = new Student { FirstName = "Alice", LastName = "Williams", AdmissionNumber = "S001", DateOfBirth = new DateTime(2009, 5, 10), SchoolClass = class1, TenantId = tenantId };
    //            await context.Students.AddAsync(student1);

    //            var midTermExam = new Exam { Title = "Mid-Term Exam", StartDate = DateTime.UtcNow.AddMonths(2), EndDate = DateTime.UtcNow.AddMonths(2).AddDays(7), TenantId = tenantId };
    //            await context.Set<Exam>().AddAsync(midTermExam);

    //            var tuitionFee = new Fee { FeeType = "Tuition Fee", Amount = 1200.00m, DueDate = DateTime.UtcNow.AddMonths(1), TenantId = tenantId };
    //            await context.Set<Fee>().AddAsync(tuitionFee);

    //            await context.SaveChangesAsync();
    //        }
    //        catch (Exception ex) 
    //        {
    //            _logger.LogError($"{ex.Message}");
    //        }
    //    }
    //}

    //public class SeedingService
    //{
    //    private readonly MasterDbContext _masterDbContext;
    //    private readonly ILogger<SeedingService> _logger;

    //    public SeedingService(MasterDbContext masterDbContext, ILogger<SeedingService> logger)
    //    {
    //        _masterDbContext = masterDbContext;
    //        _logger = logger;
    //    }

    //    public async Task SeedDataAsync()
    //    {
    //        _logger.LogInformation("Starting database seeding process...");

    //        await SeedData.SeedMasterDbAsync(_masterDbContext);
    //        _logger.LogInformation("Master database seeding completed.");

    //        var tenants = await _masterDbContext.Tenants.Where(t => t.IsActive).ToListAsync();
    //        _logger.LogInformation("Found {TenantCount} active tenants to seed.", tenants.Count);

    //        foreach (var tenant in tenants)
    //        {
    //            _logger.LogInformation("Seeding data for Tenant: {TenantId} ({TenantName})", tenant.Id, tenant.SchoolName);
    //            var optionsBuilder = new DbContextOptionsBuilder<SchoolDbContext>();

    //            try
    //            {
    //                var dbProvider = tenant.DbProvider.ToUpper();

    //                if (dbProvider == "MONGODB" || dbProvider == "FIRESTORE")
    //                {
    //                    _logger.LogInformation("SIMULATED: Seeding NoSQL database for tenant {TenantId}. In a real app, you would connect to the DB and insert documents here.", tenant.Id);
    //                    continue; // Skip to next tenant
    //                }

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
    //                    default:
    //                        _logger.LogWarning("Unsupported DB provider '{DbProvider}' for Tenant {TenantId}. Skipping seed.", tenant.DbProvider, tenant.Id);
    //                        continue;
    //                }

    //                await using var tenantContext = new SchoolDbContext(optionsBuilder.Options, null);
    //                await tenantContext.Database.EnsureCreatedAsync();
    //                await SeedData.SeedSchoolDbAsync(tenantContext, tenant.Id);
    //                _logger.LogInformation("Successfully seeded data for SQL Tenant: {TenantId}", tenant.Id);
    //            }
    //            catch (Exception ex)
    //            {
    //                _logger.LogError(ex, "Failed to seed data for Tenant: {TenantId}", tenant.Id);
    //            }
    //        }
    //        _logger.LogInformation("Database seeding process finished.");
    //    }
    //}
}