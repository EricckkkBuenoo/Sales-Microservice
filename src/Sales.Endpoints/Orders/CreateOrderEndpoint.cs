using Common.Domain;
using Common.Endpoints;
using FastEndpoints;
using Sales.Application.Orders.CreateOrder;
using Commands = Common.Application.Interfaces;
namespace Sales.Endpoints.Orders;

public class CreateOrderEndpoint(Commands.ICommandHandler<CreateOrderCommand, AddProductToPromotionResponse> handler)
    : Endpoint<CreateOrderCommand, Unit>
{
    public override void Configure()
    {
        Group<SalesGroup>();
    }

    public override async Task HandleAsync(
        CreateOrderCommand command,
        CancellationToken ct
    )
    {
        var result = await handler.Handle(command, ct);
        await Send.Respond(result, ct);
    }
}
