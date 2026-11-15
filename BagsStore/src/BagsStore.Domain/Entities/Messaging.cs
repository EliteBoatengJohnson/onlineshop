using BagsStore.Domain.Enums;

namespace BagsStore.Domain.Entities;

public static class SmsTemplateKeys
{
    public const string PaymentConfirmed = "PAYMENT_CONFIRMED";
    public const string Dispatched = "DISPATCHED";
    public const string Delivered = "DELIVERED";
}

public class SmsTemplate
{
    public string TemplateKey { get; set; } = "";
    public string Body { get; set; } = "";            // placeholders: {name} {amount} {tracking_code} {eta}
    public bool IsActive { get; set; } = true;
    public Guid? UpdatedBy { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class SmsCampaign
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Name { get; set; } = "";
    public string Body { get; set; } = "";
    public string AudienceFilter { get; set; } = "{}";    // jsonb: categories, brands, recency
    public CampaignStatus Status { get; set; } = CampaignStatus.Draft;
    public DateTimeOffset? ScheduledAt { get; set; }
    public int? RecipientCount { get; set; }
    public int? EstimatedSegments { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}

/// <summary>Queue AND log in one table. The dispatcher claims due rows with FOR UPDATE SKIP LOCKED.</summary>
public class SmsMessage
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public SmsKind Kind { get; set; }
    public string RecipientPhone { get; set; } = "";
    public Guid? LeadId { get; set; }
    public Guid? OrderId { get; set; }
    public Guid? CampaignId { get; set; }
    public string? TemplateKey { get; set; }
    public string Body { get; set; } = "";
    public SmsEncoding Encoding { get; set; } = SmsEncoding.Gsm7;
    public int Segments { get; set; } = 1;
    public SmsStatus Status { get; set; } = SmsStatus.Queued;
    public int Attempts { get; set; }
    public DateTimeOffset NextAttemptAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? LockedUntil { get; set; }
    public string Provider { get; set; } = "ARKESEL";
    public string? ProviderMessageId { get; set; }
    public string? ProviderStatus { get; set; }
    public string? LastError { get; set; }
    public string? DedupeKey { get; set; }                // e.g. PAYMENT_CONFIRMED:<orderId>
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? SentAt { get; set; }
    public DateTimeOffset? DeliveredAt { get; set; }
}
