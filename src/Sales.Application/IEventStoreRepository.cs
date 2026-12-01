using Sales.Domain.Orders;

namespace Sales.Application;


public interface IEventStoreRepository
{
    public Task Save(Order order, CancellationToken cancellationToken);
}