using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Application.Category.Commands.Update
{
    public record UpdateCategoryCommand(
        Guid CategoryId,
        string Name,
        string? Description,
        string? SizeGuideUrl,
        int SortOrder
    ) : IRequest<Result<CategoryDto>>;
}
