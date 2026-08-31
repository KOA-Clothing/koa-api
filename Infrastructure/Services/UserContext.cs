using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Infrastructure.Services
{
    public class UserContext : IUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;

        public UserContext(IHttpContextAccessor httpContextAccessor, IUserRepository userRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
        }

        public string GetClerkUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null)
                return string.Empty;

            return user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? string.Empty;
        }

        public Guid GetUserId()
        {
            var clerkUserId = GetClerkUserId();

            if (string.IsNullOrEmpty(clerkUserId))
                return Guid.Empty;

            var user = _userRepository.GetByClerkUserIdAsync(clerkUserId).GetAwaiter().GetResult();
            return user?.Id ?? Guid.Empty;
        }

        public string GetUserEmail()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null)
                return string.Empty;

            return user.FindFirst(ClaimTypes.Email)?.Value
                ?? user.FindFirst(JwtRegisteredClaimNames.Email)?.Value
                ?? string.Empty;
        }

        public string GetClientIp()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null)
                return "unknown";

            var forwardedHeader = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedHeader))
                return forwardedHeader.Split(',')[0].Trim();

            return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }
    }
}
