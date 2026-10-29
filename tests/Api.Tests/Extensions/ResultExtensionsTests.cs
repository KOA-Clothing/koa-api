

using Api.Extensions;
using Domain.Behaviors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Api.Tests.Extensions;

public class ResultExtensionsTests
{
    public static TheoryData<string, int> MappedErrorCodes => new()
    {
        { ErrorCodes.BadRequest, StatusCodes.Status400BadRequest },
        { ErrorCodes.ValidationFailed, StatusCodes.Status400BadRequest },
        { ErrorCodes.InvalidFormat, StatusCodes.Status400BadRequest },
        { ErrorCodes.MissingRequiredField, StatusCodes.Status400BadRequest },
        { ErrorCodes.InvalidLength, StatusCodes.Status400BadRequest },
        { ErrorCodes.InvalidEmailFormat, StatusCodes.Status400BadRequest },
        { ErrorCodes.InvalidPassword, StatusCodes.Status400BadRequest },
        { ErrorCodes.PasswordTooWeak, StatusCodes.Status400BadRequest },

        { ErrorCodes.Unauthorized, StatusCodes.Status401Unauthorized },
        { ErrorCodes.InvalidCredentials, StatusCodes.Status401Unauthorized },
        { ErrorCodes.InvalidRefreshToken, StatusCodes.Status401Unauthorized },
        { ErrorCodes.TokenExpired, StatusCodes.Status401Unauthorized },
        { ErrorCodes.TokenInvalid, StatusCodes.Status401Unauthorized },
        { ErrorCodes.InvalidToken, StatusCodes.Status401Unauthorized },
        { ErrorCodes.EmailNotVerified, StatusCodes.Status401Unauthorized },

        { ErrorCodes.Forbidden, StatusCodes.Status403Forbidden },
        { ErrorCodes.InsufficientPermissions, StatusCodes.Status403Forbidden },
        { ErrorCodes.AccountDeactivated, StatusCodes.Status403Forbidden },

        { ErrorCodes.NotFound, StatusCodes.Status404NotFound },
        { ErrorCodes.UserNotFound, StatusCodes.Status404NotFound },
        { ErrorCodes.ResourceNotFound, StatusCodes.Status404NotFound },

        { ErrorCodes.Conflict, StatusCodes.Status409Conflict },
        { ErrorCodes.DuplicateEmail, StatusCodes.Status409Conflict },
        { ErrorCodes.DuplicateKey, StatusCodes.Status409Conflict },
        { ErrorCodes.DuplicateName, StatusCodes.Status409Conflict },
        { ErrorCodes.DuplicateSlug, StatusCodes.Status409Conflict },

        { ErrorCodes.InvalidOperation, StatusCodes.Status422UnprocessableEntity },

        { ErrorCodes.InternalError, StatusCodes.Status500InternalServerError },
        { ErrorCodes.DatabaseError, StatusCodes.Status500InternalServerError },
        { ErrorCodes.ConfigurationError, StatusCodes.Status500InternalServerError },
        { ErrorCodes.DependencyFailure, StatusCodes.Status500InternalServerError },
        { ErrorCodes.DefaultRoleNotSet, StatusCodes.Status500InternalServerError },

        { ErrorCodes.ServiceUnavailable, StatusCodes.Status503ServiceUnavailable },
    };

    [Theory]
    [MemberData(nameof(MappedErrorCodes))]
    public void Failure_maps_error_code_to_expected_status(string errorCode, int expectedStatus)
    {
        var result = Result<string>.Failure("failed", errorCode);

        var actionResult = result.ToActionResult();

        var objectResult = actionResult.Should().BeOfType<ObjectResult>().Subject;
        objectResult.StatusCode.Should().Be(expectedStatus);

        var body = JsonSerializer.SerializeToElement(objectResult.Value);
        body.GetProperty("error").GetString().Should().Be("failed");
        body.GetProperty("code").GetString().Should().Be(errorCode);
    }

    [Fact]
    public void Success_returns_200_with_payload()
    {
        var result = Result<string>.Success("ok");

        var actionResult = result.ToActionResult();

        var ok = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);
        ok.Value.Should().Be("ok");
    }

    [Fact]
    public void Unknown_error_code_falls_back_to_500_and_preserves_code()
    {
        var result = Result<string>.Failure("boom", "SOMETHING_NEW");

        var objectResult = result.ToActionResult().Should().BeOfType<ObjectResult>().Subject;

        objectResult.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        var body = JsonSerializer.SerializeToElement(objectResult.Value);
        body.GetProperty("code").GetString().Should().Be("SOMETHING_NEW");
    }

    [Fact]
    public void Missing_error_code_falls_back_to_internal_error()
    {
        var result = Result<string>.Failure("boom");

        var objectResult = result.ToActionResult().Should().BeOfType<ObjectResult>().Subject;

        objectResult.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        var body = JsonSerializer.SerializeToElement(objectResult.Value);
        body.GetProperty("code").GetString().Should().Be(ErrorCodes.InternalError);
    }
}
