using System.Security.Cryptography;

namespace BagsStore.Domain.Rules;

/// <summary>High-entropy, unambiguous (no I, L, O, 0, 1) order tracking codes.</summary>
public static class TrackingCode
{
    private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    public const int Length = 10;

    public static string Generate()
    {
        Span<char> chars = stackalloc char[Length];
        for (var i = 0; i < Length; i++)
            chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        return new string(chars);
    }

    /// <summary>Trims, upper-cases and validates; returns null if it cannot be a tracking code.</summary>
    public static string? Normalize(string? input)
    {
        var code = input?.Trim().ToUpperInvariant();
        if (code is null || code.Length != Length) return null;
        return code.All(c => Alphabet.Contains(c)) ? code : null;
    }
}
