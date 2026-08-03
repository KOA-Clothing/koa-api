using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if(!await context.Roles.AnyAsync())
            {
                var roles = new List<Role>
                {
                    new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = "Admin",
                        Description = "Administrator role with full permissions",
                        Permissions = new Dictionary<string, bool>
                        {
                            // wild cards to access all functionalities
                            { "all:all", true },
                            //wild card to access all admin functionalities
                            { "admin:access", true }
                        },
                        CreatedAt = DateTimeOffset.UtcNow,
                        UpdatedAt = DateTimeOffset.UtcNow
                    },
                    new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = "Owner",
                        Description = "Owner of the organization with permissions to all management functionalities",
                        Permissions = new Dictionary<string, bool>
                        {
                            //wild card to access all owner related functionalities
                            { "Owner:access", true }
                        },
                        CreatedAt = DateTimeOffset.UtcNow,
                        UpdatedAt = DateTimeOffset.UtcNow
                    },
                    new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = "Moderator",
                        Description = "Moderator assigned to manage only certain areas of the application",
                        Permissions = new Dictionary<string, bool>
                        {
                            //wild card to access all moderator related functionalities
                            { "Moderator:access", true }
                        },
                        CreatedAt = DateTimeOffset.UtcNow,
                        UpdatedAt = DateTimeOffset.UtcNow
                    },
                    new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = "Customer",
                        Description = "Regular customer with limited permissions",
                        Permissions = new Dictionary<string, bool>
                        {
                            //wild card to access all customer related functionalities
                            { "Customer:access", true }
                        },
                        CreatedAt = DateTimeOffset.UtcNow,
                        UpdatedAt = DateTimeOffset.UtcNow
                    },
                };
                await context.Roles.AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }
        }
    }
}
