using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Domain.Entities
{
    public class Fee : BaseEntity
    {
        public string FeeType { get; set; } = string.Empty; // e.g., "Tuition", "Library", "Sports"
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
    }
}