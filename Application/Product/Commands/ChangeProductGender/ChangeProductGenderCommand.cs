using Domain.Behaviors;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ChangeProductGender
{
    public record ChangeProductGenderCommand(
        Guid ProductId,
        Gender NewGender
    ) : IRequest<Result<ChangeProductGenderResponse>>;
}
