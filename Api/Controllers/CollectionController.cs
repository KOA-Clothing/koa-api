using Api.Extensions;
using Application.Collection.Commands.AddItemToCollection;
using Application.Collection.Commands.Create;
using Application.Collection.Commands.DeleteCollection;
using Application.Collection.Commands.DeleteItemFromCollection;
using Application.Collection.Commands.ToggleCollectionActiveStatus;
using Application.Collection.Commands.Update;
using Application.Collection.Queries.GetAll;
using Application.Collection.Queries.GetCollectionInfoById;
using Application.Collection.Queries.GetCollectionItems;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/collections")]
    [Authorize(Roles = "admin")]
    public class CollectionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CollectionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCollections(CancellationToken ct,
            [FromQuery] string search = "",
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            var query = new GetAllCollectionsQuery(pageIndex, pageSize, search);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCollection(CreateCollectionCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpGet("{collectionId:guid}")]
        public async Task<IActionResult> GetCollectionItems([FromRoute] Guid collectionId, CancellationToken ct)
        {
            var query = new GetCollectionItemsQuery(collectionId);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpGet("{collectionId:guid}/info")]
        public async Task<IActionResult> GetCollectionInfo([FromRoute] Guid collectionId, CancellationToken ct)
        {
            var query = new GetCollectionInfoByIdQuery(collectionId);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpPatch("{collectionId:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid collectionId, UpdateCollectionCommand command, CancellationToken ct)
        {
            var commandWithId = command with { CollectionId = collectionId };
            var result = await _mediator.Send(commandWithId, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{collectionId:guid}")]
        public async Task<IActionResult> DeleteCollection([FromRoute] Guid collectionId, CancellationToken ct)
        {
            var command = new DeleteCollectionCommand(collectionId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPatch("{collectionId:guid}/toggle-active-status")]
        public async Task<IActionResult> ToggleActiveStatus([FromRoute] Guid collectionId, CancellationToken ct)
        {
            var command = new ToggleCollectionActiveStatusCommand(collectionId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{collectionId:guid}/items/{productId:guid}")]
        public async Task<IActionResult> DeleteItemFromCollection([FromRoute] Guid collectionId, [FromRoute] Guid productId, CancellationToken ct)
        {
            var command = new DeleteItemFromCollectionCommand(collectionId, productId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("{collectionId:guid}/items/{productId:guid}")]
        public async Task<IActionResult> AddItemToCollection([FromRoute] Guid collectionId, [FromRoute] Guid productId, CancellationToken ct)
        {
            var command = new AddItemToCollectionCommand(collectionId, productId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
