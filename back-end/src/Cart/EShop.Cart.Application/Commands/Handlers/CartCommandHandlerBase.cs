namespace EShop.Cart.Application.Commands.Handlers;

public class CartCommandHandlerBase(INotifier notifier,
                                    IHttpContextAccessor httpContext,
                                    ICartRepository cartRepository)
    : CommandHandlerBase(notifier, httpContext)
{
    protected readonly ICartRepository CartRepository = cartRepository;

    protected Task<Domain.AggregatesModel.CartAggregate.Cart?> GetCartAsync(CancellationToken cancellationToken)
    {
        return CartRepository.GetByUserIdAsync(GetUserId(), cancellationToken);
    }

    protected async Task<Domain.AggregatesModel.CartAggregate.Cart> GetRequiredCartAsync(
        CancellationToken cancellationToken)
    {
        return (await GetCartAsync(cancellationToken))!;
    }
}
