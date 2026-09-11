using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.Update
{
    public record UpdateColorCommand(
        Guid ColorId,
        string Name,
        string? HexCode,
        string? SwatchImageUrl
    ) : IRequest<Result<ColorDto>>;
}
