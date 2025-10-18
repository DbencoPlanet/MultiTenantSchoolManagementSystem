using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Application.DTOs
{
    public record FeeDto(Guid Id, string FeeType, decimal Amount, DateTime DueDate);
    public record CreateOrUpdateFeeDto(string FeeType, decimal Amount, DateTime DueDate);
}