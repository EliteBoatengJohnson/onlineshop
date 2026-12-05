namespace BagsStore.Infrastructure.Messaging;

public sealed class ArkeselOptions
{
    public const string Section = "Arkesel";
    public string BaseUrl { get; set; } = "https://sms.arkesel.com/";
    public string ApiKey { get; set; } = "";                  // user-secrets / env var
    public string SenderId { get; set; } = "";                // max ~11 chars; must be registered and approved
    public bool Sandbox { get; set; } = true;                 // never send real SMS from dev/test
    public string? CallbackUrl { get; set; }                  // delivery reports: https://host/webhooks/arkesel/<secret>
}
