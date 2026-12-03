using EShop.Cart.Domain.Interfaces;
using EShop.Cart.Infraestructure.Data.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace EShop.Cart.Infraestructure.Data.Extensions;

public static class RedisExtensions
{
    public static IServiceCollection AddCartRedis(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Connection string 'Redis' was not found.");

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(connectionString));
        services.AddScoped<ICartRepository, RedisCartRepository>();

        return services;
    }
}
