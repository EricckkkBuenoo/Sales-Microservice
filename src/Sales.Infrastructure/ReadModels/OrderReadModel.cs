using Sales.Domain.Orders.Enums;
using Sales.Domain.PaymentMethods.Enum;

namespace Sales.Infrastructure.ReadModels;

public sealed class OrderReadModel
{
    public Guid Id { get; set; }
    public decimal TotalPrice { get; set; }
    public OrderStatus Status { get; set; }
    public PaymentType PaymentType { get; set; }
}
