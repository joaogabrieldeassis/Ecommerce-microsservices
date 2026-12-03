namespace EShop.Cart.Application.Commands.Handlers;

public class RemoveProductCartCommandHandler(INotifier notifier, ICartRepository cartRepository)
    : CartCommandHandlerBase(notifier, cartRepository), IRequestHandler<RemoveProductCartCommand>
{
    public async Task Handle(RemoveProductCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await GetRequiredCartAsync(request.UserIdentifier, cancellationToken);
        cart.RemoveOrDecreaseProduct(request.Id);
        await _cartRepository.SaveAsync(cart, cancellationToken);
    }
}
