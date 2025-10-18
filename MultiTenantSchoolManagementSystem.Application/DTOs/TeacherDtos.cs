using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Application.DTOs
{
    public record TeacherDto(Guid Id, string FirstName, string LastName, string EmployeeId, string Qualification);
    public record CreateOrUpdateTeacherDto(string FirstName, string LastName, string EmployeeId, string Qualification);
}