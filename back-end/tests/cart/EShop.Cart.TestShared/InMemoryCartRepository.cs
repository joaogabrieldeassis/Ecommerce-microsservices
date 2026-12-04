using EShop.Cart.Domain.Interfaces;

namespace EShop.Cart.TestShared;

public class InMemoryCartRepository : ICartRepository
{
    private readonly Dictionary<string, CartEntity> _carts = [];

    public Task<CartEntity?> GetByUserIdentifierAsync(string userIdentifier,
                                                      CancellationToken cancellationToken = default)
    {
        _carts.TryGetValue(userIdentifier, out var cart);
        return Task.FromResult(cart is null || cart.IsDeleted ? null : cart);
    }

    public Task SaveAsync(CartEntity cart, CancellationToken cancellationToken = default)
    {
        _carts[cart.UserIdentifier] = cart;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string userIdentifier, CancellationToken cancellationToken = default)
    {
        _carts.Remove(userIdentifier);
        return Task.CompletedTask;
    }
}
