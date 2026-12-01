
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace Sales.Endpoints;

public sealed class SalesGroup : Group
{
    public SalesGroup()
    {
        Configure(
            "sales",
            ep =>
            {
                ep.Description(x => x.WithTags("Sales"));
                ep.AllowAnonymous();
            }
        );
    }
}
