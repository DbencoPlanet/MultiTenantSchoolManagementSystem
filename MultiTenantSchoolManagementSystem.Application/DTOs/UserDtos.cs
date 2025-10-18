using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Application.DTOs
{
    public record UserRegistrationDto(string Username, string Email, string Password);
    public record UserLoginDto(string Username, string Password);
    public record AuthResponseDto(string Token);
}