using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Service.Constants;

namespace UniversityManagementSystem.Service.Services
{
    public class JwtTokenService(IConfiguration configuration)
    {
        public string Create(ApplicationUser user, Guid collegeId, IEnumerable<string> roles)
        {
            var claims = new List<Claim>
            {
                new(StaticNames.UserId, user.Id.ToString()),
                new(StaticNames.MemberId, user.MemberId.ToString()),
                new(StaticNames.Code, user.UserName!),
                new(StaticNames.CollegeId, collegeId.ToString())
            };
            claims.AddRange(roles.Select(r => new Claim(StaticNames.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Issuer = configuration["Jwt:Issuer"],
                Audience = configuration["Jwt:Audience"],
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            });
        }
    }
}