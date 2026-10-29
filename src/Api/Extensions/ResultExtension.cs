using Domain.Behaviors;
using Microsoft.AspNetCore.Mvc;

namespace Api.Extensions
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            if (result.IsSuccess)
            {
                return new OkObjectResult(result.Data);
            }

            var errorResponse = new
            {
                error = result.Error,
                code = result.ErrorCode ?? ErrorCodes.InternalError
            };

            // Map domain error codes to HTTP status codes
            var statusCode = result.ErrorCode switch
            {
                // 400 Bad Request
                ErrorCodes.BadRequest => StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationFailed => StatusCodes.Status400BadRequest,
                ErrorCodes.InvalidFormat => StatusCodes.Status400BadRequest,
                ErrorCodes.MissingRequiredField => StatusCodes.Status400BadRequest,
                ErrorCodes.InvalidLength => StatusCodes.Status400BadRequest,
                ErrorCodes.InvalidEmailFormat => StatusCodes.Status400BadRequest,
                ErrorCodes.InvalidPassword => StatusCodes.Status400BadRequest,
                ErrorCodes.PasswordTooWeak => StatusCodes.Status400BadRequest,

                // 401 Unauthorized
                ErrorCodes.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorCodes.InvalidCredentials => StatusCodes.Status401Unauthorized,
                ErrorCodes.InvalidRefreshToken => StatusCodes.Status401Unauthorized,
                ErrorCodes.TokenExpired => StatusCodes.Status401Unauthorized,
                ErrorCodes.TokenInvalid => StatusCodes.Status401Unauthorized,
                ErrorCodes.InvalidToken => StatusCodes.Status401Unauthorized,
                ErrorCodes.EmailNotVerified => StatusCodes.Status401Unauthorized,

                // 403 Forbidden
                ErrorCodes.Forbidden => StatusCodes.Status403Forbidden,
                ErrorCodes.InsufficientPermissions => StatusCodes.Status403Forbidden,
                ErrorCodes.AccountDeactivated => StatusCodes.Status403Forbidden,

                // 404 Not Found
                ErrorCodes.NotFound => StatusCodes.Status404NotFound,
                ErrorCodes.UserNotFound => StatusCodes.Status404NotFound,
                ErrorCodes.ResourceNotFound => StatusCodes.Status404NotFound,

                // 409 Conflict
                ErrorCodes.Conflict => StatusCodes.Status409Conflict,
                ErrorCodes.DuplicateEmail => StatusCodes.Status409Conflict,
                ErrorCodes.DuplicateKey => StatusCodes.Status409Conflict,
                ErrorCodes.DuplicateName => StatusCodes.Status409Conflict,
                ErrorCodes.DuplicateSlug => StatusCodes.Status409Conflict,

                // 422 Unprocessable Entity
                ErrorCodes.InvalidOperation => StatusCodes.Status422UnprocessableEntity,

                // 500 Internal Server Error
                ErrorCodes.InternalError => StatusCodes.Status500InternalServerError,
                ErrorCodes.DatabaseError => StatusCodes.Status500InternalServerError,
                ErrorCodes.ConfigurationError => StatusCodes.Status500InternalServerError,
                ErrorCodes.DependencyFailure => StatusCodes.Status500InternalServerError,
                ErrorCodes.DefaultRoleNotSet => StatusCodes.Status500InternalServerError,

                // 503 Service Unavailable
                ErrorCodes.ServiceUnavailable => StatusCodes.Status503ServiceUnavailable,

                // Fallback for any unmapped code
                _ => StatusCodes.Status500InternalServerError
            };

            return new ObjectResult(errorResponse)
            {
                StatusCode = statusCode
            };
        }

    }
}