using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Queries.GetAddressById
{
    public class GetAddressByIdQuery : IRequest<Result<GetAddressByIdResponse>>
    {
        public Guid AddressId { get; set; } = Guid.Empty;
    }
}
