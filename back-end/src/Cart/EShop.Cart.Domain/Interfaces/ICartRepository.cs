namespace EShop.Cart.Domain.Interfaces;

public interface ICartRepository
{
    Task<AggregatesModel.CartAggregate.Cart?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task SaveAsync(AggregatesModel.CartAggregate.Cart cart, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default);
}
