using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.API.Services;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.API.Controllers
{
    public record LoginRequest(string Code, string Password);

    [ApiController]
    [Route("api/auth")]
    public class AuthController(
        IAuthService authService,
        ITenantProvider tenant,
        JwtTokenService tokens) : ControllerBase
    {
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
        {
            var user = await authService.ValidateAsync(request.Code, request.Password, cancellationToken);
            if (user is null)
                return Unauthorized(new { message = "Code or password wrong!" });

            var users = HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
            var roles = await users.GetRolesAsync(user);

            return Ok(new { token = tokens.Create(user, tenant.CurrentCollege!.Id, roles) });
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me([FromServices] TenantDbContext db) => Ok(new
        {
            user = User.FindFirst("name")?.Value,
            college_id = User.FindFirst("college_id")?.Value,
            database = db.Database.GetDbConnection().Database
        });
    }
}