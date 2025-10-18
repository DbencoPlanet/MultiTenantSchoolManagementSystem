using Microsoft.EntityFrameworkCore;
using MultiTenantSchoolManagementSystem.Domain.Entities;

namespace MultiTenantSchoolManagementSystem.Infrastructure.Persistence
{
    public abstract class SchoolDbContextBase : DbContext
    {
        protected SchoolDbContextBase(DbContextOptions options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<SchoolClass> SchoolClasses { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Fee> Fees { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
    }
}