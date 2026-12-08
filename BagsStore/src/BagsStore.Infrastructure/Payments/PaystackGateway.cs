using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BagsStore.Domain.Abstractions;
using BagsStore.Domain.Rules;

namespace BagsStore.Infrastructure.Payments;

public sealed class PaymentGatewayException(string message) : Exception(message);

/// <summary> 
/// Paystack client. The HttpClient is configured in DepencyInjection (base address + bearer key).
/// NOTE: berify field names and event payloads against Paystack's current docs in your sanbox spike
///  </summary>
/// 

public sealed class PaystackGateway(HttpClient http) : IPaymentGateway
{
    public async Task<PaymentInitResult> InitializeAsync(PaymentInitRequest request, CancellationToken ct)
    {
        var body = new Dictionary<string, object?>
        {
         ["email"] = request.Email,   
         ["amount"] = Money.ToSubunit(request.Amount),
         ["currency"] = request.Currency,
         ["reference"] = request.Reference,
         ["callback_url"] = request.CallbackUrl,
         ["channels"] = new[]{"mobile_money", "card"},
        };

        if (request.Metadata is { Count: > 0 }) body["metadata"] = request.Metadata;

        using var response = await http.PostAsJsonAsync("transaction/initialize", body, ct);
        var json = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            throw new PaymentGatewayException($"Paystack initialize failed ({(int)response.StatusCode}): {json}");

        using var doc = JsonDocument.Parse(json);
        var data = doc.RootElement.GetProperty("data");
        return new PaymentInitResult(
            data.GetProperty("authorization_url").GetString()!,
            data.GetProperty("access_code").GetString()!,
            data.GetProperty("reference").GetString()!);
    }


    public async Task<PaymentVerifyResult> VerifyAsync(string reference , CancellationToken ct)
    {
          using var response = await http.GetAsync($"transaction/verify/{Uri.EscapeDataString(reference)}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return new(false, GatewayTxStatus.Pending, null, 0m, "GHS", null, reference, null);

        var json = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            throw new PaymentGatewayException($"Paystack verify failed ({(int)response.StatusCode}): {json}");
        
        using var doc = JsonDocument.Parse(json);
        var data = doc.RootElement.GetProperty("data");

        var raw = data.GetProperty("status").GetString();
        var status = raw switch
        {
            "success" => GatewayTxStatus.Success,
            "failed" => GatewayTxStatus.Failed,
            "abandoned" => GatewayTxStatus.Abandoned,
            _ => GatewayTxStatus.Pending
        };

        var amount = Money.FromSubunit(data.GetProperty("amount").GetInt64());
        var currency = data.TryGetProperty("currency", out var cur) ? cur.GetString() ?? "GHS" : "GHS";
        var channel = data.TryGetProperty("channel", out var ch) ? ch.GetString() : null;

        DateTimeOffset? paidAt = null;
        if (data.TryGetProperty("paid_at", out var pa) && pa.ValueKind == JsonValueKind.String &&
            DateTimeOffset.TryParse(pa.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed))
            paidAt = parsed.ToUniversalTime();

        return new(true, status, raw, amount, currency, channel, reference, paidAt);
        
    }
}

public static class PaystackSignature
{
    /// <summary> HMAC-SHA512 of the RAW request with your secret key,compared in constant time. </summary>
    
    public static bool IsValid(ReadOnlySpan<byte> rawBody, string? headerValue, string secretKey)
    {
        if (string.IsNullOrWhiteSpace(headerValue) || string.IsNullOrEmpty(secretKey)) return false;
        var hash = HMACSHA512.HashData(Encoding.UTF8.GetBytes(secretKey), rawBody);
        var expected = Encoding.ASCII.GetBytes(Convert.ToHexString(hash).ToLowerInvariant());
        var actual = Encoding.ASCII.GetBytes(headerValue.Trim().ToLowerInvariant());
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}