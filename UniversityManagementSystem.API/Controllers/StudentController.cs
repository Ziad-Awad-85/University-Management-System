using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.Service.Handlers.Interfaces;

namespace UniversityManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController(IStudentHandler _studentHandler) : ControllerBase
    {
        [HttpGet("GetStudent")]
        public async Task<IActionResult> GetStudent(CancellationToken cancellationToken)
        {
            var response = await _studentHandler.GetStudentAsync(cancellationToken);
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
    }
}
