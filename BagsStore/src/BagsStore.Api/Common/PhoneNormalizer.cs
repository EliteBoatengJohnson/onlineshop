using PhoneNumbers;

namespace BagsStore.Api.Common;

public static class PhoneNormalizer
{
    private static readonly PhoneNumberUtil Util = PhoneNumberUtil.GetInstance();

    /// <summary>Returns E.164 (+233...) or null if the input is not a valid number. Local 024... numbers work for GH.</summary>
    public static string? Normalize(string? raw, string defaultRegion = "GH")
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        try
        {
            var number = Util.Parse(raw.Trim(), defaultRegion);
            return Util.IsValidNumber(number) ? Util.Format(number, PhoneNumberFormat.E164) : null;
        }
        catch (NumberParseException)
        {
            return null;
        }
    }
}
