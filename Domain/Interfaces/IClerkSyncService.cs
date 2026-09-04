using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IClerkSyncService
    {
        Task SetUserMetadataAsync(string clerkId, string roleName, bool onboardingStatus, CancellationToken ct = default);
        Task UpdateUserProfileAsync(string clerkUserId, string firstName, string lastName, CancellationToken ct = default);
        Task UpdatePasswordAsync(string clerkUserId, string password, CancellationToken ct = default);

    }
}
