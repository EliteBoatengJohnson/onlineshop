using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BagsStore.Infrastructure.Persistence;

internal static class EnumText
{
    private static readonly Regex WordBoundary = new("(?<!^)(?=[A-Z])", RegexOptions.Compiled);

    /// <summary>PendingPayment -> PENDING_PAYMENT, Gsm7 -> GSM7.</summary>
    public static string ToDb(string name) => WordBoundary.Replace(name, "_").ToUpperInvariant();

    public static TEnum FromDb<TEnum>(string value) where TEnum : struct, Enum =>
        Enum.Parse<TEnum>(value.Replace("_", ""), ignoreCase: true);
}

/// <summary>Stores enums as readable SCREAMING_SNAKE_CASE text so the SQL CHECK values stay human friendly.</summary>
public sealed class ScreamingSnakeEnumConverter<TEnum>()
    : ValueConverter<TEnum, string>(v => EnumText.ToDb(v.ToString()), s => EnumText.FromDb<TEnum>(s))
    where TEnum : struct, Enum;
