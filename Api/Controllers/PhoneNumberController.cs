using Api.Extensions;
using Application.PhoneNumber.Commands.ChangeDefault;
using Application.PhoneNumber.Commands.Create;
using Application.PhoneNumber.Commands.Delete;
using Application.PhoneNumber.Commands.Update;
using Application.PhoneNumber.Queries.GetAll;
using Application.PhoneNumber.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/user/phone-number")]
    [Authorize]
    public class PhoneNumberController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PhoneNumberController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("all")]
        [Authorize]
        public async Task<IActionResult> GetAllAsync(CancellationToken ct)
        {
            var command = new GetAllPhoneNumbersCommand();
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpGet("{phoneNumberId:Guid}")]
        [Authorize]
        public async Task<IActionResult> GetByIdAsync([FromRoute] Guid phoneNumberId, CancellationToken ct)
        {
            var command = new GetPhoneNumberByIdCommand { PhoneNumberId = phoneNumberId };
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("create")]
        [Authorize]
        public async Task<IActionResult> CreateAsync(CreatePhoneNumberCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("{phoneNumberId:Guid}/update")]
        [Authorize]
        public async Task<IActionResult> UpdateAsync([FromRoute] Guid phoneNumberId, UpdatePhoneNumberCommand command, CancellationToken ct)
        {
            command.PhoneNumberId = phoneNumberId;
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpDelete("address/{phoneNumberId:Guid}")]
        [Authorize]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid phoneNumberId, CancellationToken ct)
        {
            var command = new DeletePhoneNumberCommand { PhoneNumberId = phoneNumberId };
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        [HttpPost("{phoneNumberId:Guid}/set-default")]
        [Authorize]
        public async Task<IActionResult> ChangeDefaultAsync([FromRoute] Guid phoneNumberId, CancellationToken ct)
        {
            var command = new ChangeDefaultPhoneNumberCommand { NewDefaultPhoneNumberId = phoneNumberId };
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
