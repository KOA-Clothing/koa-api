using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Queries.GetAll
{
    public record GetAllActiveDesignsQuery() : IRequest<Result<List<DesignDto>>>;
}
