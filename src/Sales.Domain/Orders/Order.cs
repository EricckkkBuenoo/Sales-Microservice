using Common.Domain;
using Common.Domain.Extensions;
using Common.Domain.ValueObjects;
using Sales.Domain.Orders.Enums;
using Sales.Domain.Orders.Events;
using Sales.Domain.PaymentMethods;

namespace Sales.Domain.Orders;

public class Order : EventSourcedAggregateRoot<OrderId>
{
    private readonly List<OrderItem> _items = [];
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public PaymentMethod PaymentMethod { get; private set; } = null!;
    public OrderStatus Status { get; private set; }

    public Price TotalPrice => _items.Aggregate(Price.Zero, (total, item) => total + item.UnitPrice * item.Quantity);

    private Order(OrderId id)
        : base(id) { }

    public static Result<Order> Create(Price totalPrice, PaymentMethod paymentMethod, List<OrderItem> items)
        => Result.Success.Map(_ =>
        {
            var order = new Order(OrderId.New());
            order.Raise(new OrderCreatedDomainEvent(order.Id, totalPrice, paymentMethod, items));
            return order;
        });



    protected override void Apply(DomainEvent @event)
    {
        switch (@event)
        {
            case OrderCreatedDomainEvent orderCreated:
                Status = OrderStatus.Pending;
                PaymentMethod = orderCreated.PaymentMethod;
                _items.AddRange(orderCreated.Items.Select(item => OrderItem.Rehydrate(item.Id, item.ProductId, item.Quantity, item.UnitPrice)));
                break;
        }
    }

}

public readonly record struct OrderId(Guid Value)
{
    public static OrderId New() => new(Guid.CreateVersion7());
}
