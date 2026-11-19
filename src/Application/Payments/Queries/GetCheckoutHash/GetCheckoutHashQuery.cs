using Amazon.Runtime.Internal;
using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Payments.Queries.GetCheckoutHash
{
    public record GetCheckoutHashQuery(
        Guid OrderId
        ) : IRequest<Result<GetCheckoutHashResponse>>;
}
