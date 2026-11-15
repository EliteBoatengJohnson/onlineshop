using BagsStore.Domain.Enums;

namespace BagsStore.Domain.Entities;

public class DeliveryZone
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Name { get; set; } = "";
    public decimal Fee { get; set; }
    public int EtaMinDays { get; set; }
    public int EtaMaxDays { get; set; }
    public decimal? FreeOverAmount { get; set; }
    public bool IsFallback { get; set; }
    public bool IsActive { get; set; } = true;

    public List<DeliveryZoneArea> Areas { get; set; } = [];
}

public class DeliveryZoneArea
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ZoneId { get; set; }
    public string Region { get; set; } = "";
    public string? Area { get; set; }                 // null = whole region

    public DeliveryZone Zone { get; set; } = null!;
}

public class Courier
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Order : IHasUpdatedAt
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string TrackingCode { get; set; } = "";
    public Guid LeadId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.PendingPayment;
    public OrderRefundState RefundState { get; set; } = OrderRefundState.None;
    public bool RequiresAttention { get; set; }
    public string? AttentionReason { get; set; }

    // Snapshots: the lead may change later, the order must not.
    public string CustomerName { get; set; } = "";
    public string CustomerPhoneE164 { get; set; } = "";
    public string? CustomerEmail { get; set; }
    public string DeliveryRegion { get; set; } = "";
    public string DeliveryArea { get; set; } = "";
    public string DeliveryAddress { get; set; } = "";
    public string? DeliveryDigitalAddress { get; set; }
    public string? DeliveryNotes { get; set; }
    public Guid? DeliveryZoneId { get; set; }
    public string DeliveryZoneName { get; set; } = "";
    public decimal DeliveryFee { get; set; }
    public int EtaMinDays { get; set; }
    public int EtaMaxDays { get; set; }

    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public Guid? PromoId { get; set; }
    public string? PromoCode { get; set; }
    public decimal Total { get; set; }
    public string Currency { get; set; } = "GHS";
    public bool SmsOptInAtCheckout { get; set; }

    public DateTimeOffset? ExpiresAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? PaidAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public CustomerLead Lead { get; set; } = null!;
    public List<OrderItem> Items { get; set; } = [];
    public List<OrderEvent> Events { get; set; } = [];
    public List<StockReservation> Reservations { get; set; } = [];
    public List<Payment> Payments { get; set; } = [];
    public DeliveryAssignment? Delivery { get; set; }
}

public class OrderItem
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrderId { get; set; }
    public Guid VariantId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public string ColorName { get; set; } = "";
    public string? ImageKey { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public class OrderEvent
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrderId { get; set; }
    public string EventType { get; set; } = "";
    public OrderStatus? StatusAfter { get; set; }
    public string? Note { get; set; }
    public bool IsPublic { get; set; } = true;
    public ActorType ActorType { get; set; } = ActorType.System;
    public Guid? ActorAdminId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class DeliveryAssignment
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrderId { get; set; }
    public Guid? CourierId { get; set; }
    public string CourierNameSnapshot { get; set; } = "";
    public string? CourierPhoneSnapshot { get; set; }
    public DateTimeOffset AssignedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? DispatchedAt { get; set; }
    public DateTimeOffset? DeliveredAt { get; set; }
    public string? Note { get; set; }
}

public class StockReservation
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrderId { get; set; }
    public Guid VariantId { get; set; }
    public int Quantity { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Active;
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ResolvedAt { get; set; }
}
