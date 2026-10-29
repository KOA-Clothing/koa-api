using Domain.Enums;

namespace Application.Address.Commands.Update
{
    public class UpdateAddressResponse
    {
        public Guid Id { get; set; }
        public string Label { get; set; } = string.Empty;
        public string HouseNo { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string City { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
        public string Zipcode { get; set; } = string.Empty;
        public AddressType Type { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }

        //public string Country { get; set; } = "Sri Lanka";

    }
}
