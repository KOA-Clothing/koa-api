using Api.Extensions;
using Application.Address.Commands.Delete;
using Application.Address.Commands.Update;
using Application.Users.Commands.ChangeDefaultAddress;
using Application.Users.Commands.CreateAddress;
using Application.Users.Queries.GetAddressById;
using Application.Users.Queries.GetAllAddresses;
using Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/user")]
    [Authorize]
    public class AddressController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AddressController(
            IMediator mediator
            )
        {
            _mediator = mediator;
        }

        [HttpGet("address/all")]
        [Authorize]
        public async Task<IActionResult> GetAllAsync(CancellationToken ct)
        {
            var command = new GetAllAddressesCommand();
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpGet("address/{addressId:Guid}")]
        [Authorize]
        public async Task<IActionResult> GetByIdAsync([FromRoute] Guid addressId, CancellationToken ct)
        {
            var command = new GetAddressByIdCommand { AddressId = addressId };
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("address/create")]
        [Authorize]
        public async Task<IActionResult> CreateAsync(CreateAddressCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("address/{addressId:Guid}/update")]
        [Authorize]
        public async Task<IActionResult> UpdateAsync([FromRoute] Guid addressId, UpdateAddressCommand command, CancellationToken ct)
        {
            command.AddressId = addressId;
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpDelete("address/{addressId:Guid}")]
        [Authorize]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid addressId, CancellationToken ct)
        {
            var command = new DeleteAddressCommand { AddressId = addressId };
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("address/{addressId:Guid}/set-default")]
        [Authorize]
        public async Task<IActionResult> ChangeDefaultAsync([FromRoute] Guid addressId, CancellationToken ct)
        {
            var command = new ChangeDefaultAddressCommand { NewDefaultAddressId = addressId };
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
