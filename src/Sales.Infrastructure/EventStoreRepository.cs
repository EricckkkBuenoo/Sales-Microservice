
using System.Text.Json;
using Common.Domain;
using KurrentDB.Client;
using Sales.Application;
using Sales.Domain.Orders;
using Sales.Domain.Orders.Events;

namespace Sales.Infrastructure;

public class EventStoreRepository(KurrentDBClient client) : IEventStoreRepository
{
    private readonly KurrentDBClient _client = client;


    public async Task<(List<DomainEvent>, ulong)> Get(string streamId, CancellationToken cancellationToken)
    {
        var events = _client.ReadStreamAsync(Direction.Forwards, streamId, StreamPosition.Start, cancellationToken: cancellationToken);
        ulong version = 0;
        if (await events.ReadState == ReadState.StreamNotFound)
        {
            return ([], version);
        }
        var result = new List<DomainEvent>();

        await foreach (var evnt in events)
        {
            result.Add(Deserialize(evnt.Event));
            version = evnt.Event.EventNumber.ToUInt64();
        }

        return (result, version);
    }
    public async Task Save(Order order, CancellationToken cancellationToken)
    {
        var entityEvents = order.GetUncommitedEvents().ToList();
        var eventsData = entityEvents
            .Select(entityEvent => new EventData(
                Uuid.FromGuid(order.EventId),
                entityEvent.GetType().Name,
                JsonSerializer.SerializeToUtf8Bytes(entityEvent, entityEvent.GetType())
            ))
            .ToArray();

        StreamState streamState =
            order.Version == -1
                ? StreamState.NoStream
                : StreamState.StreamRevision((ulong)order.Version);

        await _client.AppendToStreamAsync(
            $"order-{order.Id}",
            streamState,
            eventsData,
            cancellationToken: cancellationToken
        );
        order.MarkAsCommited();
    }

    private static OrderCreatedDomainEvent Deserialize(EventRecord eventRecord)
     => eventRecord.EventType switch
     {
         nameof(OrderCreatedDomainEvent) => JsonSerializer.Deserialize<OrderCreatedDomainEvent>(eventRecord.Data.Span)!,
         _ => throw new NotImplementedException()
     };
}
