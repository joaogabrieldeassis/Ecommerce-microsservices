namespace EShop.Cart.Application.Commands.Handlers;

public class AddProductInCartCommandHandler(INotifier notifier,
                                            ICartRepository cartRepository,
                                            IHttpContextAccessor httpContext)
    : CartCommandHandlerBase(notifier, httpContext, cartRepository), IRequestHandler<AddProductInCartCommand>
{
    public async Task Handle(AddProductInCartCommand request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var cart = await GetCartAsync(cancellationToken)
                   ?? new Domain.AggregatesModel.CartAggregate.Cart(userId);

        cart.AddOrIncreaseProduct(new Product(request.Id, request.Name, request.Price, request.Quantity));
        await CartRepository.SaveAsync(cart, cancellationToken);
    }
}
