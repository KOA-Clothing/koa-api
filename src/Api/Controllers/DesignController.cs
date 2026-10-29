using Api.Extensions;
using Application.Category.Queries.GetAllActive;
using Application.Design.Commands.Create;
using Application.Design.Commands.Delete;
using Application.Design.Commands.ToggleActiveStatus;
using Application.Design.Commands.Update;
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
    [Route("api/v1/designs")]
    [Authorize(Roles = "admin")]
    public class DesignController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DesignController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedResultAsync(CancellationToken ct, 
            [FromQuery] string search = "", 
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] Guid? designId = null,
            [FromQuery] bool? isActive = null)
        {
            var filter = new DesignFilter
            {
                DesignId = designId,
                IsActive = isActive,
            };

            var query = new GetPagedDesignsQuery(pageIndex, pageSize, search, filter);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpGet("all-active")]
        public async Task<IActionResult> GetAllActiveAsync(CancellationToken ct)
        {
            var query = new GetAllActiveDesignsQuery();
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateDesignCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("{designId:Guid}/toggle-active-status")]
        public async Task<IActionResult> ToggleActiveStatus([FromRoute] Guid designId, CancellationToken ct)
        {
            var command = new ToggleDesignActiveStatusCommand(designId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{designId:Guid}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid designId, CancellationToken ct)
        {
            var command = new DeleteDesignCommand(designId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPut("{designId:Guid}")]
        public async Task<IActionResult> UpdateAsync([FromRoute] Guid designId, UpdateDesignCommand command, CancellationToken ct)
        {
            var commandWithId = command with { DesignId = designId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }
    }
}
