using BagsStore.Domain.Entities;
using BagsStore.Domain.Enums;

namespace BagsStore.Domain.Rules;

public sealed record PricedLine(
    Guid VariantId, Guid ProductId, Guid CategoryId, Guid TypeId, Guid BrandId,
    string Slug, string ProductName, string Sku, string ColorName, string? ImageKey,
    decimal UnitPrice, int Quantity, int Available)
{
    public decimal LineTotal => Money.Round(UnitPrice * Quantity);
}

public sealed record PromoResult(bool IsValid, string? Error, decimal Discount, bool FreeDelivery)
{
    public static PromoResult Invalid(string error) => new(false, error, 0m, false);
}

/// <summary>Pure promo rules: no database, no clock (the caller passes 'now').</summary>
public static class PromoEvaluator
{
    public static PromoResult Evaluate(
        PromoOffer? promo, IReadOnlyList<PricedLine> lines, decimal subtotal, DateTimeOffset now)
    {
        if (promo is null) return PromoResult.Invalid("That promo code was not found.");
        if (!promo.IsActive || now < promo.StartsAt || now >= promo.EndsAt)
            return PromoResult.Invalid("That promo code is not active.");
        if (promo.MaxUses is { } max && promo.UsedCount >= max)
            return PromoResult.Invalid("That promo code has been fully redeemed.");
        if (subtotal < promo.MinSpend)
            return PromoResult.Invalid($"Spend at least GHS {promo.MinSpend:0.00} to use this code.");

        var eligible = lines.Where(l => Matches(promo, l)).ToList();
        if (eligible.Count == 0)
            return PromoResult.Invalid("This code does not apply to the items in your cart.");
        var eligibleTotal = eligible.Sum(l => l.LineTotal);

        switch (promo.DiscountType)
        {
            case DiscountType.Percent:
                var pct = Money.Round(eligibleTotal * (promo.DiscountValue ?? 0m) / 100m);
                if (promo.MaxDiscountAmount is { } cap) pct = Math.Min(pct, cap);
                return new(true, null, Math.Min(pct, eligibleTotal), false);

            case DiscountType.Fixed:
                return new(true, null, Math.Min(promo.DiscountValue ?? 0m, eligibleTotal), false);

            case DiscountType.FreeDelivery:
                return new(true, null, 0m, true);

            default:
                return PromoResult.Invalid("Unsupported promo type.");
        }
    }

    private static bool Matches(PromoOffer p, PricedLine l) =>
        (p.EligibleCategoryIds.Length == 0 || p.EligibleCategoryIds.Contains(l.CategoryId)) &&
        (p.EligibleTypeIds.Length == 0 || p.EligibleTypeIds.Contains(l.TypeId)) &&
        (p.EligibleBrandIds.Length == 0 || p.EligibleBrandIds.Contains(l.BrandId));
}
