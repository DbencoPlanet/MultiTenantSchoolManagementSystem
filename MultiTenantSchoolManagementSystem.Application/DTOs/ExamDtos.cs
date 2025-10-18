using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Application.DTOs
{
    public record ExamDto(Guid Id, string Title, DateTime StartDate, DateTime EndDate);
    public record CreateOrUpdateExamDto(string Title, DateTime StartDate, DateTime EndDate);
}