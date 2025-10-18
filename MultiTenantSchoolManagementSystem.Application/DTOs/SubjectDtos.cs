using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Application.DTOs
{
    public record SubjectDto(Guid Id, string Name, string Code);
    public record CreateOrUpdateSubjectDto(string Name, string Code);
}