using Domain.Behaviors;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Commands.Create
{
    public class CreatePhoneNumberCommand : IRequest<Result<CreatePhoneNumberResponse>>
    {
        public required string Label { get; set; }
        public required string PhoneNumber { get; set; }
        public required PhoneNumberType Type { get; set; }

        //public string CountryCode { get; set; }
    }
}
