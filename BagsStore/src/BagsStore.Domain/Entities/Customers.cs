using BagsStore.Domain.Enums;

namespace BagsStore.Domain.Entities;

public class CustomerLead : IHasUpdatedAt
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string FullName { get; set; } = "";
    public string PhoneE164 { get; set; } = "";
    public string? Email { get; set; }
    public string? Region { get; set; }
    public string? Area { get; set; }
    public string? DefaultAddress { get; set; }
    public bool SmsOptIn { get; set; }
    public DateTimeOffset? SmsOptInAt { get; set; }
    public DateTimeOffset? SmsOptOutAt { get; set; }
    public DateTimeOffset? AnonymizedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

/// <summary>Append-only proof of consent / opt-out (Act 843).</summary>
public class ConsentRecord
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid LeadId { get; set; }
    public string Channel { get; set; } = "SMS_MARKETING";
    public ConsentAction Action { get; set; }
    public ConsentSource Source { get; set; }
    public string? WordingVersion { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
