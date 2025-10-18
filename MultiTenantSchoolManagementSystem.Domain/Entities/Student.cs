using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Domain.Entities
{
    public class Student : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string AdmissionNumber { get; set; } = string.Empty;
        public DateTime DateOfAdmission { get; set; } = DateTime.UtcNow;
        public Guid? SchoolClassId { get; set; }
        public virtual SchoolClass? SchoolClass { get; set; }
    }
}