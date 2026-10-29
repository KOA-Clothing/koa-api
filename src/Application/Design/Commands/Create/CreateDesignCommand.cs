using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.Create
{
    public record CreateDesignCommand(
        string Name,
        string? Description
    ) : IRequest<Result<DesignDto>>;
}
