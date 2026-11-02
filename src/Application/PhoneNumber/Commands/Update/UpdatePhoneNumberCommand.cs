using Domain.Behaviors;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Commands.Update
{
    public class UpdatePhoneNumberCommand : IRequest<Result<UpdatePhoneNumberResponse>>
    {
        public Guid PhoneNumberId { get; set; }
        public required string Label { get; set; }
        public required string PhoneNumber { get; set; }
        public required PhoneNumberType Type { get; set; }
    }
}
