using UniversityManagementSystem.DataAccess.Repositories.Central;
using UniversityManagementSystem.DataAccess.Repositories.Central.Interfaces;
using UniversityManagementSystem.DataAccess.Repositories.Tenant;
using UniversityManagementSystem.DataAccess.Repositories.Tenant.Interfaces;
using UniversityManagementSystem.Service.Services;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.API.DI
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            // Register Services
            services.AddScoped<ITenantConnectionResolver, TenantConnectionResolver>();
            services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();
            //services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<ITenantProvider, TenantProvider>();
            services.AddScoped<ITenantResolver, TenantResolver>();
            services.AddScoped<ICollegeService, CollegeService>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddSingleton<JwtTokenService>();



            // Register repositories
            services.AddScoped<ICollegeRepository, CollegeRepository>();
            services.AddScoped<IStudentRepository, StudentRepository>();



            // Register HttpContextAccessor
            services.AddHttpContextAccessor();




            return services;
        }
    }
}
