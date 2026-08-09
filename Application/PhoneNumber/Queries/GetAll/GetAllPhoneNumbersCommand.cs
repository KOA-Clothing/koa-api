using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Queries.GetAll
{
    public class GetAllPhoneNumbersCommand : IRequest<Result<List<GetAllPhoneNumbersResponse>>>
    {
    }
}
