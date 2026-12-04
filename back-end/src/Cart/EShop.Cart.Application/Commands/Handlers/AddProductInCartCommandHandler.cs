namespace EShop.Cart.Application.Commands.Handlers;

public class AddProductInCartCommandHandler(ICartRepository cartRepository)
    : IRequestHandler<AddProductInCartCommand>
{
    public async Task Handle(AddProductInCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetByUserIdentifierAsync(request.UserIdentifier, cancellationToken)
                   ?? new Domain.AggregatesModel.CartAggregate.Cart(request.UserIdentifier);

        var product = new Product(request.Id,
                                  request.Name,
                                  request.Price);
        cart.AddProduct(product);

        await cartRepository.SaveAsync(cart, cancellationToken);
    }
}