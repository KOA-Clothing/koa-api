using Api.Extensions;
using Application.Storage.Queries.GetUploadUrl;
using Domain.Models.Storage;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/storage")]
    public class StorageController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StorageController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("upload-url")]
        public async Task<IActionResult> GetUploadUrlAsync([FromBody] GenerateUploadUrlRequest request, CancellationToken ct)
        {
            var query = new GetUploadUrlQuery(request.FileName, request.Folder);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }
    }
}