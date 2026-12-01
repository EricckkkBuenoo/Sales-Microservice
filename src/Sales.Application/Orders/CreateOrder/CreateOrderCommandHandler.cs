using Common.Application.Interfaces;
using Common.Domain;
using Common.Domain.Errors;
using Sales.Domain.Orders;

namespace Sales.Application.Orders.CreateOrder;

public class CreateOrderCommandHandler(IEventStoreRepository eventSourcingRepository) : ICommandHandler<CreateOrderCommand, AddProductToPromotionResponse>
{
    private readonly IEventStoreRepository _eventSourcingRepository = eventSourcingRepository;

    public async Task<Result<AddProductToPromotionResponse>> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var order = command.ToOrder();
        if (order is DomainError error)
        {
            return error;
        }
        await _eventSourcingRepository.Save(order.Value, cancellationToken);
        return new AddProductToPromotionResponse(order.Id.Value);


    }
}