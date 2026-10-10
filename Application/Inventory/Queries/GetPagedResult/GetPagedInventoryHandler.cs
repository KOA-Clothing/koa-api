using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Inventory.Queries.GetPagedResult
{
    public class GetPagedInventoryHandler : IRequestHandler<GetPagedInventoryQuery, Result<PaginatedData<InventoryDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly IInventoryRepository _inventoryRepository;

        public GetPagedInventoryHandler(
            IUserContext userContext, 
            IInventoryRepository inventoryRepository)
        {
            _userContext = userContext;
            _inventoryRepository = inventoryRepository;
        }

        public async Task<Result<PaginatedData<InventoryDto>>> Handle(GetPagedInventoryQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<PaginatedData<InventoryDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var (variants, totalCount) = await _inventoryRepository.GetPagedAsync(request.PageIndex, request.PageSize, request.search, request.filter, ct);

            var inventoryDtos = variants.Select(variant => new InventoryDto
            {
                Id = variant.Inventory?.Id ?? Guid.Empty,
                ProductId = variant.ProductId,
                ProductName = variant.Product.Name,
                Variant = new ProductVariantDto
                {
                    Id = variant.Id,
                    ProductId = variant.ProductId,
                    Sku = variant.Sku,
                    Size = variant.Size,
                    Color = variant.Color != null ? new ColorDto
                    {
                        Id = variant.Color.Id,
                        Name = variant.Color.Name,
                        HexCode = variant.Color.HexCode,
                        SwatchImageUrl = variant.Color.SwatchImageUrl,
                        IsActive = variant.Color.IsActive,
                        CreatedAt = variant.Color.CreatedAt,
                        UpdatedAt = variant.Color.UpdatedAt
                    } : null!,
                    IsActive = variant.IsActive,
                    CreatedAt = variant.CreatedAt,
                    UpdatedAt = variant.UpdatedAt
                },
                Quantity = variant.Inventory?.Quantity ?? 0,
                ReservedQuantity = variant.Inventory?.ReservedQuantity ?? 0,
                LowStockThreshold = variant.Inventory?.LowStockThreshold,
                CreatedAt = variant.Inventory?.CreatedAt ?? default,
                UpdatedAt = variant.Inventory?.UpdatedAt ?? default
            }).ToList();

            var paginatedData = new PaginatedData<InventoryDto>(
                inventoryDtos,
                totalCount,
                request.PageIndex,
                request.PageSize);

            return Result<PaginatedData<InventoryDto>>.Success(paginatedData);
        }
    }
}

