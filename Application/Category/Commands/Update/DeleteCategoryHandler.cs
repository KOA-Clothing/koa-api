using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Commands.Update
{
    public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, Result<DeleteCategoryResponse>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserContext _userContext;
        private readonly ISupabaseStorageService _supabaseStorageService;

        public DeleteCategoryHandler(
            ICategoryRepository categoryRepository,
            IUserContext userContext,  
            ISupabaseStorageService supabaseStorageService
            )
        {
            _categoryRepository = categoryRepository;
            _userContext = userContext;
            _supabaseStorageService = supabaseStorageService;
        }

        public async Task<Result<DeleteCategoryResponse>> Handle(DeleteCategoryCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<DeleteCategoryResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            // After implementing Products table,
            // we should check if there are any products associated with this category before allowing deletion.

            var current = await _categoryRepository.GetByIdAsync(request.CategoryId, ct);
            if (current == null)
            {
                return Result<DeleteCategoryResponse>.Failure("Category not found.", ErrorCodes.ResourceNotFound);
            }

            var deleted = await _categoryRepository.DeleteAsync(current, ct);
            if (deleted == null)
            {
                return Result<DeleteCategoryResponse>.Failure("Failed to delete category.", ErrorCodes.OperationFailed);

            }

            if(!string.IsNullOrEmpty(deleted.SizeGuideUrl))
            {
                await _supabaseStorageService.DeleteImageAsync(deleted.SizeGuideUrl, ct);
            }

            return Result<DeleteCategoryResponse>.Success(new DeleteCategoryResponse
            {
                Id = deleted.Id,
                Name = deleted.Name,
                DeletedAt = deleted.DeletedAt
            });
        }
    }
}
