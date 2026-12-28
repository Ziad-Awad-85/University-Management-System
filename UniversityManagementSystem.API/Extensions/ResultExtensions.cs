using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.Service.Results;

namespace UniversityManagementSystem.API.Extensions
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult<T>(
            this ControllerBase controller,
            Result<T> result,
            int successStatusCode = StatusCodes.Status200OK)
        {
            if (result.IsSuccess)
            {
                if (successStatusCode == StatusCodes.Status204NoContent)
                    return controller.NoContent();

                return controller.StatusCode(successStatusCode, result.Data);
            }

            return result.ErrorType switch
            {
                ErrorType.Validation => controller.BadRequest(result),

                ErrorType.NotFound => controller.NotFound(result),

                ErrorType.Conflict => controller.Conflict(result),

                ErrorType.Unauthorized => controller.Unauthorized(result),

                ErrorType.Forbidden => controller.StatusCode(StatusCodes.Status403Forbidden, result),

                ErrorType.Failure => controller.StatusCode(StatusCodes.Status500InternalServerError, result),

                _ => controller.StatusCode(StatusCodes.Status500InternalServerError, result)
            };
        }
    }
}