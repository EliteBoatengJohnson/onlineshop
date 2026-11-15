namespace BagsStore.Domain.Rules;

public static class Money
{
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

      /// <summary>GHS to pesewas (Paystack works in the currency subunit).</summary>
    public static long ToSubunit(decimal value) => (long)Math.Round(value * 100m, 0, MidpointRounding.AwayFromZero);

    public static decimal FromSubunit(long value) => value / 100m;

}