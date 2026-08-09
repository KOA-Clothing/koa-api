using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Queries.GetAllAddresses
{
    public class GetAllAddressesCommand : IRequest<Result<List<GetAllAddressesResponse>>>
    {
    }
}
