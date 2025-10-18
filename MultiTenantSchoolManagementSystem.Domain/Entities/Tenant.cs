using MultiTenantSchoolManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Domain.Entities
{
    public class Tenant
    {
        public Guid Id { get; set; }
        public string SchoolName { get; set; } = string.Empty;
        public TenancyModel Model { get; set; }
        public string DbProvider { get; set; } = string.Empty; // e.g., MSSQL, MySQL, PostgreSQL, Oracle, SQLite
        public string ConnectionString { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}