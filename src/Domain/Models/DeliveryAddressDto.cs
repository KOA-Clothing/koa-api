using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class DeliveryAddressDto
    {
        public Guid? Id { get; set; }
        public string? Label { get; set; }
        public string? HouseNo { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? Province { get; set; }
        public string? Zipcode { get; set; }
        public string? Country { get; set; }
    }
}
