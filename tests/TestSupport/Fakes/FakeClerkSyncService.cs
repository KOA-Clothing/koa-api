using Domain.Interfaces;

namespace TestSupport.Fakes;

/// <summary>
/// Records Clerk sync calls. Optionally throws to exercise failure paths.
/// </summary>
public sealed class FakeClerkSyncService : IClerkSyncService
{
    public List<(string ClerkId, string RoleName, bool OnboardingStatus)> MetadataCalls { get; } = [];
    public List<(string ClerkUserId, string FirstName, string LastName)> ProfileCalls { get; } = [];
    public List<(string ClerkUserId, string Password)> PasswordCalls { get; } = [];

    public Exception? ThrowOnSetMetadata { get; set; }

    public Task SetUserMetadataAsync(string clerkId, string roleName, bool onboardingStatus, CancellationToken ct = default)
    {
        if (ThrowOnSetMetadata is not null)
        {
            throw ThrowOnSetMetadata;
        }

        MetadataCalls.Add((clerkId, roleName, onboardingStatus));
        return Task.CompletedTask;
    }

    public Task UpdateUserProfileAsync(string clerkUserId, string firstName, string lastName, CancellationToken ct = default)
    {
        ProfileCalls.Add((clerkUserId, firstName, lastName));
        return Task.CompletedTask;
    }

    public Task UpdatePasswordAsync(string clerkUserId, string password, CancellationToken ct = default)
    {
        PasswordCalls.Add((clerkUserId, password));
        return Task.CompletedTask;
    }
}
