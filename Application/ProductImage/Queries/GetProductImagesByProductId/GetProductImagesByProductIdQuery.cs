using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductImage.Queries.GetImagesById
{
    public record GetProductImagesByProductIdQuery(
        Guid ProductId
        ) : IRequest<Result<ProductImagesCollectionDto>>;
}
