using System.Linq.Expressions;
using BagsStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BagsStore.Infrastructure.Persistence;


/// <summary> Model configurations
/// Table/column mapping and constraints EF can express. Partial indexes, Check constraints, triggers and 
/// the lead_stats view live in <see cref="DbGuards"/>  and are applied after migrations (idempotent).
/// </summary>

internal static class ModelConfiguration
{
    private static readonly (Type Entity, string Schema, string Table)[] Tables =
    [
        (typeof(Brand), "catalog", "brands"),
        (typeof(Category), "catalog", "categories"),
        (typeof(BagType), "catalog", "bag_types"),
        (typeof(Product), "catalog", "products"),
        (typeof(ProductVariant), "catalog", "product_variants"),
        (typeof(ProductImage), "catalog", "product_images"),
        (typeof(StockMovement), "catalog", "stock_movements"),
        (typeof(ImportBatch), "catalog", "import_batches"),
        (typeof(ImportRow), "catalog", "import_rows"),
        (typeof(VisitorSession), "shopper", "visitor_sessions"),
        (typeof(CartItem), "shopper", "cart_items"),
        (typeof(WishlistItem), "shopper", "wishlist_items"),
        (typeof(RecentlyViewed), "shopper", "recently_viewed"),
        (typeof(CustomerLead), "crm", "customer_leads"),
        (typeof(ConsentRecord), "crm", "consent_records"),
        (typeof(PromoOffer), "promo", "promo_offers"),
        (typeof(PromoRedemption), "promo", "promo_redemptions"),
        (typeof(DeliveryZone), "sales", "delivery_zones"),
        (typeof(DeliveryZoneArea), "sales", "delivery_zone_areas"),
        (typeof(Courier), "sales", "couriers"),
        (typeof(Order), "sales", "orders"),
        (typeof(OrderItem), "sales", "order_items"),
        (typeof(OrderEvent), "sales", "order_events"),
        (typeof(DeliveryAssignment), "sales", "delivery_assignments"),
        (typeof(StockReservation), "sales", "stock_reservations"),
        (typeof(Payment), "payments", "payments"),
        (typeof(WebhookEvent), "payments", "webhook_events"),
        (typeof(Refund), "payments", "refunds"),
        (typeof(SmsTemplate), "messaging", "sms_templates"),
        (typeof(SmsCampaign), "messaging", "sms_campaigns"),
        (typeof(SmsMessage), "messaging", "sms_messages"),
        (typeof(AuditLog), "admin", "audit_logs"),

    ];

    // (child, parent) pairs who FK cascades on delete. Every other FK is RESTRICT.

    private static readonly (Type child, Type parent)[] cascades =
    [
        (typeof(CartItem), typeof(VisitorSession)),
        (typeof(WishlistItem), typeof(VisitorSession)),
        (typeof(RecentlyViewed), typeof(VisitorSession)),
        (typeof(ImportRow), typeof(ImportBatch)),
        (typeof(DeliveryZoneArea), typeof(DeliveryZone)),


    ];

    public static void Apply(ModelBuilder modelBuilder)
    {
        // Implementation for applying model configurations

        foreach (var (entity, schema, table) in Tables)
        {
            modelBuilder.Entity(entity).ToTable(table, schema);
        }

        // -----keys
        modelBuilder.Entity<WishlistItem>().HasKey(x => new {x.VisitorId, x.VariantId});
        modelBuilder.Entity<RecentlyViewed>().HasKey(x => new {x.VisitorId, x.ProductId} );
        modelBuilder.Entity<SmsTemplate>().HasKey(x => x.TemplateKey);
        modelBuilder.Entity<AuditLog>().Property(x => x.Id).UseIdentityAlwaysColumn();


        // ------ column types

        modelBuilder.Entity<Brand>().Property(x => x.Name).HasColumnType("citext");
        modelBuilder.Entity<Category>().Property(x => x.Name).HasColumnType("citext");
        modelBuilder.Entity<BagType>().Property(x => x.Name).HasColumnType("citext");
        modelBuilder.Entity<ProductVariant>().Property(x => x.ColorName).HasColumnType("citext");
        modelBuilder.Entity<ProductVariant>().Property(x => x.ColorHex).HasColumnType("char(7)");
        modelBuilder.Entity<CustomerLead>().Property(x => x.Email).HasColumnType("citext");
        modelBuilder.Entity<PromoOffer>().Property(x => x.Code).HasColumnType("citext");
        modelBuilder.Entity<VisitorSession>().Property(x => x.AppliedPromoCode).HasColumnType("citext");
        modelBuilder.Entity<Order>().Property(x => x.TrackingCode).HasColumnType("char(10)");
        modelBuilder.Entity<Order>().Property(x => x.Currency).HasColumnType("char(3)");
        modelBuilder.Entity<Order>().Property(x => x.CustomerEmail).HasColumnType("citext");
        modelBuilder.Entity<Order>().Property(x => x.PromoCode).HasColumnType("citext");
        modelBuilder.Entity<Payment>().Property(x => x.Currency).HasColumnType("char(3)");
        modelBuilder.Entity<AuditLog>().Property(x => x.BeforeState).HasColumnType("jsonb");
        modelBuilder.Entity<AuditLog>().Property(x => x.AfterState).HasColumnType("jsonb");
        modelBuilder.Entity<ImportRow>().Property(x => x.Raw).HasColumnType("jsonb");
        modelBuilder.Entity<ImportRow>().Property(x => x.Errors).HasColumnType("jsonb");
        modelBuilder.Entity<WebhookEvent>().Property(x => x.Payload).HasColumnType("jsonb");
        modelBuilder.Entity<SmsCampaign>().Property(x => x.AudienceFilter).HasColumnType("jsonb");

        
        // ---- unique indexes
        modelBuilder.Entity<Brand>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Brand>().HasIndex(x => x.Slug).IsUnique();
        modelBuilder.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Category>().HasIndex(x => x.Slug).IsUnique();
        modelBuilder.Entity<BagType>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<BagType>().HasIndex(x => x.Slug).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(x => x.ProductCode).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(x => x.Slug).IsUnique();
        modelBuilder.Entity<ProductVariant>().HasIndex(x => x.Sku).IsUnique();
        modelBuilder.Entity<ProductVariant>().HasIndex(x => new { x.ProductId, x.ColorName }).IsUnique();
        modelBuilder.Entity<VisitorSession>().HasIndex(x => x.TokenHash).IsUnique();
        modelBuilder.Entity<CartItem>().HasIndex(x => new { x.VisitorId, x.VariantId }).IsUnique();
        modelBuilder.Entity<CustomerLead>().HasIndex(x => x.PhoneE164).IsUnique();
        modelBuilder.Entity<PromoOffer>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<PromoRedemption>().HasIndex(x => x.OrderId).IsUnique();
        modelBuilder.Entity<DeliveryZone>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<DeliveryZoneArea>().HasIndex(x => new { x.Region, x.Area }).IsUnique().AreNullsDistinct(false);
        modelBuilder.Entity<Order>().HasIndex(x => x.TrackingCode).IsUnique();
        modelBuilder.Entity<StockReservation>().HasIndex(x => new { x.OrderId, x.VariantId }).IsUnique();
        modelBuilder.Entity<Payment>().HasIndex(x => x.Reference).IsUnique();
        modelBuilder.Entity<WebhookEvent>().HasIndex(x => x.DedupeKey).IsUnique();
        modelBuilder.Entity<SmsMessage>().HasIndex(x => x.DedupeKey).IsUnique();       // NULLs are allowed to repeat
        modelBuilder.Entity<ImportRow>().HasIndex(x => new { x.BatchId, x.RowNumber }).IsUnique();
        modelBuilder.Entity<OrderEvent>().HasIndex(x => new { x.OrderId, x.CreatedAt });


         // ---- one-to-one: order -> delivery assignment
        modelBuilder.Entity<Order>().HasOne(o => o.Delivery).WithOne().HasForeignKey<DeliveryAssignment>(d => d.OrderId);

        // ---- foreign keys that have no navigation property
        Fk<ProductImage, ProductVariant>(modelBuilder, x => x.VariantId);
        Fk<StockMovement, ProductVariant>(modelBuilder, x => x.VariantId);
        Fk<StockMovement, Order>(modelBuilder, x => x.OrderId);
        Fk<CartItem, VisitorSession>(modelBuilder, x => x.VisitorId);
        Fk<WishlistItem, VisitorSession>(modelBuilder, x => x.VisitorId);
        Fk<RecentlyViewed, VisitorSession>(modelBuilder, x => x.VisitorId);
        Fk<RecentlyViewed, Product>(modelBuilder, x => x.ProductId);
        Fk<ConsentRecord, CustomerLead>(modelBuilder, x => x.LeadId);
        Fk<PromoRedemption, PromoOffer>(modelBuilder, x => x.PromoId);
        Fk<PromoRedemption, Order>(modelBuilder, x => x.OrderId);
        Fk<PromoRedemption, CustomerLead>(modelBuilder, x => x.LeadId);
        Fk<Order, PromoOffer>(modelBuilder, x => x.PromoId);
        Fk<Order, DeliveryZone>(modelBuilder, x => x.DeliveryZoneId);
        Fk<OrderItem, ProductVariant>(modelBuilder, x => x.VariantId);
        Fk<OrderItem, Product>(modelBuilder, x => x.ProductId);
        Fk<DeliveryAssignment, Courier>(modelBuilder, x => x.CourierId);
        Fk<StockReservation, ProductVariant>(modelBuilder, x => x.VariantId);
        Fk<Refund, Payment>(modelBuilder, x => x.PaymentId);
        Fk<Refund, Order>(modelBuilder, x => x.OrderId);
        Fk<SmsMessage, CustomerLead>(modelBuilder, x => x.LeadId);
        Fk<SmsMessage, Order>(modelBuilder, x => x.OrderId);
        Fk<SmsMessage, SmsCampaign>(modelBuilder, x => x.CampaignId);
        Fk<ImportRow, ImportBatch>(modelBuilder, x => x.BatchId);

        // ---- delete behaviour: RESTRICT everywhere except the documented cascades
        var domainNamespace = typeof(Order).Namespace;
        foreach (var fk in modelBuilder.Model.GetEntityTypes()
                     .Where(e => e.ClrType.Namespace == domainNamespace)
                     .SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = cascades.Contains((fk.DeclaringEntityType.ClrType, fk.PrincipalEntityType.ClrType))
                ? DeleteBehavior.Cascade
                : DeleteBehavior.Restrict;
        }
    }

    private static void Fk<TDependent, TPrincipal>(ModelBuilder b, Expression<Func<TDependent, object?>> key)
        where TDependent : class where TPrincipal : class =>
        b.Entity<TDependent>().HasOne<TPrincipal>().WithMany().HasForeignKey(key);


}