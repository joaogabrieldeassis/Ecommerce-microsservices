using EShop.Cart.Domain.Interfaces;

namespace EShop.Cart.TestShared;

public class InMemoryCartRepository : ICartRepository
{
    private readonly Dictionary<Guid, CartEntity> _carts = [];

    public Task<CartEntity?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _carts.TryGetValue(userId, out var cart);
        return Task.FromResult(cart is null || cart.IsDeleted ? null : cart);
    }

    public Task SaveAsync(CartEntity cart, CancellationToken cancellationToken = default)
    {
        _carts[cart.UserId] = cart;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _carts.Remove(userId);
        return Task.CompletedTask;
    }
}
