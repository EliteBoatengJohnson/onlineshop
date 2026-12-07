using BagsStore.Domain.Enums;
using BagsStore.Domain.Rules;
using Shouldly;
using Xunit;

namespace BagsStore.Domain.Tests;

public class OrderStateMachineTests
{
    [Theory]
    [InlineData(OrderStatus.PendingPayment, OrderStatus.Paid)]
    [InlineData(OrderStatus.PendingPayment, OrderStatus.Expired)]
    [InlineData(OrderStatus.Paid, OrderStatus.Packaging)]
    [InlineData(OrderStatus.Paid, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Packaging, OrderStatus.OutForDelivery)]
    [InlineData(OrderStatus.OutForDelivery, OrderStatus.Delivered)]
    [InlineData(OrderStatus.OutForDelivery, OrderStatus.Packaging)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Returned)]
    public void Allowed_transitions(OrderStatus from, OrderStatus to) =>
        OrderStateMachine.CanTransition(from, to).ShouldBeTrue();

    [Theory]
    [InlineData(OrderStatus.PendingPayment, OrderStatus.Delivered)]
    [InlineData(OrderStatus.Paid, OrderStatus.Delivered)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Expired, OrderStatus.Paid)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Paid)]
    [InlineData(OrderStatus.Returned, OrderStatus.Delivered)]
    public void Everything_else_is_rejected(OrderStatus from, OrderStatus to) =>
        OrderStateMachine.CanTransition(from, to).ShouldBeFalse();

    [Fact]
    public void Every_status_has_a_public_label()
    {
        foreach (var status in Enum.GetValues<OrderStatus>())
            OrderStateMachine.PublicLabel(status).ShouldNotBeNullOrWhiteSpace();
    }
}
