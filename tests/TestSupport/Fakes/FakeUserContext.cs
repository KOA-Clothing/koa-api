using Domain.Entities;
using Domain.Interfaces;

namespace TestSupport.Fakes;

/// <summary>
/// Deterministic, in-memory <see cref="IUserContext"/> for handler tests.
/// </summary>
public sealed class FakeUserContext : IUserContext
{
    public Guid UserId { get; set; } = Guid.NewGuid();
    public string ClerkUserId { get; set; } = "user_test_clerk_id";
    public string Email { get; set; } = "test@example.com";
    public string ClientIp { get; set; } = "127.0.0.1";

    public Guid GetUserId() => UserId;
    public string GetClerkUserId() => ClerkUserId;
    public string GetUserEmail() => Email;
    public string GetClientIp() => ClientIp;

    public FakeUserContext ForUser(User user)
    {
        UserId = user.Id;
        ClerkUserId = user.ClerkId;
        Email = user.Email;
        return this;
    }

    public FakeUserContext Anonymous()
    {
        UserId = Guid.Empty;
        ClerkUserId = string.Empty;
        Email = string.Empty;
        return this;
    }
}
