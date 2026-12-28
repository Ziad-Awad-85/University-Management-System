using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Service.Configurations;
using UniversityManagementSystem.Service.Constants;

namespace UniversityManagementSystem.Service.Services
{
    public class JwtTokenService(IOptions<JwtSettings> jwtOptions)
    {
        private readonly JwtSettings jwtSettings = jwtOptions.Value;
        public string Create(ApplicationUser user, Guid collegeId, IEnumerable<string> roles)
        {
            var claims = new List<Claim>
            {
                new(TokenParameters.UserId, user.Id.ToString()),
                new(TokenParameters.MemberId, user.MemberId.ToString()),
                new(TokenParameters.Code, user.UserName!),
                new(TokenParameters.CollegeId, collegeId.ToString())
            };
            claims.AddRange(roles.Select(r => new Claim(TokenParameters.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key));

            return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Issuer = jwtSettings.Issuer,
                Audience = jwtSettings.Audience,
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(jwtSettings.ExpiryInMinutes),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            });
        }
    }
}