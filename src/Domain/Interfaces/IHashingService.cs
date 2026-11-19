using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IHashingService
    {
        string GetMd5(string input);
    }
}
