using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Application.DTOs
{
    public record AssignStudentToClassDto(Guid StudentId, Guid ClassId);
    public record AssignSubjectToTeacherDto(Guid SubjectId, Guid TeacherId);
}