// Entities/Payment.cs
using ECommerce.Api.Entities.Enums;

namespace ECommerce.Api.Entities;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public PaymentMethod Method { get; set; } = PaymentMethod.CashOnDelivery;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public decimal Amount { get; set; }
    public DateTime? PaidAt { get; set; }

    public Order Order { get; set; } = null!;
}