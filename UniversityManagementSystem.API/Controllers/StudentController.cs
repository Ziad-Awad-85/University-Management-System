using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController(IStudentService _studentService) : ControllerBase
    {
        [HttpGet("GetStudent")]
        public async Task<IActionResult> GetStudent(CancellationToken cancellationToken)
        {
            var response = await _studentService.GetStudentAsync(cancellationToken);
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
    }
}
