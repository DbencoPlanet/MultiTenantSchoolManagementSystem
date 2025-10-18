using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Domain.Entities
{
    public class Exam : BaseEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty; // e.g., "Mid-Term Exam", "Final Exam"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}