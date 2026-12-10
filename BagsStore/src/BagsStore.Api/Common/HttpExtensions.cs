using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.RateLimiting;

namespace BagsStore.Api.Common;

public static class HttpContextExtensions
{
    /// <summary>Client IP (correct only if ForwardedHeaders is configured for your proxy).</summary>
    public static string ClientKey(this HttpContext ctx) => ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";
}

public static class RateLimits
{
    public const string Tracking = "tracking";
    public const string Checkout = "checkout";
    public const string CartWrite = "cart-write";
    public const string Unsubscribe = "unsubscribe";
    public const string AdminLogin = "admin-login";

    public static void Configure(RateLimiterOptions options)
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.AddPolicy(Tracking, ctx => PerIp(ctx, 10, TimeSpan.FromMinutes(1)));
        options.AddPolicy(Checkout, ctx => PerIp(ctx, 10, TimeSpan.FromMinutes(1)));
        options.AddPolicy(CartWrite, ctx => PerIp(ctx, 60, TimeSpan.FromMinutes(1)));
        options.AddPolicy(Unsubscribe, ctx => PerIp(ctx, 20, TimeSpan.FromMinutes(1)));
        options.AddPolicy(AdminLogin, ctx => PerIp(ctx, 5, TimeSpan.FromMinutes(1)));
    }

    private static RateLimitPartition<string> PerIp(HttpContext ctx, int permits, TimeSpan window) =>
        RateLimitPartition.GetFixedWindowLimiter(ctx.ClientKey(), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permits,
            Window = window,
            QueueLimit = 0,
        });
}

/// <summary>Validates the antiforgery token (X-CSRF-TOKEN header) on cookie-authenticated mutations.</summary>
public sealed class AntiforgeryFilter(IAntiforgery antiforgery) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        try
        {
            await antiforgery.ValidateRequestAsync(context.HttpContext);
        }
        catch (AntiforgeryValidationException)
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Missing or invalid CSRF token.");
        }
        return await next(context);
    }
}

public static class EndpointExtensions
{
    public static RouteHandlerBuilder RequireCsrf(this RouteHandlerBuilder builder) =>
        builder.AddEndpointFilter<AntiforgeryFilter>();

    public static IResult Fail(string detail, int status = StatusCodes.Status422UnprocessableEntity, string? title = null) =>
        TypedResults.Problem(detail: detail, statusCode: status, title: title ?? "Request could not be completed");
}
