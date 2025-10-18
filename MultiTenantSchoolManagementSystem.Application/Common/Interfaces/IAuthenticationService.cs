using MultiTenantSchoolManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Application.Common.Interfaces
{
    public interface IAuthenticationService
    {
        Task<User?> RegisterAsync(string username, string email, string password);
        Task<string> AuthenticateAsync(string username, string password);
    }
}