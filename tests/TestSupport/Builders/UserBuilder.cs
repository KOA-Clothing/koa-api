using Domain.Entities;

namespace TestSupport.Builders;

/// <summary>
/// Fluent builder for <see cref="User"/> test data.
/// </summary>
public sealed class UserBuilder
{
    private readonly User _user = new()
    {
        Id = Guid.NewGuid(),
        ClerkId = $"user_{Guid.NewGuid():N}",
        Email = $"user_{Guid.NewGuid():N}@example.com",
        FirstName = "Test",
        LastName = "User",
        RoleId = Guid.NewGuid(),
        IsActive = true,
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow,
    };

    public UserBuilder WithId(Guid id)
    {
        _user.Id = id;
        return this;
    }

    public UserBuilder WithClerkId(string clerkId)
    {
        _user.ClerkId = clerkId;
        return this;
    }

    public UserBuilder WithEmail(string email)
    {
        _user.Email = email;
        return this;
    }

    public UserBuilder WithName(string firstName, string lastName)
    {
        _user.FirstName = firstName;
        _user.LastName = lastName;
        return this;
    }

    public UserBuilder WithRole(Guid roleId, string? roleName = null)
    {
        _user.RoleId = roleId;
        if (roleName is not null)
        {
            _user.Role = new Role { Id = roleId, Name = roleName };
        }
        return this;
    }

    public UserBuilder WithExternalAccount(
        Domain.Enums.SsoProvider provider = Domain.Enums.SsoProvider.GOOGLE,
        string? providerUserId = null,
        string? email = null)
    {
        _user.ExternalAccounts.Add(new UserExternalAccount
        {
            Id = Guid.NewGuid(),
            UserId = _user.Id,
            Provider = provider,
            ProviderUserId = providerUserId ?? $"provider_{Guid.NewGuid():N}",
            EmailAddress = email ?? _user.Email,
            CreatedAt = DateTimeOffset.UtcNow,
        });
        return this;
    }

    public UserBuilder Deleted(DateTimeOffset? at = null)
    {
        _user.DeletedAt = at ?? DateTimeOffset.UtcNow;
        return this;
    }

    public User Build() => _user;
}
