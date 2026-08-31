using Api.Extensions;
using Application.Authentication.Queries.Me;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public UserController(
            IMediator mediator, 
            IConfiguration configuration
            )
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpGet("me")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetMyProfile(CancellationToken ct)
        {
            var query = new GetMyProfileQuery();
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }
    }
}
