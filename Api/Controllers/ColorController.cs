using Api.Extensions;
using Application.Category.Commands.Create;
using Application.Category.Commands.ToggleActiveStatus;
using Application.Category.Commands.Update;
using Application.Color.Commands.Create;
using Application.Color.Commands.Delete;
using Application.Color.Commands.ToggleActiveStatus;
using Application.Color.Queries.GetPagedResult;
using Application.Design.Queries.GetPagedResult;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/colors")]
    [Authorize(Roles = "admin")]
    public class ColorController : Controller
    {
        private readonly IMediator _mediator;

        public ColorController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedResultAsync(CancellationToken ct, [FromQuery] string search = "", [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetPagedColorsQuery(pageIndex, pageSize, search);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateColorCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("{colorId:Guid}/toggle-active-status")]
        public async Task<IActionResult> ToggleActiveStatus([FromRoute] Guid colorId, CancellationToken ct)
        {
            var command = new ToggleColorActiveStatusCommand(colorId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{categoryId:Guid}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid categoryId, CancellationToken ct)
        {
            var command = new DeleteColorCommand(categoryId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
