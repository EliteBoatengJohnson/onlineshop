namespace BagsStore.Domain.Enums;

// Stored in PostgreSQL as SCREAMING_SNAKE_CASE text (PendingPayment -> 'PENDING_PAYMENT').
// See Infrastructure/Persistence/ScreamingSnakeEnumConverter.cs.
public enum OrderStatus { PendingPayment, Paid, Packaging, OutForDelivery, Delivered, Cancelled, Returned, Expired }
public enum OrderRefundState { None, Required, Requested, Refunded }
public enum PaymentStatus { Initiated, Success, Failed, Abandoned, Duplicate }
public enum ReservationStatus { Active, Consumed, Released, Expired }
public enum StockReason { Intake, WriteOff, Adjustment, Sale, Return, Import }
public enum ActorType { System, Admin, Customer }
public enum ConsentAction { OptIn, OptOut }
public enum ConsentSource { Checkout, UnsubscribeLink, Admin, Request }
public enum DiscountType { Percent, Fixed, FreeDelivery }
public enum WebhookStatus { Received, Processed, Ignored, Failed }
public enum RefundStatus { Requested, Processing, Completed, Failed }
public enum SmsKind { PaymentConfirm, StatusUpdate, NewArrival }
public enum SmsStatus { Queued, Sending, Sent, Delivered, Failed, Dead }
public enum SmsEncoding { Gsm7, Ucs2 }
public enum CampaignStatus { Draft, Scheduled, Sending, Completed, Cancelled, Failed }
public enum ImportBatchStatus { Validating, Ready, HasErrors, Committing, Committed, Discarded, Failed }
public enum ImportRowStatus { Valid, Error }