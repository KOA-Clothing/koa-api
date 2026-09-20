using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Queries.GetAll
{
    public class GetAllActiveDesignsHandler : IRequestHandler<GetAllActiveDesignsQuery, Result<List<DesignDto>>>
    {
        private readonly IDesignRepository _designRepository;
        private readonly IUserContext _userContext;

        public GetAllActiveDesignsHandler(
            IDesignRepository designRepository,
            IUserContext userContext
            )
        {
            _designRepository = designRepository;
            _userContext = userContext;
        }

        public async Task<Result<List<DesignDto>>> Handle(GetAllActiveDesignsQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<List<DesignDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var designs = await _designRepository.GetAllActive(ct);
            var designList = designs.Select(c => new DesignDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            }).ToList();

            return Result<List<DesignDto>>.Success(designList);
        }
    }
}
