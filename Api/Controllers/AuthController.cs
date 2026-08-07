using Api.Extensions;
using Application.Authentication.Commands.Login;
using Application.Authentication.Commands.Logout;
using Application.Authentication.Commands.Refresh;
using Application.Authentication.Commands.Register;
using Application.Authentication.Commands.VerifyEmail;
using Application.Authentication.Queries.Me;
using Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUserContext _userContext;
        private readonly IConfiguration _configuration;

        public AuthController(
            IMediator mediator, 
            IUserContext userContext,
            IConfiguration configuration
            )
        {
            _mediator = mediator;
            _userContext = userContext;
            _configuration = configuration;
        }

        private string RefreshTokenCookieName => _configuration["JwtSettings:RefreshTokenName"] ?? "KOA-Refresh";

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterUserCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginCommand command, CancellationToken ct)
        {
            command.IpAddress = _userContext.GetClientIp();
            var result = await _mediator.Send(command, ct);

            if (result.IsSuccess)
            {
                Response.Cookies.Append(
                    RefreshTokenCookieName,
                    result.Data.RefreshToken,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = result.Data.RefreshTokenExpiry
                    }
                );
            }

            return result.ToActionResult();
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshCommand command, CancellationToken ct)
        {
            command.IpAddress = _userContext.GetClientIp();
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile(CancellationToken ct)
        {
            var query = new GetMyProfileQuery();
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            var refreshToken = Request.Cookies[RefreshTokenCookieName];
            var command = new LogoutCommand { RefreshToken = refreshToken };
            var result = await _mediator.Send(command, ct);

            if (result.IsSuccess)
            {
                Response.Cookies.Delete(RefreshTokenCookieName, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                });
            }

            return result.ToActionResult();
        }

        [HttpPost("verify-email")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyEmail(VerifyEmailCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
