using Api.Extensions;
using Application.Category.Commands.Create;
using Application.Category.Commands.ToggleActiveStatus;
using Application.Category.Commands.Update;
using Application.Color.Commands.Create;
using Application.Color.Commands.Delete;
using Application.Color.Commands.ToggleActiveStatus;
using Application.Color.Commands.Update;
using Application.Color.Queries.GetAllActive;
using Application.Color.Queries.GetPagedResult;
using Application.Design.Queries.GetAll;
using Application.Design.Queries.GetPagedResult;
using Domain.Entities;
using Domain.Models.Filters;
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
        public async Task<IActionResult> GetPagedResultAsync(CancellationToken ct, 
            [FromQuery] string search = "", 
            [FromQuery] int pageIndex = 1, 
            [FromQuery] int pageSize = 10,
            [FromQuery] Guid? colorId = null,
            [FromQuery] bool? isActive = null)
        {
            var filter = new ColorFilter
            {
                ColorId = colorId,
                IsActive = isActive,
            };

            var query = new GetPagedColorsQuery(pageIndex, pageSize, search, filter);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpGet("all-active")]
        public async Task<IActionResult> GetAllActiveAsync(CancellationToken ct)
        {
            var query = new GetAllActiveColorsQuery();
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

        [HttpDelete("{colorId:Guid}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid colorId, CancellationToken ct)
        {
            var command = new DeleteColorCommand(colorId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPut("{colorId:Guid}")]
        public async Task<IActionResult> UpdateAsync([FromRoute] Guid colorId, UpdateColorCommand command, CancellationToken ct)
        {
            var commandWithId = command with { ColorId = colorId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }


    }
}
