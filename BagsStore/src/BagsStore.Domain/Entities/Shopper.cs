namespace BagsStore.Domain.Entities;

public class VisitorSession
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public byte[] TokenHash { get; set; } = [];       // SHA-256 of the cookie token; the raw token is never stored
    public string? AppliedPromoCode { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset LastActiveAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ExpiresAt { get; set; }
}

public class CartItem
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid VisitorId { get; set; }
    public Guid VariantId { get; set; }
    public int Quantity { get; set; }
    public DateTimeOffset AddedAt { get; set; } = DateTimeOffset.UtcNow;

    public ProductVariant Variant { get; set; } = null!;
}

public class WishlistItem
{
    public Guid VisitorId { get; set; }
    public Guid VariantId { get; set; }
    public DateTimeOffset AddedAt { get; set; } = DateTimeOffset.UtcNow;

    public ProductVariant Variant { get; set; } = null!;
}

public class RecentlyViewed
{
    public Guid VisitorId { get; set; }
    public Guid ProductId { get; set; }
    public DateTimeOffset ViewedAt { get; set; } = DateTimeOffset.UtcNow;
}
