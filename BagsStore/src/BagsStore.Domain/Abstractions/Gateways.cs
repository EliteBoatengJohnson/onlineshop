namespace BagsStore.Domain.Abstractions;

// ---------- Payments (implemented by Infrastructure/Payments/PaystackGateway) ----------

public sealed record PaymentInitRequest(
    string Reference, decimal Amount, string Currency, string Email, string CallbackUrl, IReadOnlyDictionary<string, string> Metadata = null!);


public sealed record PaymentInitResult(string AuthorizationUrl, string AccessCode, string Reference);

public enum GatewayTxStatus { Success, Failed, Abandoned, Pending }

public sealed record PaymentVerifyResult(bool Found, GatewayTxStatus Status, string? RawStatus, decimal Amount, string Currency, string? Channel, string Reference, DateTimeOffset? PaidAt);

public interface IPaymentGateway
{
    Task<PaymentInitResult> InitializeAsync(PaymentInitRequest request, CancellationToken ct);
    Task<PaymentVerifyResult> VerifyAsync(string reference , CancellationToken ct);
}


// ---------- SMS (implemented by Infrastructure/Messaging/ArkeselSmsGateway) ----------


public sealed record SmsSendResult(
    bool Accepted, string? ProviderMessageId, bool Retryable, bool InsufficientBalance, string? Error)
{
    public static SmsSendResult Ok(string? id) => new(true, id, false, false, null);
    public static SmsSendResult Transient(string error) => new(false, null, true, false, error);
    public static SmsSendResult Permanent(string error) => new(false, null, false, false, error);
    public static SmsSendResult NoBalance(string error) => new(false, null, false, true, error);
}

public interface ISmsGateway
{
    Task<SmsSendResult> SendAsync(string toE164, string message, CancellationToken ct);
    Task<decimal?> GetBalanceAsync(CancellationToken ct);
}

// ---------- Object storage (S3-compatible; MinIO locally) ----------

public interface IObjectStorage
{
    string CreateUploadUrl(string key, string contentType, TimeSpan lifetime);
    Task DeleteAsync(string key, CancellationToken ct);
}

public sealed record ImageUploadTicket(string UploadUrl, string ApiKey, long Timestamp, string Signature, string PublicId, string AllowedFormats);

public interface IImageStorage
{
    ImageUploadTicket CreateUploadTicket(string publicId);
    Task<bool> DeleteAsync(string publicId, CancellationToken ct);
}