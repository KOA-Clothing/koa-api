using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.Update
{
    public record UpdateDesignCommand(
        Guid DesignId,
        string Name,
        string? Description
    ) : IRequest<Result<DesignDto>>;
}
