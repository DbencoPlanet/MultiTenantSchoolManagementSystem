using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Domain.Entities
{
    public class SchoolClass : BaseEntity
    {
        public string Name { get; set; } = string.Empty; // e.g., "Grade 10 - Section A"
        public int Year { get; set; }
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}