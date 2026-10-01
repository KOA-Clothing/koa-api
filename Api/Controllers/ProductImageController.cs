using Api.Extensions;
using Application.ProductImage.Commands.ChangePrimaryImage;
using Application.ProductImage.Commands.Create;
using Application.ProductImage.Commands.Delete;
using Application.ProductImage.Queries.GetImagesById;
using Application.ProductImage.Queries.GetPagedResult;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/product-images")]
    [Authorize]
    public class ProductImageController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductImageController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedResultAsync(CancellationToken ct,
            [FromQuery] string search = "",
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            var query = new GetPagedProductImagesTableDataQuery(pageIndex, pageSize, search);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpGet("{productId:Guid}")]
        public async Task<IActionResult> GetByProductId([FromRoute] Guid productId, CancellationToken ct)
        {
            var query = new GetProductImagesByProductIdQuery(productId);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductImageCommand command, CancellationToken ct)   
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPatch("{productId:Guid}/change-primary")]
        public async Task<IActionResult> ChangePrimary([FromRoute] Guid productId,ChangePrimaryImageCommand command, CancellationToken ct)
        {
            var commandWithId = command with { ProductId = productId };
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{productId:Guid}/images/{imageId:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid productId, [FromRoute] Guid imageId, DeleteProductImageCommand command, CancellationToken ct)
        {
            var commandWithId = command with { ProductId = productId, ProductImageId = imageId };
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
