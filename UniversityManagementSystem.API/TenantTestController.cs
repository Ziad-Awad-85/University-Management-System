using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TenantTestController : ControllerBase
{
    private readonly ITenantResolver _tenantResolver;
    private readonly ITenantDbContextFactory _factory;

    public TenantTestController(
        ITenantResolver tenantResolver,
        ITenantDbContextFactory factory)
    {
        _tenantResolver = tenantResolver;
        _factory = factory;
    }

    [HttpGet("{studentCode}")]
    public async Task<IActionResult> Test(
        string studentCode,
        CancellationToken cancellationToken)
    {
        var college = await _tenantResolver.ResolveAsync(
            studentCode,
            cancellationToken);

        if (college is null)
            return NotFound("College not found or inactive.");

        await using var context = _factory.CreateDbContext();

        var canConnect = await context.Database.CanConnectAsync(
            cancellationToken);

        return Ok(new
        {
            college.Name,
            college.Code,
            CanConnect = canConnect
        });
    }
}