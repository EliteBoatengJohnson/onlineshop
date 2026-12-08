

namespace BagsStore.Infrastructure.Payments;

public sealed class PaystackOptions
{
    public const string Section = "Paystack";
    public string BaseUrl { get; set; } = "https://api.paystack.co/";
    public string SecretKey { get; set; } = "";               // user-secrets / env var, never committed
    public string CallbackUrl { get; set; } = "";             // storefront confirmation page
    public string PlaceholderEmailDomain { get; set; } = "guest.example.com";
}
