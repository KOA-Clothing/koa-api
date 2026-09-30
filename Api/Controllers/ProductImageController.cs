using Api.Extensions;
using Application.ProductImage.Commands.Create;
using Application.ProductImage.Queries.GetPagedResult;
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
            //var filter = new ProductVariantFilter
            //{
            //    ProductId = productId,
            //    ColorId = colorId,
            //};

            var query = new GetPagedProductImagesQuery(pageIndex, pageSize, search);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductImageCommand command, CancellationToken ct)   
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
