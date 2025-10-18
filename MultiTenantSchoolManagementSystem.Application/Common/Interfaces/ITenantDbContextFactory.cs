using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Application.Common.Interfaces
{
    public interface ITenantDbContextFactory
    {
        DbContext CreateDbContext();
    }
}