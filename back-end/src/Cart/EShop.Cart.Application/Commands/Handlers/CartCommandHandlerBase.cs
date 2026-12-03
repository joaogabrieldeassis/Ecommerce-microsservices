namespace EShop.Cart.Application.Commands.Handlers;

public class CartCommandHandlerBase(INotifier notifier, ICartRepository cartRepository)
    : CommandHandlerBase(notifier)
{
    protected readonly ICartRepository _cartRepository = cartRepository;

    protected Task<Domain.AggregatesModel.CartAggregate.Cart?> GetCartAsync(string userIdentifier,
                                                                           CancellationToken cancellationToken)
    {
        return _cartRepository.GetByUserIdentifierAsync(userIdentifier, cancellationToken);
    }

    protected async Task<Domain.AggregatesModel.CartAggregate.Cart> GetRequiredCartAsync(
        string userIdentifier,
        CancellationToken cancellationToken)
    {
        return (await GetCartAsync(userIdentifier, cancellationToken))!;
    }
}
