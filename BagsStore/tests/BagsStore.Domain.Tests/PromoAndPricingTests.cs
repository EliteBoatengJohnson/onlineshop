using BagsStore.Domain.Entities;
using BagsStore.Domain.Enums;
using BagsStore.Domain.Rules;
using Shouldly;
using Xunit;

namespace BagsStore.Domain.Tests;

public class PromoAndPricingTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 14, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid Tote = Guid.NewGuid();
    private static readonly Guid Clutch = Guid.NewGuid();

    private static PricedLine Line(decimal price, int qty, Guid typeId) =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), typeId, Guid.NewGuid(),
            "slug", "Bag", "SKU", "Black", null, price, qty, Available: 10);

    private static PromoOffer Promo(DiscountType type, decimal? value) => new()
    {
        Code = "SAVE", DiscountType = type, DiscountValue = value,
        StartsAt = Now.AddDays(-1), EndsAt = Now.AddDays(1),
    };

    [Fact]
    public void Percent_promo_discounts_eligible_lines_only()
    {
        var promo = Promo(DiscountType.Percent, 10);
        promo.EligibleTypeIds = [Tote];
        var lines = new[] { Line(200m, 1, Tote), Line(100m, 1, Clutch) };

        var result = PromoEvaluator.Evaluate(promo, lines, 300m, Now);

        result.IsValid.ShouldBeTrue();
        result.Discount.ShouldBe(20m);
    }

    [Fact]
    public void Percent_discount_respects_the_cap()
    {
        var promo = Promo(DiscountType.Percent, 50);
        promo.MaxDiscountAmount = 30m;
        PromoEvaluator.Evaluate(promo, [Line(200m, 1, Tote)], 200m, Now).Discount.ShouldBe(30m);
    }

    [Fact]
    public void Fixed_discount_never_exceeds_the_eligible_total()
    {
        var promo = Promo(DiscountType.Fixed, 500);
        PromoEvaluator.Evaluate(promo, [Line(120m, 1, Tote)], 120m, Now).Discount.ShouldBe(120m);
    }

    [Fact]
    public void Free_delivery_promo_has_no_discount_but_flags_free_delivery()
    {
        var result = PromoEvaluator.Evaluate(Promo(DiscountType.FreeDelivery, null), [Line(100m, 1, Tote)], 100m, Now);
        result.IsValid.ShouldBeTrue();
        result.Discount.ShouldBe(0m);
        result.FreeDelivery.ShouldBeTrue();
    }

    [Fact]
    public void Expired_exhausted_and_below_minimum_promos_are_rejected()
    {
        var lines = new[] { Line(100m, 1, Tote) };

        var expired = Promo(DiscountType.Percent, 10);
        expired.EndsAt = Now.AddMinutes(-1);
        PromoEvaluator.Evaluate(expired, lines, 100m, Now).IsValid.ShouldBeFalse();

        var used = Promo(DiscountType.Percent, 10);
        used.MaxUses = 5; used.UsedCount = 5;
        PromoEvaluator.Evaluate(used, lines, 100m, Now).IsValid.ShouldBeFalse();

        var minimum = Promo(DiscountType.Percent, 10);
        minimum.MinSpend = 500m;
        PromoEvaluator.Evaluate(minimum, lines, 100m, Now).IsValid.ShouldBeFalse();

        PromoEvaluator.Evaluate(null, lines, 100m, Now).IsValid.ShouldBeFalse();
    }

    [Fact]
    public void Delivery_fee_is_waived_by_threshold_or_free_delivery_promo()
    {
        var zone = new DeliveryZone { Name = "Accra", Fee = 25m, FreeOverAmount = 500m };
        DeliveryPricing.Fee(zone, 100m, freeDeliveryPromo: false).ShouldBe(25m);
        DeliveryPricing.Fee(zone, 500m, freeDeliveryPromo: false).ShouldBe(0m);
        DeliveryPricing.Fee(zone, 100m, freeDeliveryPromo: true).ShouldBe(0m);
    }

    [Fact]
    public void Money_round_trips_through_pesewas()
    {
        Money.ToSubunit(250.10m).ShouldBe(25010);
        Money.FromSubunit(25010).ShouldBe(250.10m);
        Money.Round(10.005m).ShouldBe(10.01m);
    }

    [Fact]
    public void Tracking_codes_are_well_formed_and_validated()
    {
        for (var i = 0; i < 200; i++)
        {
            var code = TrackingCode.Generate();
            code.Length.ShouldBe(TrackingCode.Length);
            TrackingCode.Normalize(code).ShouldBe(code);
        }
        TrackingCode.Normalize("short").ShouldBeNull();
        TrackingCode.Normalize("0000000000").ShouldBeNull();      // 0, O, 1, I, L are not in the alphabet
    }
}
