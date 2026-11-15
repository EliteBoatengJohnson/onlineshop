using BagsStore.Domain.Entities;

namespace BagsStore.Domain.Rules;

public static class DeliveryPricing
{
    /// <summary>Free for a free-delivery promo or when the zone's free-over threshold is met.</summary>
    public static decimal Fee(DeliveryZone zone, decimal subtotalAfterDiscount, bool freeDeliveryPromo)
    {
        if(freeDeliveryPromo) return 0m;
        if(zone.FreeOverAmount is {} threshold && subtotalAfterDiscount >= threshold) return 0m;

        return zone.Fee;
    }

    public static string EtaText(int minDays, int maxDays) =>
        minDays == maxDays
            ? $"{minDays} day{(minDays == 1 ? "": "s")}" 
            : $"{minDays} -{maxDays} days";


}