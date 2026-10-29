using Api.Extensions;
using Application.Product.Commands.Delete;
using Application.ProductVariant.Commands.Delete;
using Application.ProductVariant.Commands.ToggleActiveStatus;
using Application.ProductVariant.Queries.CheckVariationExists;
using Application.ProductVariant.Queries.GetPagedResult;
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
        public async Task<IActionResult> GetPagedResultAsync(CancellationToken ct, 
            [FromQuery] string search = "", 
            [FromQuery] int pageIndex = 1, 
            [FromQuery] int pageSize = 10,
            [FromQuery] Guid? productId = null,
            [FromQuery] Guid? colorId = null,
            [FromQuery] ClothingSize? size = null)
        {
            var filter = new ProductVariantFilter
            {
                ProductId = productId,
                ColorId = colorId,
                Size = size
            };

            var query = new GetPagedProductVariantsQuery(pageIndex, pageSize, search, filter);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpGet("exists")]
        public async Task<IActionResult> CheckVariationExists(
            [FromQuery] Guid productId,
            [FromQuery] Guid colorId,
            [FromQuery] ClothingSize size,
            CancellationToken ct)
        {
            var query = new CheckVariationExistsQuery(productId, colorId, size);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPatch("{variantId:Guid}/toggle-active-status")]
        public async Task<IActionResult> ToggleActiveStatusAsync([FromRoute] Guid variantId, CancellationToken ct)
        {
            var command = new ToggleProductVariantActiveStatusCommand(variantId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{variantId:Guid}")]
        public async Task<IActionResult> DeleteVariantAsync([FromRoute] Guid variantId, CancellationToken ct)
        {
            var command = new DeleteVariantCommand(variantId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
