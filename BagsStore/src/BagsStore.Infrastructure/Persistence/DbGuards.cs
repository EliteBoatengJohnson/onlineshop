using System;

namespace BagsStore.Infrastructure.Persistence;


/// <summary>
/// Idempotent SQL applied after EF migrations: things EF cannot (or should not) model.
/// Safe to run on every deploy. It adds the database-level safety nets:
///   * CHECK constraints (never oversell, totals add up, promo rules)
///   * partial / unique-partial indexes (one SUCCESS payment per order, one fallback zone, hot-path indexes)
///   * the search_vector column, the append-only audit log trigger, the lead_stats view
///   * seed rows the app needs to function (SMS templates)
/// Executed through ADO.NET (not ExecuteSqlRaw) so braces in regexes are not treated as format placeholders.
/// </summary>
public static class DbGuards
{
    public static async Task ApplyAsync(AppdbContext db, CancellationToken ct = default)
    {
        await db.Database.OpenConnectionAsync(ct);
        try
        {
            await using var cmd = db.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = Script;
            cmd.CommandTimeout =120;
            await cmd.ExecuteNonQueryAsync(ct);
        }
        finally
        {
            
            await db.Database.CloseConnectionAsync();
        }
    }
    public const string Script = """
        -- ---------- search ----------
        ALTER TABLE catalog.products ADD COLUMN IF NOT EXISTS search_vector tsvector
            GENERATED ALWAYS AS (to_tsvector('simple', coalesce(name, '') || ' ' || coalesce(description, ''))) STORED;
        CREATE INDEX IF NOT EXISTS ix_products_search    ON catalog.products USING gin (search_vector);
        CREATE INDEX IF NOT EXISTS ix_products_name_trgm ON catalog.products USING gin (name gin_trgm_ops);

        -- ---------- CHECK constraints ----------
        DO $$
        DECLARE c record;
        BEGIN
            FOR c IN SELECT * FROM (VALUES
                ('catalog.product_variants', 'ck_variant_qty',
                    'stock_qty >= 0 AND reserved_qty >= 0 AND reserved_qty <= stock_qty'),
                ('catalog.products', 'ck_discount_below_price',
                    'discount_price IS NULL OR (discount_price >= 0 AND discount_price < price)'),
                ('sales.orders', 'ck_order_total',
                    'total = subtotal - discount_amount + delivery_fee'),
                ('sales.order_items', 'ck_line_total',
                    'line_total = unit_price * quantity AND quantity > 0'),
                ('shopper.cart_items', 'ck_cart_qty', 'quantity > 0'),
                ('sales.stock_reservations', 'ck_reservation_qty', 'quantity > 0'),
                ('promo.promo_offers', 'ck_promo_value',
                    '(discount_type = ''PERCENT'' AND discount_value > 0 AND discount_value <= 100) OR (discount_type = ''FIXED'' AND discount_value > 0) OR (discount_type = ''FREE_DELIVERY'' AND discount_value IS NULL)'),
                ('promo.promo_offers', 'ck_promo_window', 'ends_at > starts_at'),
                ('promo.promo_offers', 'ck_promo_usage', 'max_uses IS NULL OR used_count <= max_uses'),
                ('crm.customer_leads', 'ck_phone_format',
                    'anonymized_at IS NOT NULL OR phone_e164 ~ ''^\+[1-9][0-9]{7,14}$'''),
                ('sales.delivery_zones', 'ck_eta', 'eta_max_days >= eta_min_days'),
                ('payments.payments', 'ck_payment_amount', 'amount > 0')
            ) AS t(tbl, name, expr)
            LOOP
                IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = c.name AND conrelid = c.tbl::regclass) THEN
                    EXECUTE format('ALTER TABLE %s ADD CONSTRAINT %I CHECK (%s)', c.tbl, c.name, c.expr);
                END IF;
            END LOOP;
        END $$;

        -- ---------- partial and unique-partial indexes ----------
        CREATE UNIQUE INDEX IF NOT EXISTS uq_one_success_per_order ON payments.payments (order_id) WHERE status = 'SUCCESS';
        CREATE UNIQUE INDEX IF NOT EXISTS uq_one_fallback_zone     ON sales.delivery_zones (is_fallback) WHERE is_fallback;

        CREATE INDEX IF NOT EXISTS ix_products_brand    ON catalog.products (brand_id)    WHERE is_active AND deleted_at IS NULL;
        CREATE INDEX IF NOT EXISTS ix_products_category ON catalog.products (category_id) WHERE is_active AND deleted_at IS NULL;
        CREATE INDEX IF NOT EXISTS ix_products_type     ON catalog.products (type_id)     WHERE is_active AND deleted_at IS NULL;
        CREATE INDEX IF NOT EXISTS ix_products_price    ON catalog.products (price)       WHERE is_active AND deleted_at IS NULL;
        CREATE INDEX IF NOT EXISTS ix_variants_color_instock ON catalog.product_variants (color_name) WHERE is_active AND stock_qty > reserved_qty;

        CREATE INDEX IF NOT EXISTS ix_orders_status          ON sales.orders (status, created_at DESC);
        CREATE INDEX IF NOT EXISTS ix_orders_pending_expiry  ON sales.orders (expires_at) WHERE status = 'PENDING_PAYMENT';
        CREATE INDEX IF NOT EXISTS ix_orders_attention       ON sales.orders (created_at DESC) WHERE requires_attention;
        CREATE INDEX IF NOT EXISTS ix_orders_paid_at         ON sales.orders (paid_at) WHERE paid_at IS NOT NULL;
        CREATE INDEX IF NOT EXISTS ix_reservations_active_expiry ON sales.stock_reservations (expires_at) WHERE status = 'ACTIVE';

        CREATE INDEX IF NOT EXISTS ix_sms_due          ON messaging.sms_messages (next_attempt_at) WHERE status = 'QUEUED';
        CREATE INDEX IF NOT EXISTS ix_sms_stale_lock   ON messaging.sms_messages (locked_until)    WHERE status = 'SENDING';
        CREATE INDEX IF NOT EXISTS ix_sms_provider_msg ON messaging.sms_messages (provider_message_id) WHERE provider_message_id IS NOT NULL;

        CREATE INDEX IF NOT EXISTS ix_leads_opted_in   ON crm.customer_leads (id) WHERE sms_opt_in AND anonymized_at IS NULL;
        CREATE INDEX IF NOT EXISTS ix_sessions_expiry  ON shopper.visitor_sessions (expires_at);
        CREATE INDEX IF NOT EXISTS ix_audit_entity     ON admin.audit_logs (entity_type, entity_id);
        CREATE INDEX IF NOT EXISTS ix_audit_actor      ON admin.audit_logs (actor_admin_id, created_at DESC);

        -- ---------- append-only audit log ----------
        CREATE OR REPLACE FUNCTION admin.forbid_audit_mutation() RETURNS trigger
        LANGUAGE plpgsql AS $f$
        BEGIN
            RAISE EXCEPTION 'admin.audit_logs is append-only';
        END;
        $f$;

        DROP TRIGGER IF EXISTS trg_audit_logs_immutable ON admin.audit_logs;
        CREATE TRIGGER trg_audit_logs_immutable BEFORE UPDATE OR DELETE ON admin.audit_logs
            FOR EACH ROW EXECUTE FUNCTION admin.forbid_audit_mutation();

        DROP TRIGGER IF EXISTS trg_audit_logs_no_truncate ON admin.audit_logs;
        CREATE TRIGGER trg_audit_logs_no_truncate BEFORE TRUNCATE ON admin.audit_logs
            FOR EACH STATEMENT EXECUTE FUNCTION admin.forbid_audit_mutation();
        -- In production also: REVOKE UPDATE, DELETE, TRUNCATE ON admin.audit_logs FROM <app role>;

        -- ---------- derived lead statistics (cannot drift after refunds) ----------
        CREATE OR REPLACE VIEW crm.lead_stats AS
        SELECT  l.id AS lead_id,
                count(o.id) FILTER (WHERE o.paid_at IS NOT NULL) AS total_orders,
                coalesce(sum(o.total) FILTER (WHERE o.paid_at IS NOT NULL AND o.refund_state <> 'REFUNDED'), 0) AS lifetime_spend,
                max(o.paid_at) AS last_order_at
        FROM    crm.customer_leads l
        LEFT JOIN sales.orders o ON o.lead_id = l.id
        GROUP BY l.id;

        -- ---------- seed: SMS templates (keep plain ASCII so messages stay GSM-7) ----------
        INSERT INTO messaging.sms_templates (template_key, body, is_active, updated_at) VALUES
            ('PAYMENT_CONFIRMED', 'Hi {name}, we received your payment of GHS {amount}. Order {tracking_code}. Estimated delivery: {eta}.', true, now()),
            ('DISPATCHED',        'Hi {name}, your order {tracking_code} is on its way.', true, now()),
            ('DELIVERED',         'Hi {name}, your order {tracking_code} has been delivered. Thank you for shopping with us.', true, now())
        ON CONFLICT (template_key) DO NOTHING;
        """;
}
