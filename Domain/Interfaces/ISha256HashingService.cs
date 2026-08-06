using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface ISha256HashingService
    {
        string ComputeHash(string input);
        bool VerifyHash(string input, string hash);
    }
}
