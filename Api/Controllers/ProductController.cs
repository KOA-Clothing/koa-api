using Api.Extensions;
using Application.Category.Commands.Create;
using Application.Category.Commands.ToggleActiveStatus;
using Application.Category.Commands.Update;
using Application.Design.Queries.GetPagedResult;
using Application.Product.Commands.ChangeProductAgeGroup;
using Application.Product.Commands.ChangeProductGender;
using Application.Product.Commands.ChangeProductStatus;
using Application.Product.Commands.Create;
using Application.Product.Commands.Delete;
using Application.Product.Commands.LinkDesign;
using Application.Product.Commands.ToggleActiveStatus;
using Application.Product.Commands.ToggleFeaturedstatus;
using Application.Product.Commands.UnlinkDesign;
using Application.Product.Commands.Update;
using Application.Product.Queries.GetAllProducts;
using Application.Product.Queries.GetPagedResult;
using Application.Product.Queries.GetVariantRelatedColors;
using Application.ProductVariant.Commands.Create;
using Domain.Entities;
using Domain.Enums;
using Domain.Models.Filters;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/products")]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedResultAsync(CancellationToken ct, 
            [FromQuery] string search = "", 
            [FromQuery] int pageIndex = 1, 
            [FromQuery] int pageSize = 10,
            [FromQuery] Guid? productId = null,
            [FromQuery] Gender? gender = null,
            [FromQuery] AgeGroup? ageGroup = null,
            [FromQuery] ProductStatus? status = null,
            [FromQuery] bool? isActive = null,
            [FromQuery] bool? isFeatured = null)
        {
            var filter = new ProductFilter
            {
                ProductId = productId,
                Gender = gender,
                AgeGroup = ageGroup,
                Status = status,
                IsActive = isActive,
                IsFeatured = isFeatured,
            };

            var query = new GetPagedProductsQuery(pageIndex, pageSize, search, filter);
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

        [HttpPatch("{productId:Guid}/toggle-featured-status")]
        public async Task<IActionResult> ToggleFeaturedStatus([FromRoute] Guid productId, CancellationToken ct)
        {
            var command = new ToggleProductFeaturedStatusCommand(productId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPatch("{productId:Guid}/change-gender")]
        public async Task<IActionResult> ChangeProductGender([FromRoute] Guid productId, [FromBody] ChangeProductGenderCommand command, CancellationToken ct)
        {
            var commandWithId = command with { ProductId = productId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }

        [HttpPatch("{productId:Guid}/change-age-group")]
        public async Task<IActionResult> ChangeProductAgeGroup([FromRoute] Guid productId, [FromBody] ChangeProductAgeGroupCommand command, CancellationToken ct)
        {
            var commandWithId = command with { ProductId = productId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }

        [HttpPatch("{productId:Guid}/change-product-status")]
        public async Task<IActionResult> ChangeProductStatus([FromRoute] Guid productId, [FromBody] ChangeProductStatusCommand command, CancellationToken ct)
        {
            var commandWithId = command with { ProductId = productId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{productId:Guid}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid productId, CancellationToken ct)
        {
            var command = new DeleteProductCommand(productId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPatch("{productId:Guid}")]
        public async Task<IActionResult> UpdateAsync([FromRoute] Guid productId, UpdateProductCommand command, CancellationToken ct)
        {
            var commandWithId = command with { ProductId = productId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateProductCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("{productId:Guid}/linked-designs")]
        public async Task<IActionResult> LinkDesign([FromRoute] Guid productId, LinkDesignCommand command, CancellationToken ct)
        {
            var commandWithId = command with { ProductId = productId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{productId:Guid}/linked-designs")]
        public async Task<IActionResult> UnlinkDesign([FromRoute] Guid productId, UnlinkDesignCommand command, CancellationToken ct)
        {
            var commandWithId = command with { ProductId = productId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }

        // Product Specific Variants
        [HttpPost("{productId:Guid}/variants")]
        public async Task<IActionResult> CreateVariantAsync([FromRoute] Guid productId, CreateVariantCommand command, CancellationToken ct)
        {
            var commandWithId = command with { ProductId = productId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }

        [HttpGet("{productId:Guid}/variants/related-colors")]
        public async Task<IActionResult> GetVariantRelatedColors([FromRoute] Guid productId, CancellationToken ct)
        {
            var query = new GetVariantRelatedColorsQuery(productId);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        // Get all products
        [HttpPatch("all/category/{categoryId:guid}")]
        public async Task<IActionResult> GetAllProductsByCategory([FromRoute] Guid categoryId, CancellationToken ct)
        {
            var command = new GetAllProductsByCategoryQuery(categoryId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
