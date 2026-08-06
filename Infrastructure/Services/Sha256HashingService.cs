using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services
{
    public class Sha256HashingService : ISha256HashingService
    {
        public string ComputeHash(string input)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hashBytes);
        }

        public bool VerifyHash(string input, string hash)
        {
            var computedHash = ComputeHash(input);
            return string.Equals(computedHash, hash);
        }
    }
}
