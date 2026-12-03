using ObjectVault.CleanArchitecture.Application.CustomExceptions;
using FluentResults;
using Microsoft.AspNetCore.Mvc;

namespace ObjectVault.CleanArchitecture.Api
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            if (result.IsSuccess)
                return new OkObjectResult(result.Value);

            var firstError = result.Errors.First();

            if (firstError is NotFoundError)
            {
                return new NotFoundObjectResult(new ProblemDetails
                {
                    Title = "Resource not found",
                    Detail = firstError.Message,
                    Status = 404
                });
            }

            if (firstError is ExternalServiceError)
            {
                return new ObjectResult(new ProblemDetails
                {
                    Title = "External service error",
                    Detail = firstError.Message,
                    Status = 502
                })
                {
                    StatusCode = 502
                };
            }

            return new BadRequestObjectResult(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = string.Join("; ", result.Errors.Select(e => e.Message)),
                Status = 400
            });
        }
    }
}
