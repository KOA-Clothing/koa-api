using Application.Product.Commands.ChangeProductGender;
using Domain.Behaviors;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ChangeProductAgeGroup
{
    public record ChangeProductAgeGroupCommand(
        Guid ProductId,
        AgeGroup NewAgeGroup
    ) : IRequest<Result<ChangeProductAgeGroupResponse>>;
}
