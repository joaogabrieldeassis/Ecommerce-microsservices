using System.Text.Json;
using EShop.Cart.Domain.Interfaces;
using EShop.Cart.Infraestructure.Data.Serialization;
using StackExchange.Redis;
using CartEntity = EShop.Cart.Domain.AggregatesModel.CartAggregate.Cart;

namespace EShop.Cart.Infraestructure.Data.Repositories;

public class RedisCartRepository(IConnectionMultiplexer connection) : ICartRepository
{
    private static readonly JsonSerializerOptions _jsonOptions = DomainJsonOptions.CreateJsonOptions();
    private static readonly TimeSpan _cartExpiration = TimeSpan.FromHours(1);

    private readonly IDatabase _database = connection.GetDatabase();

    public async Task<CartEntity?> GetByUserIdentifierAsync(string userIdentifier,
                                                            CancellationToken cancellationToken = default)
    {
        var value = await _database.StringGetAsync(BuildKey(userIdentifier));
        if (value.IsNullOrEmpty)
            return null;

        var cart = JsonSerializer.Deserialize<CartEntity>((string)value!, _jsonOptions);
        if (cart is null || cart.IsDeleted)
            return null;

        return cart;
    }

    public async Task SaveAsync(CartEntity cart, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Serialize(cart, _jsonOptions);
        await _database.StringSetAsync(BuildKey(cart.UserIdentifier), payload, _cartExpiration);
    }

    private static string BuildKey(string userIdentifier) => $"cart:{userIdentifier}";
}
