using Domain.Behaviors;
using Domain.Configurations;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Services;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using static Application.Authentication.Commands.Login.LoginResponse;

namespace Application.Authentication.Commands.Login
{
    public class LoginHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly ISha256HashingService _sha256HashingService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly JwtSettings _jwtSettings;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserContext _userContext;

        public LoginHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            ISha256HashingService sha256HashingService,
            IRefreshTokenRepository refreshTokenRepository,
            IOptions<JwtSettings> jwtSettings,
            IAuditLogRepository auditLogRepository,
            IUserContext userContext
            )
        {
            _userRepository = userRepository; 
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _sha256HashingService = sha256HashingService;
            _refreshTokenRepository = refreshTokenRepository;
            _jwtSettings = jwtSettings.Value;
            _auditLogRepository = auditLogRepository;
            _userContext = userContext;
        }

        public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken ct)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email, ct);
            if (user == null)
            {
                return Result<LoginResponse>.Failure("Invalid email or password.", ErrorCodes.InvalidCredentials);
            }

            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                return Result<LoginResponse>.Failure("Invalid email or password.", ErrorCodes.InvalidCredentials);
            }

            if (!user.IsActive)
            {
                return Result<LoginResponse>.Failure("Account is deactivated.", ErrorCodes.AccountDeactivated);
            }

            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();
            var refreshTokenHash = _sha256HashingService.ComputeHash(refreshToken);

            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = refreshTokenHash,
                IpAddress = request.IpAddress,
                ExpiresAt = DateTimeOffset.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays),
                CreatedAt = DateTimeOffset.UtcNow, 
                RevokedAt = null,
                ReplacedByTokenId = null
            };

            var newRefreshToken = await _refreshTokenRepository.AddAsync(refreshTokenEntity, ct);

            if(newRefreshToken == null) {
                return Result<LoginResponse>.Failure("Failed to generate refresh token.", ErrorCodes.FailedToGenerateRefreshToken);
            }

            var clientIp = _userContext.GetClientIp();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                Email = user.Email,
                RefresTokenId = newRefreshToken.Id,
                AccessToken = accessToken,
                AccessTokenExpiry = DateTimeOffset.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
                RefreshTokenExpiry = newRefreshToken.ExpiresAt,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Action = AuditLogActions.UserLoggedin,
                EntityId = newRefreshToken.Id,
                Values = auditLogValues,
                Description = $"User {user.Email} logged in and received new refresh token.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            var response = new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiry = DateTimeOffset.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
                RefreshTokenExpiry = newRefreshToken.ExpiresAt,
                User = new UserInfo
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Role = user.Role?.Name ?? string.Empty
                }
            };
            return Result<LoginResponse>.Success(response);
        }
    }
}
