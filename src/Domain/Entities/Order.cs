using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("orders")]
    public class Order
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(50)]
        [Column("order_number")]
        public string OrderNumber { get; set; } = null!;

        [Required]
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Required]
        [Column("address_id")]
        public Guid AddressId { get; set; }

        [Column("status")]
        public OrderStatus Status { get; set; } = OrderStatus.PENDING;

        [Column("payment_status")]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.PENDING;

        [Column("subtotal")]
        public decimal Subtotal { get; set; }

        [Column("discount_amount")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column("shipping_fee")]
        public decimal ShippingFee { get; set; } = 0;

        [Column("tax_amount")]
        public decimal TaxAmount { get; set; } = 0;

        [Column("total_amount")]
        public decimal TotalAmount { get; set; }

        [Column("notes", TypeName = "text")]
        public string? Notes { get; set; }

        /// <summary>
        /// Time at which the payment reservation expires and the order may be cancelled.
        /// Null once payment has been confirmed or the reservation has been released.
        /// </summary>
        [Column("reserved_until")]
        public DateTimeOffset? ReservedUntil { get; set; }

        [StringLength(255)]
        [Column("cancel_reason")]
        public string? CancelReason { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        // Snapshot Fields
        [Column("delivery_address_string")]
        public string DeliveryAddressString { get; set; } = null!;

        // Navigation Properties
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;

        [ForeignKey(nameof(AddressId))]
        public Address DeliveryAddress { get; set; } = null!;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // Placeholders for future relationships
        // public ICollection<OrderAddress> OrderAddresses { get; set; } = new List<OrderAddress>();
        public ICollection<OrderStatusHistory> OrderStatusHistory { get; set; } = new List<OrderStatusHistory>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
