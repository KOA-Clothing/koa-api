using Application.Category.Commands.Update;
using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.Delete
{
    public record DeleteDesignCommand(
        Guid DesignId
    ) : IRequest<Result<DeleteDesignResponse>>;
}
