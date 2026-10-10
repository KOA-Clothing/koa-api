using Api.Extensions;
using Application.Design.Queries.GetPagedResult;
using Application.Inventory.Queries.GetPagedResult;
using Domain.Enums;
using Domain.Models.Filters;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
    }
}
