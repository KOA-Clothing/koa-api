using Application.Address.Commands.Delete;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Commands.Delete
{
    public class DeletePhoneNumberHandler : IRequestHandler<DeletePhoneNumberCommand, Result<DeletePhoneNumberResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IPhoneNumberRepository _phonenumberRepository;

        public DeletePhoneNumberHandler(
            IPhoneNumberRepository phonenumberRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository
            )
        {
            _phonenumberRepository = phonenumberRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<DeletePhoneNumberResponse>> Handle(DeletePhoneNumberCommand request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();

            if (userId == Guid.Empty)
            {
                return Result<DeletePhoneNumberResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var deleted = await _phonenumberRepository.DeleteAsync(request.PhoneNumberId, ct);

            if (deleted == null || deleted.DeletedAt == null)
            {
                return Result<DeletePhoneNumberResponse>.Failure("Failed to delete.", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();
            var userEmail = _userContext.GetUserEmail();

            // Add audit log
            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Action = AuditLogActions.PhoneNumberDeleted,
                EntityId = deleted.Id,
                Description = $"User {userEmail} deleted the phone number {deleted.Id}.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            // after implementing the orders table, set the last used orderID as the primary for this user if he deletes
            return Result<DeletePhoneNumberResponse>.Success(new DeletePhoneNumberResponse
            {
                PhoneNumberId = deleted.Id,
                DeletedAt = deleted.DeletedAt,
            });
        }
    }
}
