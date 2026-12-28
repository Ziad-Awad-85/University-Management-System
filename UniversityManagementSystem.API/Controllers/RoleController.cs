using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.API.Extensions;
using UniversityManagementSystem.Service.DTOs;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Roles = "Admin")]
    public class RolesController(IRoleService roleService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await roleService.GetAllRolesAsync(cancellationToken);

            return this.ToActionResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddRoleDto addRoleDto)
        {
            var result = await roleService.AddRoleAsync(addRoleDto);

            return this.ToActionResult(result, StatusCodes.Status201Created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, UpdateRoleDto updateRoleDto)
        {
            var result = await roleService.UpdateRoleAsync(id, updateRoleDto);

            return this.ToActionResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await roleService.DeleteRoleAsync(id);

            return this.ToActionResult(result, StatusCodes.Status204NoContent);
        }
    }
}