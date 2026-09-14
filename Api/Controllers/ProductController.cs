using Api.Extensions;
using Application.Category.Commands.ToggleActiveStatus;
using Application.Design.Queries.GetPagedResult;
using Application.Product.Commands.ToggleActiveStatus;
using Application.Product.Commands.ToggleFeaturedstatus;
using Application.Product.Queries.GetPagedResult;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/products")]
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedResultAsync(CancellationToken ct, [FromQuery] string search = "", [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetPagedProductsQuery(pageIndex, pageSize, search);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPost("{productId:Guid}/toggle-active-status")]
        public async Task<IActionResult> ToggleActiveStatus([FromRoute] Guid productId, CancellationToken ct)
        {
            var command = new ToggleProductActiveStatusCommand(productId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("{productId:Guid}/toggle-featured-status")]
        public async Task<IActionResult> ToggleFeaturedStatus([FromRoute] Guid productId, CancellationToken ct)
        {
            var command = new ToggleProductFeaturedStatusCommand(productId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
