namespace EShop.Cart.Domain.Interfaces;

public interface ICartRepository
{
    Task<AggregatesModel.CartAggregate.Cart?> GetByUserIdentifierAsync(string userIdentifier,
                                                                       CancellationToken cancellationToken = default);
    Task SaveAsync(AggregatesModel.CartAggregate.Cart cart, CancellationToken cancellationToken = default);
    Task DeleteAsync(string userIdentifier, CancellationToken cancellationToken = default);
}
