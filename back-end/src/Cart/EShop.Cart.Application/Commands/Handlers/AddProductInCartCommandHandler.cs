namespace EShop.Cart.Application.Commands.Handlers;

public class AddProductInCartCommandHandler(INotifier notifier, ICartRepository cartRepository)
    : CartCommandHandlerBase(notifier, cartRepository), IRequestHandler<AddProductInCartCommand>
{
    public async Task Handle(AddProductInCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await GetCartAsync(request.UserIdentifier, cancellationToken)
                   ?? new Domain.AggregatesModel.CartAggregate.Cart(request.UserIdentifier);

        cart.AddOrIncreaseProduct(new Product(request.Id, request.Name, request.Price, request.Quantity));
        await _cartRepository.SaveAsync(cart, cancellationToken);
    }
}
