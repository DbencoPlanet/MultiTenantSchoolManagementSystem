using MultiTenantSchoolManagementSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace MultiTenantSchoolManagementSystem.Domain.Entities
{
    public class AuditLog : BaseEntity
    {
        public Guid UserId { get; set; } // User who performed the action
        public string EntityType { get; set; } = string.Empty;
        public AuditType ActionType { get; set; }
        public DateTime Timestamp { get; set; }
        public string KeyValues { get; set; } = string.Empty; // JSON of primary key(s)

        [Column(TypeName = "TEXT")]
        public string? OldValues { get; set; } // JSON of old values

        [Column(TypeName = "TEXT")]
        public string? NewValues { get; set; } // JSON of new values
    }
}