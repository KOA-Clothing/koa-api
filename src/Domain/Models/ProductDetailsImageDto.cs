namespace Domain.Models
{
    public class ProductDetailsImageDto
    {
        public Guid Id { get; set; }
        public Guid? ColorId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public bool IsPrimary { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
