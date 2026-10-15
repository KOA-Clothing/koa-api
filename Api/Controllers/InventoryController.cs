using Api.Extensions;
using Application.Design.Queries.GetPagedResult;
using Application.Inventory.Commands.AddInventory;
using Application.Inventory.Commands.SetLowStockThreshold;
using Application.Inventory.Queries.GetPagedResult;
using Application.ProductVariant.Commands.Delete;
using Domain.Entities;
using Domain.Enums;
using Domain.Models.Filters;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static System.Net.Mime.MediaTypeNames;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/inventory")]
    [Authorize(Roles = "admin")]
    public class InventoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InventoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedResultAsync(CancellationToken ct,
            [FromQuery] string search = "",
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] Guid? productId = null,
            [FromQuery] Guid? variantId = null,
            [FromQuery] Guid? colorId = null,
            [FromQuery] ClothingSize? size = null)
        {
            var filter = new InventoryFilter
            {
                ProductId = productId,
                VariantId = variantId,
                ColorId = colorId,
                Size = size
            };

            var query = new GetPagedInventoryQuery(pageIndex, pageSize, search, filter);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPatch("{inventoryId:guid}/add")]
        public async Task<IActionResult> AddInventory([FromRoute] Guid inventoryId, AddInventoryCommand command, CancellationToken ct)
        {
            var commandWithId = command with { InventoryId = inventoryId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }

        [HttpPatch("{inventoryId:guid}")]
        public async Task<IActionResult> UpdateLowStockThreshold([FromRoute] Guid inventoryId, SetLowStockThresholdCommand command, CancellationToken ct)
        {
            var commandWithId = command with { InventoryId = inventoryId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }
    }
}
