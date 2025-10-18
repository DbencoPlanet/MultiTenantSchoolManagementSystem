using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MultiTenantSchoolManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Infrastructure.Persistence
{
    public class MasterDbContext : DbContext
    {
        public MasterDbContext(DbContextOptions<MasterDbContext> options) : base(options) { }
        public DbSet<TenantInfo> Tenants { get; set; }
    }

    //public class MasterDbContext : DbContext
    //{
    //    private readonly IConfiguration _configuration;

    //    public MasterDbContext(DbContextOptions<MasterDbContext> options, IConfiguration configuration) : base(options)
    //    {
    //        _configuration = configuration;
    //    }

    //    public DbSet<TenantInfo> Tenants { get; set; }
    //    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //    {
    //        if (!optionsBuilder.IsConfigured)
    //        {
    //            var dbProvider = _configuration.GetValue<string>("MasterDatabase:DbProvider", "MSSQL");
    //            var connectionString = _configuration.GetValue<string>("MasterDatabase:ConnectionString");

    //            if (string.IsNullOrEmpty(connectionString))
    //            {
    //                throw new InvalidOperationException("MasterDatabase:ConnectionString is not configured.");
    //            }

    //            switch (dbProvider?.ToUpper())
    //            {
    //                case "MSSQL":
    //                    optionsBuilder.UseSqlServer(connectionString);
    //                    break;
    //                case "MYSQL":
    //                    optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    //                    break;
    //                case "POSTGRESQL":
    //                    optionsBuilder.UseNpgsql(connectionString);
    //                    break;
    //                case "ORACLE":
    //                    optionsBuilder.UseOracle(connectionString);
    //                    break;
    //                case "SQLITE":
    //                    optionsBuilder.UseSqlite(connectionString);
    //                    break;
    //                default:
    //                    throw new Exception($"Unsupported master DB provider: {dbProvider}");
    //            }
    //        }
    //    }
    //}
}