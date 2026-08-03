using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using BCryptNet = BCrypt.Net.BCrypt;


namespace Infrastructure.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        private readonly string _hashingSecret;

        public PasswordHasher(IConfiguration configuration)
        {
            _hashingSecret = configuration["PasswordHashing:Secret"]
                ?? throw new InvalidOperationException("Password hashing secret is not configured.");
        }

        public string HashPassword(string plainPassword)
        {
            // Combine password with secret (pepper)
            string passwordWithPepper = plainPassword + _hashingSecret;
            // Use BCrypt with a work factor of 12 (adjust as needed)
            return BCryptNet.HashPassword(passwordWithPepper, workFactor: 12);
        }

        public bool VerifyPassword(string plainPassword, string hashedPassword)
        {
            string passwordWithPepper = plainPassword + _hashingSecret;
            return BCryptNet.Verify(passwordWithPepper, hashedPassword);
        }
    }
}
