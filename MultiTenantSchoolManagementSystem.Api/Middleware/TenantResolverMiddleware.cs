using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using Serilog.Context;
using System.Net;

namespace MultiTenantSchoolManagementSystem.Api.Middleware
{
    //public class TenantResolverMiddleware
    //{
    //    private readonly RequestDelegate _next;
    //    public TenantResolverMiddleware(RequestDelegate next) => _next = next;
    //    public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
    //    {
    //        if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var tenantIdHeader) &&
    //            Guid.TryParse(tenantIdHeader.FirstOrDefault(), out var tenantId))
    //        {
    //            await tenantService.SetCurrentTenantAsync(tenantId);
    //        }
    //        await _next(context);
    //    }
    //}

    public class TenantResolverMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantResolverMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
        {
            context.Request.Headers.TryGetValue("X-Tenant-Id", out var tenantIdHeader);
            if (!Guid.TryParse(tenantIdHeader.FirstOrDefault(), out var tenantId))
            {
                await _next(context);
                return;
            }

            await tenantService.SetCurrentTenantAsync(tenantId);
            var tenant = tenantService.GetCurrentTenant();

            if (tenant == null)
            {
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                await context.Response.WriteAsync("Tenant not found or is inactive.");
                return;
            }

            // Enrich all logs for this request with the TenantId.
            using (LogContext.PushProperty("TenantId", tenant.Id))
            {
                await _next(context);
            }
        }
    }
}