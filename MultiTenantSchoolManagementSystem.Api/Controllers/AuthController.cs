using Microsoft.AspNetCore.Mvc;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Application.DTOs;

namespace MultiTenantSchoolManagementSystem.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticationService _authService;
        private readonly ITenantService _tenantService;
        public AuthController(IAuthenticationService authService, ITenantService tenantService)
        {
            _authService = authService;
            _tenantService = tenantService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegistrationDto request)
        {
            if (_tenantService.GetCurrentTenant() == null) return BadRequest("X-Tenant-Id header is required for registration.");
            var user = await _authService.RegisterAsync(request.Username, request.Email, request.Password);
            if (user == null) return BadRequest("Registration failed. Username may already exist.");
            return Ok(new { UserId = user.Id, Username = user.Username });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto request)
        {
            var token = await _authService.AuthenticateAsync(request.Username, request.Password);
            if (string.IsNullOrEmpty(token)) return Unauthorized("Invalid credentials.");

            return Ok(new { Token = token, Tenant = _tenantService.GetCurrentTenant() });
        }
    }

    //[ApiController]
    //[Route("api/[controller]")]
    //public class AuthController : ControllerBase
    //{
    //    private readonly IAuthenticationService _authService;
    //    private readonly ITenantService _tenantService;
    //    public AuthController(IAuthenticationService authService, ITenantService tenantService)
    //    {
    //        _authService = authService;
    //        _tenantService = tenantService;
    //    }
    //    [HttpPost("register")]
    //    public async Task<IActionResult> Register(UserRegistrationDto request)
    //    {
    //        if (_tenantService.GetCurrentTenant() == null) return BadRequest("X-Tenant-Id header is required.");
    //        var user = await _authService.RegisterAsync(request.Username, request.Email, request.Password);
    //        if (user == null) return BadRequest("Registration failed.");
    //        return Ok(new { UserId = user.Id, Username = user.Username });
    //    }
    //    [HttpPost("login")]
    //    public async Task<IActionResult> Login(UserLoginDto request)
    //    {
    //        if (_tenantService.GetCurrentTenant() == null) return BadRequest("X-Tenant-Id header is required.");
    //        var token = await _authService.AuthenticateAsync(request.Username, request.Password);
    //        if (string.IsNullOrEmpty(token)) return Unauthorized();
    //        return Ok(new AuthResponseDto(token));
    //    }
    //}
}