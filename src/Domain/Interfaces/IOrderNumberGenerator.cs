using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IOrderNumberGenerator
    {
        public string GenerateOrderNumber();
    }
}
