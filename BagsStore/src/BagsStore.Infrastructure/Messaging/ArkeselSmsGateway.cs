using System.Net.Http.Json;
using System.Text.Json;
using BagsStore.Domain.Abstractions;
using BagsStore.Infrastructure.Messaging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

namespace BagsStore.Infrastructure.Messaging;

/// <summary>
/// Arkesel SMS client (API v2 as I know it: POST api/v2/sms/send with an 'api-key' header).
/// Verify request/response field names against Arkesel's current docs before going live.
/// HTTP-level retries are DISABLED for this client (see DependencyInjection): the outbox owns retries,
/// otherwise a retried POST could send the same SMS twice.
/// </summary>

public sealed class ArkeselSmsGateway(HttpClient http, IOptions<ArkeselOptions> options, ILogger<ArkeselSmsGateway> log): ISmsGateway
{
    public async Task<SmsSendResult> SendAsync(string toE164, string message, CancellationToken ct)
    {
        var  o  = options.Value;
        var payload = new Dictionary<string, object?>
        {
            ["sender"] = o.SenderId,
            ["message"] = message,
            ["recipients"] = new[] {toE164.TrimStart('+')}
        };
        if(o.Sandbox) payload["sandbox"] = true;
        if(!string.IsNullOrWhiteSpace(o.CallbackUrl)) payload["callback_url"] = o.CallbackUrl;

        try
        {
            using var response = await http.PostAsJsonAsync("api/v2/sms/send", payload, ct);
            var body = await response.Content.ReadAsStringAsync(ct);

            if(response.IsSuccessStatusCode)
                return Interpret(body);

            if(body.Contains("balance", StringComparison.OrdinalIgnoreCase))
                return SmsSendResult.NoBalance(Trim(body));
            
            var code = (int)response.StatusCode;
            return code is >= 500 or 408 or 429
                ? SmsSendResult.Transient($"HTTP {code}: {Trim(body)}")
                : SmsSendResult.Permanent($"HTTP {code}: {Trim(body)}");


        }
        catch (TaskCanceledException) when(!ct.IsCancellationRequested)
        {
            return SmsSendResult.Transient("Request timed out");
    
        }
        catch (HttpRequestException ex)
        {
            log.LogWarning(ex, "Arkesel request failed");
            return SmsSendResult.Transient(ex.Message);
        }
    }


     /// <summary>
    /// Balance check using the endpoint shown in the Arkesel dashboard:
    ///   GET sms/api?action=check-balance&amp;api_key=KEY&amp;response=json
    /// The key travels in the query string, so keep HttpClient logging at Warning (see appsettings) and never log this URL.
    /// The response shape is not documented where I looked, so the parser finds the first numeric field whose name contains 'balance'.
    /// Log the raw body once in sandbox to confirm it.
    /// </summary>
    
     public async Task<decimal?> GetBalanceAsync(CancellationToken ct)
    {
        var key = options.Value.ApiKey;
        if (string.IsNullOrWhiteSpace(key)) return null;

        try
        {
            using var response = await http.GetAsync(
                $"sms/api?action=check-balance&api_key={Uri.EscapeDataString(key)}&response=json", ct);
            if (!response.IsSuccessStatusCode) return null;

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            return FindBalance(doc.RootElement);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or TaskCanceledException)
        {
            log.LogWarning("Arkesel balance check failed: {Reason}", ex.GetType().Name);   // not ex.Message: keep URLs out of logs
            return null;
        }
    }

    private static decimal? FindBalance(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    if (property.Name.Contains("balance", StringComparison.OrdinalIgnoreCase))
                    {
                        if (property.Value.ValueKind == JsonValueKind.Number && property.Value.TryGetDecimal(out var n)) return n;
                        if (property.Value.ValueKind == JsonValueKind.String &&
                            decimal.TryParse(property.Value.GetString(), System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture, out var parsed)) return parsed;
                    }
                    if (FindBalance(property.Value) is { } nested) return nested;
                }
                return null;

            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                    if (FindBalance(item) is { } found) return found;
                return null;

            default:
                return null;
        }
    }

    private static SmsSendResult Interpret(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (root.TryGetProperty("status", out var st) && st.ValueKind == JsonValueKind.String &&
                !string.Equals(st.GetString(), "success", StringComparison.OrdinalIgnoreCase))
            {
                return body.Contains("balance", StringComparison.OrdinalIgnoreCase)
                    ? SmsSendResult.NoBalance(Trim(body))
                    : SmsSendResult.Permanent(Trim(body));
            }

            string? id = null;
            if (root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array && data.GetArrayLength() > 0 &&
                data[0].TryGetProperty("id", out var idProp))
                id = idProp.ToString();

            return SmsSendResult.Ok(id);
        }
        catch (JsonException)
        {
            return SmsSendResult.Ok(null);     // 2xx with a non-JSON body: treat as accepted
        }
    }

    private static string Trim(string s) => s.Length <= 300 ? s : s[..300];
}

