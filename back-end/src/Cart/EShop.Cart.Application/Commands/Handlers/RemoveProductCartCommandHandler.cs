namespace EShop.Cart.Application.Commands.Handlers;

public class RemoveProductCartCommandHandler(ICartRepository cartRepository)
    : IRequestHandler<RemoveProductCartCommand>
{
    public async Task Handle(RemoveProductCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetByUserIdentifierAsync(request.UserIdentifier, cancellationToken);

        cart!.RemoveOrDecreaseProduct(request.Id);
        await cartRepository.SaveAsync(cart, cancellationToken);
    }
}