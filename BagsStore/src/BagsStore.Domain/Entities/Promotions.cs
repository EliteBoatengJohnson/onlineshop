using BagsStore.Domain.Enums;

namespace BagsStore.Domain.Entities;

public class PromoOffer
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Code { get; set; } = "";
    public DiscountType DiscountType { get; set; }
    public decimal? DiscountValue { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public decimal MinSpend { get; set; }
    public int? MaxUses { get; set; }
    public int UsedCount { get; set; }
    public Guid[] EligibleCategoryIds { get; set; } = [];     // empty = all
    public Guid[] EligibleTypeIds { get; set; } = [];
    public Guid[] EligibleBrandIds { get; set; } = [];
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class PromoRedemption
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid PromoId { get; set; }
    public Guid OrderId { get; set; }
    public Guid LeadId { get; set; }
    public decimal DiscountAmount { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
