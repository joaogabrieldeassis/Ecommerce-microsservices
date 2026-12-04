namespace EShop.Cart.Application.Commands.Handlers;

public class IncreaseProductQuantityCommandHandler(ICartRepository cartRepository)
    : IRequestHandler<IncreaseProductQuantityCommand>
{
    public async Task Handle(IncreaseProductQuantityCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetByUserIdentifierAsync(request.UserIdentifier, cancellationToken);

        cart!.IncreaseProductQuantity(request.Id);
        await cartRepository.SaveAsync(cart, cancellationToken);
    }
}