using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.API.Extensions;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.Service.Constants;
using UniversityManagementSystem.Service.DTOs;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(
        IAuthService _authService) : ControllerBase
    {
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto loginRequestDto, CancellationToken cancellationToken)
        {
            var result = await _authService.LoginAsync(loginRequestDto, cancellationToken);
            return this.ToActionResult(result);
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me([FromServices] TenantDbContext db) => Ok(new
        {
            user = User.FindFirst(TokenParameters.Code)?.Value,
            college_id = User.FindFirst(TokenParameters.CollegeId)?.Value,
            database = db.Database.GetDbConnection().Database
        });
    }
}