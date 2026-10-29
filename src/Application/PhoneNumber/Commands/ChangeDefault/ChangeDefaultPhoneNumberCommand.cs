using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Commands.ChangeDefault
{
    public class ChangeDefaultPhoneNumberCommand : IRequest<Result<ChangeDefaultPhoneNumberResponse>>
    {
        public Guid NewDefaultPhoneNumberId { get; set; } = Guid.Empty;
    }
}
