using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.Create
{
    public record CreateProductCommand(
        Guid CategoryId,
        string Name,
        string? Description,
        string? SizeGuide,
        decimal CostPrice,
        decimal SellingPrice,
        string? Material,
        string? CareInstructions,
        decimal DiscountPercentage,
        string? MetaTitle,
        string? MetaDescription
    ) : IRequest<Result<ProductDto>>;
}
