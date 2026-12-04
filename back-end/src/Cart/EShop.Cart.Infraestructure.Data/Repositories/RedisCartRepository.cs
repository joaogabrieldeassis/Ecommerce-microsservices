using System.Text.Json;
using EShop.Cart.Domain.Interfaces;
using StackExchange.Redis;
using CartEntity = EShop.Cart.Domain.AggregatesModel.CartAggregate.Cart;

namespace EShop.Cart.Infraestructure.Data.Repositories;

public class RedisCartRepository(IConnectionMultiplexer connection) : ICartRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IDatabase _database = connection.GetDatabase();

    public async Task<CartEntity?> GetByUserIdentifierAsync(string userIdentifier,
                                                            CancellationToken cancellationToken = default)
    {
        var value = await _database.StringGetAsync(BuildKey(userIdentifier));
        if (value.IsNullOrEmpty)
            return null;

        var document = JsonSerializer.Deserialize<CartDocument>((string)value!, JsonOptions);
        if (document is null || document.IsDeleted)
            return null;

        return CartDocumentMapper.ToDomain(document);
    }

    public async Task SaveAsync(CartEntity cart, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Serialize(CartDocumentMapper.ToDocument(cart), JsonOptions);
        await _database.StringSetAsync(BuildKey(cart.UserIdentifier), payload);
    }

    public async Task DeleteAsync(string userIdentifier, CancellationToken cancellationToken = default)
    {
        await _database.KeyDeleteAsync(BuildKey(userIdentifier));
    }

    private static string BuildKey(string userIdentifier) => $"cart:{userIdentifier}";
}
