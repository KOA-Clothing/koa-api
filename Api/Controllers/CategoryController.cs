using Api.Extensions;
using Application.Category.Commands.Create;
using Application.Category.Commands.ToggleActiveStatus;
using Application.Category.Commands.Update;
using Application.Category.Queries.GetAll;
using Application.Category.Queries.GetAllActive;
using Domain.Entities;
using Domain.Enums;
using Domain.Models.Filters;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/categories")]
    [Authorize(Roles = "admin")]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedResultAsync(CancellationToken ct, 
            [FromQuery] string search = "", 
            [FromQuery] int pageIndex = 1, 
            [FromQuery] int pageSize = 10,
            [FromQuery] Guid? categoryId = null,
            [FromQuery] bool? isActive = null)
        {
            var filter = new CategoryFilter
            {
                CategoryId = categoryId,
                IsActive = isActive,
            };

            var query = new GetPagedCategoriesQuery(pageIndex, pageSize, search, filter);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateCategoryCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("{categoryId:Guid}/toggle-active-status")]
        public async Task<IActionResult> ToggleActiveStatus([FromRoute] Guid categoryId, CancellationToken ct)
        {
            var command = new ToggleCategoryActiveStatusCommand(categoryId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{categoryId:Guid}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid categoryId, CancellationToken ct)
        {
            var command = new DeleteCategoryCommand(categoryId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPut("{categoryId:Guid}")]
        public async Task<IActionResult> UpdateAsync([FromRoute] Guid categoryId, UpdateCategoryCommand command, CancellationToken ct)
        {
            var commandWithId = command with { CategoryId = categoryId }; 
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }

        [HttpGet("all-active")]
        public async Task<IActionResult> GetAllActiveAsync(CancellationToken ct)
        {
            var query = new GetAllActiveCategoriesQuery();
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }
    }
}
