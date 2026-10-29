using Domain.Behaviors;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.CreateAddress
{
    public class CreateAddressCommand : IRequest<Result<CreateAddressResponse>>
    {
        public string Label { get; set; } = string.Empty;
        public string HouseNo { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string City { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
        public string Zipcode { get; set; } = string.Empty;
        public AddressType Type { get; set; }

        //public string Country { get; set; } = "Sri Lanka";
    }
}
