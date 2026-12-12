using System.Security.Claims;
using System.Text.Json;

namespace BagsStore.Api.Features.Admin;

/// <summary>
/// Adds an audit row to the curent DbContext; the caller's SaveChanges commits it together with the change
/// it describes. The table is appended to-onlly  (trigger in DbGuards).
/// 
/// </summary>


public sealed class AuditService(AppDbContext db)
{
    public static Guid? ActorId(ClaimsPrincipal user ) =>
        Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    
    public void write(HttpContext ctx, string action, string entityType, string? entityId, object? before = null, object? after = null) =>
        db.AuditLogs.Add(new AuditLog
        {
            ActorAdminId = ActorId(ctx.User),
            ActorEmail = ctx.User.FindFirstValue(ClaimTypes.Email),
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            BeforeState = before is null ? null : JsonSerializer.Serialize(before),
            AfterState = after is null ? null : JsonSerializer.Serialize(after),
            IPAddress = ctx.Connection.RemoteIpAddress,
            UserAgent = ctx.Request.Headers.UserAgent.ToString(),
        }

        );
}