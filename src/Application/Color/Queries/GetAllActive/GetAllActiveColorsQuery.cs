using Azure.Core;
using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Queries.GetAllActive
{
    public record GetAllActiveColorsQuery() : IRequest<Result<List<ColorDto>>>;
}
