using Api.Extensions;
using Application.Users.Queries.Me;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/users")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(
            IMediator mediator, 
            IConfiguration configuration
            )
        {
            _mediator = mediator;
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfileAsync(CancellationToken ct)
        {
            var query = new GetProfileQuery();
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }
    }
}
