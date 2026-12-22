
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.DataAccess.Repositories.Central;
using UniversityManagementSystem.DataAccess.Repositories.Central.Interfaces;
using UniversityManagementSystem.Service.Services;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddDbContext<CentralDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("CentralDB"))
                );

            builder.Services.AddScoped<ICollegeService, CollegeService>();
            builder.Services.AddScoped<ITenantResolver, TenantResolver>();
            builder.Services.AddScoped<ITenantProvider, TenantProvider>();
            builder.Services.AddScoped<ICollegeRepository, CollegeRepository>();
            builder.Services.AddScoped<ITenantConnectionResolver, TenantConnectionResolver>();
            builder.Services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();


            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
