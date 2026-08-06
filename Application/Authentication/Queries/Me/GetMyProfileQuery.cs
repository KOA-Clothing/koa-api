using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Queries.Me
{
    public class GetMyProfileQuery : IRequest<Result<GetMyProfileResponse>>
    {
    }
}
