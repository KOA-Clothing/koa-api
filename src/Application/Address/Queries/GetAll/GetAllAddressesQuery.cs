using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Queries.GetAllAddresses
{
    public class GetAllAddressesQuery : IRequest<Result<List<AddressDto>>>
    {
    }
}
