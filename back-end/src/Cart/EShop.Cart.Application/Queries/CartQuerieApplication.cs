namespace EShop.Cart.Application.Queries;

public class CartQuerieApplication(ICartRepository cartRepository) : ICartQuerieApplication
{
    private readonly ICartRepository _cartRepository = cartRepository;

    public Task<Domain.AggregatesModel.CartAggregate.Cart?> GetCartUserAsync(string userIdentifier,
                                                                            CancellationToken cancellationToken)
    {
        return _cartRepository.GetByUserIdentifierAsync(userIdentifier, cancellationToken);
    }
}
