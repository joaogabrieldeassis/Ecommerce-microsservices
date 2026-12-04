namespace EShop.Cart.Application.Commands.Handlers;

public class DecreaseProductQuantityCommandHandler(ICartRepository cartRepository)
    : IRequestHandler<DecreaseProductQuantityCommand>
{
    public async Task Handle(DecreaseProductQuantityCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetByUserIdentifierAsync(request.UserIdentifier, cancellationToken);

        cart!.DecreaseProductQuantity(request.Id);
        await cartRepository.SaveAsync(cart, cancellationToken);
    }
}