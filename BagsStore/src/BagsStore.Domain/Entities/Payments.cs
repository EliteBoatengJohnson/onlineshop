using BagsStore.Domain.Enums;

namespace BagsStore.Domain.Entities;

/// <summary>One order can have several attempts (e.g. the MoMo prompt timed out and the customer retries).</summary>
public class Payment : IHasUpdatedAt
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrderId { get; set; }
    public string Provider { get; set; } = "PAYSTACK";
    public string Reference { get; set; } = "";
    public string? AccessCode { get; set; }
    public string? AuthorizationUrl { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "GHS";
    public PaymentStatus Status { get; set; } = PaymentStatus.Initiated;
    public string? Channel { get; set; }              // mobile_money | card
    public string? GatewayStatus { get; set; }
    public DateTimeOffset? PaidAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Order Order { get; set; } = null!;
}

/// <summary>Only signature-valid events are stored. Invalid ones are logged and counted, not persisted.</summary>
public class WebhookEvent
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Provider { get; set; } = "";
    public string EventType { get; set; } = "";
    public string? Reference { get; set; }
    public string DedupeKey { get; set; } = "";
    public string Payload { get; set; } = "{}";
    public WebhookStatus Status { get; set; } = WebhookStatus.Received;
    public string? Error { get; set; }
    public DateTimeOffset ReceivedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ProcessedAt { get; set; }
}

public class Refund : IHasUpdatedAt
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid PaymentId { get; set; }
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Reason { get; set; } = "";
    public RefundStatus Status { get; set; } = RefundStatus.Requested;
    public string? GatewayRefundId { get; set; }
    public Guid? RequestedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
