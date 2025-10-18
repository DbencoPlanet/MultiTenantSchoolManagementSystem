using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Infrastructure.Services;

namespace MultiTenantSchoolManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // In a real-world scenario, protect this with a very strict authorization policy.
    // [Authorize(Roles = "SuperAdmin")] 
    public class MaintenanceController : ControllerBase
    {
        private readonly MigrationService _migrationService;
        private readonly ILogger<MaintenanceController> _logger;
        private readonly SeedingService _seedingService;
        private readonly ITenantDbContextFactory _tenantDbContextFactory;

        public MaintenanceController(MigrationService migrationService, ILogger<MaintenanceController> logger,
             SeedingService seedingService,
            ITenantDbContextFactory tenantDbContextFactory)
        {
            _migrationService = migrationService;
            _logger = logger;
            _seedingService = seedingService;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        [HttpPost("run-migrations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RunMigrations()
        {
            try
            {
                _logger.LogInformation("Starting migration process for all active tenants.");
                await _migrationService.ApplyAllMigrationsAsync();
                _logger.LogInformation("Tenant migration process completed successfully.");
                return Ok("Migrations applied successfully for all active tenants.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during the tenant migration process.");
                return StatusCode(500, "An error occurred while applying migrations.");
            }
        }

        [HttpPost("seed-data")]
        public async Task<IActionResult> SeedData()
        {
            await _seedingService.SeedAllDataAsync();
            return Ok("Seeding process completed. Check logs for details.");
        }

        [HttpGet("migrations")]
        public async Task<IActionResult> GetMigrationsInfo()
        {
            try
            {
                await using var context = _tenantDbContextFactory.CreateDbContext();

                var allMigrations = context.Database.GetMigrations();
                var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
                var pendingMigrations = allMigrations.Except(appliedMigrations);

                return Ok(new
                {
                    AppliedMigrations = appliedMigrations,
                    PendingMigrations = pendingMigrations,
                    AllAvailableMigrations = allMigrations
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = "This endpoint requires the 'X-Tenant-Id' header to be set.", Details = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching migration status.");
                return StatusCode(500, "An error occurred while fetching migration status.");
            }
        }
    }
}
