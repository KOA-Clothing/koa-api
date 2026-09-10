using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Commands.Update
{
    public record DeleteCategoryCommand(
        Guid CategoryId
    ) : IRequest<Result<DeleteCategoryResponse>>;
}
