using Microsoft.Extensions.DependencyInjection;
using Sales.Application;

namespace Sales.Infrastructure;

public static class InfrastructureDependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddSalesInfrastructure()
        {
            services.AddKurrentDBClient();
            services.AddScoped<IEventStoreRepository, EventStoreRepository>();
            return services;
        }
    }
}