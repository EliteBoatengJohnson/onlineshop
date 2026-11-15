using BagsStore.Domain.Enums;

namespace BagsStore.Domain.Rules;

public static class OrderStateMachine
{
     private static readonly IReadOnlyDictionary<OrderStatus, OrderStatus[]> Allowed =
     new Dictionary<OrderStatus, OrderStatus[]>
     {
          [OrderStatus.PendingPayment] = [OrderStatus.Paid, OrderStatus.Expired],
          [OrderStatus.Paid] = [OrderStatus.Packaging, OrderStatus.Cancelled],
          [OrderStatus.Packaging] = [OrderStatus.OutForDelivery,OrderStatus.Cancelled],
          [OrderStatus.Delivered] = [OrderStatus.Returned],
     };

     public static bool CanTransition(OrderStatus from, OrderStatus to) =>
          Allowed.TryGetValue(from, out var next) && next.Contains(to);


     public static IReadOnlyList<OrderStatus> NextStates(OrderStatus from) =>
          Allowed.TryGetValue(from, out var next) ? next : [];

     public static string PublicLabel(OrderStatus status) => status switch
     {
          OrderStatus.PendingPayment => "Awaiting payment",
          OrderStatus.Paid => "Payment confirmed",
          OrderStatus.Packaging => "Packaging",
          OrderStatus.OutForDelivery => "Out for delivery",
          OrderStatus.Delivered => "Delivered",
          OrderStatus.Cancelled =>  "Cancelled",
          OrderStatus.Returned => "Returned",
          OrderStatus.Expired => "Payment window expired",

          _=> status.ToString(),
     };
}
