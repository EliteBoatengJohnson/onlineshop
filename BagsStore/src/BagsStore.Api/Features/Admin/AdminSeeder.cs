using System.Security.Claims;
using Microsoft.AspNetCore.Identity;


namespace BagsStore.Api.Features.Admin;


public static class AdminSeeder
{
    // The default role -> permission matrix. Roles are plan Identity roles with permission claims,
    // so you can edit the matrix later without code changes (this only ADDs missing claims)

    private static readonly Dictionary<string, string[]> RolePermissions = new()
    {
        ["SuperAdmin"] = Permissions.All,
        ["InventoryManager"] =
        [
            Permissions.CatalogManage, Permissions.StockManage, Permissions.ImportsManage,
            Permissions.OrdersView, Permissions.ReportsView,
        ],
        ["OrderSupport"] =
        [
            Permissions.OrdersView, Permissions.OrdersManage, Permissions.SmsSendManual,
            Permissions.SmsView, Permissions.CustomersView,
        ],
    };

    public static async Task SeedAsync(IServiceProvider sp, IConfiguration config, CancellationToken ct)
    {
        var roles  = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var users = sp.GetRequiredService<UserManager<AdminUser>>();

        foreach(var (name, permissions) in RolePermissions)
        {
            var role = await roles.FindByNameAsync(name);
            if(role is null)
            {
                role = new IdentityRole<Guid>(name) {Id = Guid.CreateVersion7()};
                Require(await roles.CreateAsync(role), $"create role{name}");
            }
            var existing = (await roles.GetClaimsAsync(role))
                .Where(c => c.Type == Permissions.ClaimType).Select(c => c.Value).ToHashSet();
            foreach (var permission in permissions.Where(p => !existing.Contains(p)))
                Require(await roles.AddClaimAsync(role, new Claim(Permissions.ClaimType, permission)), $"add {permission} to {name}");
        }
         // Bootstrap super admin (Development uses appsettings.Development.json; in production supply via env vars,
        // run once, then remove the settings).
        var email = config["Seed:SuperAdminEmail"];
        var password = config["Seed:SuperAdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;
        if (await users.FindByEmailAsync(email) is not null) return;

        var admin = new AdminUser
        {
            Id = Guid.CreateVersion7(), UserName = email, Email = email, EmailConfirmed = true, FullName = "Super Admin",
        };
        Require(await users.CreateAsync(admin, password), "create the bootstrap super admin");
        Require(await users.AddToRoleAsync(admin, "SuperAdmin"), "assign SuperAdmin");
    }
    

    private static void Require(IdentityResult result, string what)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException($"Could not {what}: {string.Join("; ", result.Errors.Select(e => e.Description))}");
    }
}
