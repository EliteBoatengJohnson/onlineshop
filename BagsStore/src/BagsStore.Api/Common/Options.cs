namespace BagsStore.Api.Common;

public sealed class CheckoutOptions
{
    public int ReservationMinutes { get; set; } = 15;
    public int LowStockLabelThreshold { get; set; } = 5;   // exact count shown only at or below this
}

/// <summary>
/// Builds Cloudinary delivery URLs from a stored public_id. The transformation lives in the URL, so one uploaded
/// original serves every size: no resize worker, no variants stored. f_auto picks WebP or AVIF per browser, q_auto the quality.
/// </summary>
public sealed class CdnOptions
{
    public const string Card = "c_fill,g_auto,w_480,h_600,f_auto,q_auto";    // product grid
    public const string Detail = "c_limit,w_1200,f_auto,q_auto";             // product page
    public const string Thumb = "c_fill,g_auto,w_160,h_200,f_auto,q_auto";   // cart, wishlist, tracking

    public string CloudName { get; set; } = "";                              // set from Cloudinary:CloudName in Program.cs
    public string DefaultTransformation { get; set; } = Detail;

    public string? Url(string? publicId, string? transformation = null) =>
        string.IsNullOrEmpty(publicId)
            ? null
            : $"https://res.cloudinary.com/{CloudName}/image/upload/{transformation ?? DefaultTransformation}/{publicId}";
}

public sealed class SecurityOptions
{
    public string UnsubscribeKey { get; set; } = "";      // HMAC key for unsubscribe links (user-secrets / env var)
    public string ArkeselWebhookSecret { get; set; } = "";  // secret path segment for /webhooks/arkesel/{secret}
}
