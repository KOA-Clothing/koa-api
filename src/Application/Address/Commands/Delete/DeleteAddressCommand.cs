using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Address.Commands.Delete
{
    public class DeleteAddressCommand : IRequest<Result<DeleteAddressResponse>>
    {
        public Guid AddressId { get; set; }
    }
}
