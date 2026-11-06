using Api.Extensions;
using Application.Catalogue.Queries.GetAllCategories;
using Application.Catalogue.Queries.GetAllCollections;
using Application.Catalogue.Queries.GetCollectionItems;
using Application.Catalogue.Queries.GetDiscountedProducts;
using Application.Catalogue.Queries.GetFeaturedProducts;
using Application.Catalogue.Queries.GetProduct;
using Application.Catalogue.Queries.SearchProducts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/catalogue")]
    [AllowAnonymous]
    public class CatalogueController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CatalogueController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("collections")]
        public async Task<IActionResult> GetCollections(CancellationToken ct)
        {
            var query = new GetCollectionsQuery();
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpGet("collections/{collectionId:guid}")]
        public async Task<IActionResult> GetCollectionItems(Guid collectionId, CancellationToken ct)

        {
            var query = new GetCollectionItemsQuery(collectionId);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpGet("products")]
        public async Task<IActionResult> SearchProducts(
            [FromQuery] string? searchTerm = "",
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            var query = new SearchProductsQuery(searchTerm ?? string.Empty, pageIndex, pageSize);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpGet("products/{productId:guid}")]
        public async Task<IActionResult> GetProduct(Guid productId, CancellationToken ct)
        {
            var query = new GetProductQuery(productId);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        // For the landing page
        [HttpGet("products/featured")]
        public async Task<IActionResult> GetFeaturedProducts(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 4,
            CancellationToken ct = default)
        {
            var query = new GetFeaturedProductsQuery(pageIndex, pageSize);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpGet("products/discounted")]
        public async Task<IActionResult> GetDiscountedProducts(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 4,
            CancellationToken ct = default)
        {
            var query = new GetDiscountedProductsQuery(pageIndex, pageSize);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpGet("products/by-categories")]
        public async Task<IActionResult> GetCategories(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 4,
            CancellationToken ct = default)
        {
            var query = new GetAllCategoriesQuery(pageIndex, pageSize);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }
    }
}
