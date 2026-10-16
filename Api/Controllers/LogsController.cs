using Api.Extensions;
using Application.Logs.Queries.GetPagedLogsResult;
using Application.Product.Queries.GetPagedResult;
using Domain.Enums;
using Domain.Models.Filters;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/logs")]
    [Authorize]
    public class LogsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LogsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedResultAsync(CancellationToken ct,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            //var filter = new ProductFilter
            //{
            //    ProductId = productId,
            //    Gender = gender,
            //    AgeGroup = ageGroup,
            //    Status = status,
            //    IsActive = isActive,
            //    IsFeatured = isFeatured,
            //};

            var query = new GetPagedLogsQuery(pageIndex, pageSize);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }
    }
}
