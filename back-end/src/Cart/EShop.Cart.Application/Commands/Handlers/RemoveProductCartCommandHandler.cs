namespace EShop.Cart.Application.Commands.Handlers;

public class RemoveProductCartCommandHandler(INotifier notifier,
                                             IHttpContextAccessor httpContext,
                                             ICartRepository cartRepository)
    : CartCommandHandlerBase(notifier, httpContext, cartRepository), IRequestHandler<RemoveProductCartCommand>
{
    public async Task Handle(RemoveProductCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await GetCartAsync(cancellationToken);
        if (!ProductExistsOrNotify(cart, request.Id))
            return;

        cart!.RemoveOrDecreaseProduct(request.Id);
        await CartRepository.SaveAsync(cart, cancellationToken);
    }

    private bool ProductExistsOrNotify(Domain.AggregatesModel.CartAggregate.Cart? cart, Guid productId)
    {
        if (cart is null)
        {
            Notify("Carrinho não encontrado.");
            return false;
        }

        if (cart.Products.Any(p => p.Id == productId))
            return true;

        Notify("Esse produto não se encontra no carrinho");
        return false;
    }
}
