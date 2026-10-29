using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.ChangeDefaultAddress
{
    public class ChangeDefaultAddressCommand : IRequest<Result<ChangeDefaultAddressResponse>>
    {
        public Guid NewDefaultAddressId { get; set; } = Guid.Empty;
    }
}
