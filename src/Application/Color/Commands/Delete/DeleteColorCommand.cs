using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.Delete
{
    public record DeleteColorCommand(
        Guid ColorId
    ) : IRequest<Result<DeleteColorResponse>>;
}
