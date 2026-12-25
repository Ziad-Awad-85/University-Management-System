using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.Model.DTOs;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Service.Constants;
using UniversityManagementSystem.Service.Handlers.Interfaces;
using UniversityManagementSystem.Service.Services;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(
        IAuthHandler _authHandler) : ControllerBase
    {
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto loginRequestDto, CancellationToken cancellationToken)
        {
            var response = await _authHandler.LoginAsync(loginRequestDto, cancellationToken);
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me([FromServices] TenantDbContext db) => Ok(new
        {
            user = User.FindFirst(StaticNames.Code)?.Value,
            college_id = User.FindFirst(StaticNames.CollegeId)?.Value,
            database = db.Database.GetDbConnection().Database
        });
    }
}