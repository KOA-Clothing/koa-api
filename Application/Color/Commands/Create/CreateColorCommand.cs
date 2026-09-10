using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.Create
{
    public record CreateColorCommand(
        string Name,
        string? HexCode,
        string? SwatchImageUrl
    ) : IRequest<Result<ColorDto>>;
}
