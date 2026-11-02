using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Logs.Queries.GetPagedLogsResult
{
    public class GetPagedLogsHandler : IRequestHandler<GetPagedLogsQuery, Result<PaginatedData<LogDto>>>
    {
        public GetPagedLogsHandler()
        {

        }

        public async Task<Result<PaginatedData<LogDto>>> Handle(GetPagedLogsQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
