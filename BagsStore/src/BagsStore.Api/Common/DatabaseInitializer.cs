using BagsStore.Api.Features.Admin;

namespace BagsStore.Api.Common;

/// <summary>
/// Migrate + DB guards + seed. Runs at startup when Database:AutoMigrate is true (Development),
/// or once per deploy with: dotnet BagsStore.Api.dll --migrate-only
/// Implemented as a hosted service (not in Program.cs) so 'dotnet ef' design-time tooling never triggers it.
/// </summary>
public sealed class DatabaseInitializer(IServiceProvider services, IConfiguration config, ILogger<DatabaseInitializer> log)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (config.GetValue("Database:AutoMigrate", false))
            await RunAsync(cancellationToken);
    }

    public async Task RunAsync(CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        log.LogInformation("Applying migrations");
        await db.Database.MigrateAsync(ct);
        await DbGuards.ApplyAsync(db, ct);
        await ReferenceDataSeeder.SeedAsync(db, ct);
        await AdminSeeder.SeedAsync(scope.ServiceProvider, config, ct);
        log.LogInformation("Database ready");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

public static class ReferenceDataSeeder
{
    /// <summary>Dev/bootstrap data so checkout works out of the box. Replace with your real delivery fees.</summary>
    public static async Task SeedAsync(AppDbContext db, CancellationToken ct)
    {
        if (await db.DeliveryZones.AnyAsync(ct)) return;

        var accra = new DeliveryZone { Name = "Greater Accra", Fee = 25m, EtaMinDays = 1, EtaMaxDays = 2 };
        accra.Areas.Add(new DeliveryZoneArea { Region = "Greater Accra", Area = null });

        var rest = new DeliveryZone { Name = "All other areas", Fee = 50m, EtaMinDays = 3, EtaMaxDays = 5, IsFallback = true };

        db.DeliveryZones.AddRange(accra, rest);
        await db.SaveChangesAsync(ct);
    }
}
