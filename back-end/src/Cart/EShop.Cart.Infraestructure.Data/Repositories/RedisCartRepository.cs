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

    public async Task<CartEntity?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var value = await _database.StringGetAsync(BuildKey(userId));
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
        await _database.StringSetAsync(BuildKey(cart.UserId), payload);
    }

    public async Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await _database.KeyDeleteAsync(BuildKey(userId));
    }

    private static string BuildKey(Guid userId) => $"cart:{userId}";
}
