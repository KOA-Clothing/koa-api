using Domain.Behaviors;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Address.Commands.Update
{
    public class UpdateAddressCommand : IRequest<Result<UpdateAddressResponse>>
    {
        public Guid AddressId { get; set; } = Guid.Empty;
        public string Label { get; set; } = string.Empty;
        public string HouseNo { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
        public string Zipcode { get; set; } = string.Empty;
        public AddressType Type { get; set; }

        //public string Country { get; set; } = "Sri Lanka";

    }
}
