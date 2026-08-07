using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace Application.Authentication.Commands.Register
{
    public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, Result<RegisterUserResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IEmailService _emailService;
        private readonly ITokenService _tokenService;
        private readonly IEmailVerificationRepository _emailVerificationRepository;
        private readonly ISha256HashingService _sha256HashingService;

        public RegisterUserHandler(
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IPasswordHasher passwordHasher,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository,
            IEmailService emailService,
            ITokenService tokenService,
            IEmailVerificationRepository emailVerificationRepository,
            ISha256HashingService sha256HashingService
            )
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _passwordHasher = passwordHasher;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
            _emailService = emailService;
            _tokenService = tokenService;
            _emailVerificationRepository = emailVerificationRepository;
            _sha256HashingService = sha256HashingService;
        }

        public async Task<Result<RegisterUserResponse>> Handle(RegisterUserCommand request, CancellationToken ct)
        {
            var isEmailTaken = await _userRepository.IsEmailExistAsync(request.Email, ct);

            if (isEmailTaken)
            {
                return Result<RegisterUserResponse>.Failure("Email is already taken.", ErrorCodes.DuplicateEmail);
            }

            var defaultRole = await _roleRepository.GetDefaultAsync(ct);

            if(defaultRole == null)
            {
                return Result<RegisterUserResponse>.Failure("Default role is not set.", ErrorCodes.DefaultRoleNotSet);
            }

            var newUser = await _userRepository.AddAsync(new Domain.Entities.User
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                FirstName = request.FirstName,
                LastName = request.LastName,
                RoleId = defaultRole.Id,
                IsActive = true,
                IsVerified = false,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
            }, ct);

            if(newUser == null)
            {
                return Result<RegisterUserResponse>.Failure("Registration failed.", ErrorCodes.RegistrationFailed);
            }

            var clientIp = _userContext.GetClientIp();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                Email = newUser.Email,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                Role = newUser.Role.Name
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = newUser.Id,
                Action = AuditLogActions.UserRegistered,
                EntityId = newUser.Id,
                Values = auditLogValues,
                Description = $"User {newUser.Email} registered.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            var emailVerificationToken = _tokenService.GenerateEmailVerificationToken();
            var emailVerificationTokenHash = _sha256HashingService.ComputeHash(emailVerificationToken);
            var isEmailSent = await _emailService.SendVerificationEmailAsync(newUser.Email, emailVerificationToken, ct);
            
            if(isEmailSent)
            {
                var emailVerification = await _emailVerificationRepository.AddAsync(new EmailVerification
                {
                    Id = Guid.NewGuid(),
                    UserId = newUser.Id,
                    TokenHash = emailVerificationTokenHash,
                    CreatedAt = DateTimeOffset.UtcNow,
                    ExpiresAt = DateTimeOffset.UtcNow.AddHours(24),
                }, ct);

                var verificationAuditLogValues = JsonSerializer.Serialize(new
                {
                    Email = newUser.Email,
                    createdAt = emailVerification.CreatedAt,
                    ExpiresAt = emailVerification.ExpiresAt
                });

                await _auditLogRepository.AddAsync(new AuditLog
                {
                    Id = Guid.NewGuid(),
                    UserId = newUser.Id,
                    Action = AuditLogActions.EmailVerificationSent,
                    EntityId = emailVerification.Id,
                    Values = verificationAuditLogValues,
                    Description = $"Email verification sent to {newUser.Email}.",
                    IpAddress = clientIp,
                    CreatedAt = DateTimeOffset.UtcNow,
                }, ct);
            }

            return Result<RegisterUserResponse>.Success(new RegisterUserResponse
            {
                UserId = newUser.Id,
                Email = newUser.Email,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                Role = defaultRole.Name
            });
        }
    }
}
