using BagsStore.Domain.Enums;

namespace BagsStore.Domain.Rules;

public sealed record SmsAnalysis(SmsEncoding Encoding, int Characters, int Segments);

/// <summary>GSM-7 vs UCS-2 detection and segment counting (160/153 vs 70/67 characters).</summary>
public static class SmsText
{
    private const string Gsm7Basic =
        "@£$¥èéùìòÇ\nØø\rÅåΔ_ΦΓΛΩΠΨΣΘΞÆæßÉ !\"#¤%&'()*+,-./0123456789:;<=>?¡ABCDEFGHIJKLMNOPQRSTUVWXYZÄÖÑÜ§¿abcdefghijklmnopqrstuvwxyzäöñüà";

    private const string Gsm7Extended = "^{}\\[~]|€\f";   // each costs two characters

    public static SmsAnalysis Analyze(string text)
    {
        var gsmLength = 0;
        var isGsm = true;
        foreach (var c in text)
        {
            if (Gsm7Basic.Contains(c)) gsmLength += 1;
            else if (Gsm7Extended.Contains(c)) gsmLength += 2;
            else { isGsm = false; break; }
        }

        if (isGsm)
            return new(SmsEncoding.Gsm7, gsmLength, Segments(gsmLength, single: 160, multi: 153));

        return new(SmsEncoding.Ucs2, text.Length, Segments(text.Length, single: 70, multi: 67));
    }

    private static int Segments(int length, int single, int multi) =>
        length == 0 ? 0 : length <= single ? 1 : (int)Math.Ceiling(length / (double)multi);
}
