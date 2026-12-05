using BagsStore.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace BagsStore.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, TimeProvider clock)
    : IdentityDbContext<AdminUser, IdentityRole<Guid>, Guid>(options)

{
    // catalog
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<BagType> BagTypes => Set<BagType>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductVaraint> ProductVariants => Set<ProductVariant>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<ImportBatch> ImportBatches => Set<ImportBatch>();
    public DbSet<ImportRow> ImportRows => Set<ImportRow>();
    // shopper
    public DbSet<VisitorSession> VisitorSessions => Set<VisitorSession>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<RecentlyViewed> RecentlyViewedItems => Set<RecentlyViewed>();
     // crm / promo
    public DbSet<CustomerLead> CustomerLeads => Set<CustomerLead>();
    public DbSet<ConsentRecord> ConsentRecords => Set<ConsentRecord>();
    public DbSet<PromoOffer> PromoOffers => Set<PromoOffer>();
    public DbSet<PromoRedemption> PromoRedemptions => Set<PromoRedemption>();
    // sales
    public DbSet<DeliveryZone> DeliveryZones => Set<DeliveryZone>();
    public DbSet<DeliveryZoneArea> DeliveryZoneAreas => Set<DeliveryZoneArea>();
    public DbSet<Courier> Couriers => Set<Courier>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderEvent> OrderEvents => Set<OrderEvent>();
    public DbSet<DeliveryAssignment> DeliveryAssignments => Set<DeliveryAssignment>();
    public DbSet<StockReservation> StockReservations => Set<StockReservation>();
     // payments / messaging / admin
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<WebhookEvent> WebhookEvents => Set<WebhookEvent>();
    public DbSet<Refund> Refunds => Set<Refund>();
    public DbSet<SmsTemplate> SmsTemplates => Set<SmsTemplate>();
    public DbSet<SmsCampaign> SmsCampaigns => Set<SmsCampaign>();
    public DbSet<SmsMessage> SmsMessages => Set<SmsMessage>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<decimal>().HavePrecision(12,2);

        // Every enum in BagsStore.Domain.Enums is stored as SCREAMING_SNAKE_CASE text.
        var enumNamespace = typeof(OrderStatus).namespace;
        foreach (var type in typeof(OrderStatus).Assembly.GetTypes().where(t => t.IsEnum && t.Namespace == enumNamespace))
        {
            builder.Properties(type).HaveConversion(typeof(ScreamingSnakeEnumConverter<>).MakeGenericType(type))
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCrating(builder); // Identity tables
        builder.HasPostgresExtension("citext");
        builder.HasPostgresExtension("pg_trgm");

        builder.Entity<AdminUser>().ToTable("users", "admin");
        builder.Entity<IdentityRole<Guid>>().ToTable("roles", "admin");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("user_roles", "admin");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims", "admin");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins", "admin");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims", "admin");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens", "admin");

        ModelConfiguration.Apply(builder);
    }
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        TouchUpdatedAt();
        return base.SaveChangesAsync(cancellationToken);
    }
    public override int saveChanges()
    {   TouchUpdatedAt();
        return base.SaveChanges();
    }
    private void TouchUpdatedAt()
    {
        var now = clock.GetUtcNow();
        foreach (var entry in ChangeTracker.Entries<IHasUpdatedAt>()
                     .Where(e => e.State is EntityState.Added or EntityState.Modified))
            entry.Entity.UpdatedAt = now;
    }


}