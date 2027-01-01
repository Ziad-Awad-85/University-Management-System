using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading.RateLimiting;
using UniversityManagementSystem.API.DI;
using UniversityManagementSystem.API.Extensions;
using UniversityManagementSystem.API.Middleware;
using UniversityManagementSystem.API.Seed;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.Model.Entities.Tenant.Identity;
using UniversityManagementSystem.Service.Configurations;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddOpenApi();
            builder.Services.AddSwagger();

            builder.Services.AddDbContext<CentralDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("CentralDB")));


            builder.Services.AddScoped<TenantDbContext>(sp =>
                sp.GetRequiredService<ITenantDbContextFactory>().CreateDbContext());

            builder.Services.AddServices();

            builder.Services.AddIdentityCore<ApplicationUser>()
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<TenantDbContext>();

            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName)
                ?? throw new InvalidOperationException("JWT configuration is missing."));

            builder.Services.AddAuthenticationAndAuthorization(builder.Configuration);


            // 5 محاولات login في الدقيقة لكل IP
            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1) }));
            });



            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "University Management System API V1"));

                var url = "https://localhost:7070/Swagger";
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
                await DevSeeder.SeedStudentsAsync(app.Services, app.Configuration);
                await DevSeeder.SeedEmployeesAsync(app.Services, app.Configuration);
                await DevSeeder.SeedRolesAsync(app.Services);
            }

            app.UseHttpsRedirection();
            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseMiddleware<TenantResolutionMiddleware>();
            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }
    }
}