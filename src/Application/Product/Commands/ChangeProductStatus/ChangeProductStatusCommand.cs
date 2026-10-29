using Application.Product.Commands.ChangeProductGender;
using Domain.Behaviors;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ChangeProductStatus
{
    public record ChangeProductStatusCommand(
        Guid ProductId,
        ProductStatus NewProductStatus
    ) : IRequest<Result<ChangeProductStatusResponse>>;
}
