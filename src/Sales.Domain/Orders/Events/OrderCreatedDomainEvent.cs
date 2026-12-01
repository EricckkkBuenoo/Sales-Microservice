using Common.Domain;
using Common.Domain.ValueObjects;
using Sales.Domain.Orders.Enums;
using Sales.Domain.PaymentMethods;

namespace Sales.Domain.Orders.Events;


public sealed record OrderCreatedDomainEvent(OrderId Id, Price TotalPrice, PaymentMethod PaymentMethod, List<OrderItem> Items) : DomainEvent;