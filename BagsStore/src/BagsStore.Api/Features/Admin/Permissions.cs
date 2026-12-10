namespace BagsStore.Api.Features.Admin;

/// <summary>
/// Permissions are stored as role claims (type "permission"), so the role-to-permission matrix is data, not code.
/// Every permission also becomes an authorization policy of the same name (see AdminModule).
/// </summary>


public static class Permissions
{
    public const string ClaimType = "permission";

    public const string CatalogManage = "catalog.manage";
    public const string StockManage = "stock.manage";
    public const string ImportsManage = "imports.manage";
    public const string OrdersView = "orders.view";
    public const string OrdersManage = "orders.manage";
    public const string SmsSendManual = "sms.send_manual";
    public const string SmsView = "sms.view";
    public const string SmsTemplates = "sms.templates";
    public const string CampaignsManage = "campaigns.manage";
    public const string CustomersView = "customers.view";
    public const string CustomersManage = "customers.manage";
    public const string PromosManage = "promos.manage";
    public const string ZonesManage = "zones.manage";
    public const string ReportsView = "reports.view";
    public const string ReportsExport = "reports.export";
    public const string RefundsManage = "refunds.manage";
    public const string StaffManage = "staff.manage";
    public const string AuditView = "audit.view";

    public static readonly string[] All =
    [
        CatalogManage, StockManage, ImportsManage, OrdersView, OrdersManage, SmsSendManual, SmsView, SmsTemplates,
        CampaignsManage, CustomersView, CustomersManage, PromosManage, ZonesManage, ReportsView, ReportsExport,
        RefundsManage, StaffManage, AuditView,
    ];
}