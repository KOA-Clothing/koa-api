using Api.Extensions;
using Application.Product.Commands.ToggleActiveStatus;
using Application.Product.Queries.GetPagedResult;
using Application.ProductVariant.Queries.GetPagedResult;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/product-variants")]
    [Authorize]
    public class ProductVariantController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductVariantController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedResultAsync(CancellationToken ct, [FromQuery] string search = "", [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetPagedProductVariantsQuery(pageIndex, pageSize, search);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPatch("{productId:Guid}/toggle-active-status")]
        public async Task<IActionResult> ToggleActiveStatus([FromRoute] Guid productId, CancellationToken ct)
        {
            var command = new ToggleProductActiveStatusCommand(productId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
