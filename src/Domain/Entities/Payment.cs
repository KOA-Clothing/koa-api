using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("payments")]
    public class Payment
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [Column("order_id")]
        public Guid OrderId { get; set; }

        [Column("amount")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(10)]
        [Column("currency")]
        public string Currency { get; set; } = "LKR";

        [Column("method")]
        public PaymentMethod Method { get; set; }

        [Column("status")]
        public PaymentStatus Status { get; set; } = PaymentStatus.PENDING;

        [StringLength(50)]
        [Column("gateway_provider")]
        public string? GatewayProvider { get; set; } = "payhere";

        // PayHere specific: The unique 'payment_id' they return
        [StringLength(255)]
        [Column("gateway_transaction_id")]
        public string? GatewayTransactionId { get; set; }

        // PayHere specific: 'status_code' (2 = Success, 0 = Pending, -1 = Canceled, -2 = Failed, -3 = Chargedback)
        [Column("gateway_status_code")]
        public int? GatewayStatusCode { get; set; }

        // PayHere specific: 'status_message'
        [StringLength(255)]
        [Column("gateway_message")]
        public string? GatewayMessage { get; set; }

        // PayHere specific: 'method' (VISA, MASTER, AMEX, EZCASH, mCash, etc.)
        [StringLength(50)]
        [Column("payment_channel")]
        public string? PaymentChannel { get; set; }

        // PayHere specific: 'card_no' (Masked card number e.g. ************1234)
        [StringLength(20)]
        [Column("masked_card_no")]
        public string? MaskedCardNo { get; set; }

        // PostgreSQL JSONB column to dump the entire raw payload from PayHere's notify_url for debugging
        [Column("gateway_response", TypeName = "jsonb")]
        public string? GatewayResponse { get; set; }

        [StringLength(255)]
        [Column("failure_reason")]
        public string? FailureReason { get; set; }

        [Column("paid_at")]
        public DateTimeOffset? PaidAt { get; set; }

        [Column("refunded_at")]
        public DateTimeOffset? RefundedAt { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("updated_at")]
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        // Navigation Properties
        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; } = null!;
    }
}
