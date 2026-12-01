using Common.Application.Interfaces;
using Common.Domain;
using Sales.Domain.PaymentMethods.Enum;

namespace Sales.Application.Orders.CreateOrder;


public record InstallmentRequest(
    int Count,
    int IntervalInDays
);
public record OrderItemRequest(
    Guid ProductId,
    int Quantity);

public record PaymentMethodRequest(
    PaymentType PaymentType,
    InstallmentRequest? Installment,
    string Description
);

public record CreateOrderCommand(
    List<OrderItemRequest> Items,
    PaymentMethodRequest PaymentMethod

) : ICommand<AddProductToPromotionResponse>;