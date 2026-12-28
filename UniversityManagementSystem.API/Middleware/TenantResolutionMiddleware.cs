using Microsoft.AspNetCore.Authorization;
using UniversityManagementSystem.Service.Constants;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.API.Middleware
{
    public class TenantResolutionMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context, ICollegeService colleges, ITenantProvider tenant)
        {
            var isAnonymousEndpoint =
                context.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() is not null;

            if (!isAnonymousEndpoint && context.User.Identity?.IsAuthenticated == true)
            {
                var college = Guid.TryParse(context.User.FindFirst(TokenParameters.CollegeId)?.Value, out var id)
                    ? await colleges.GetByIdAsync(id, context.RequestAborted)
                    : null;

                if (college is null || !college.IsActive)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }

                tenant.SetCurrentCollege(college);
            }

            await next(context);
        }
    }
}