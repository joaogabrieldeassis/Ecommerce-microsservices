namespace EShop.Cart.Application.Validations;

internal static class CartProductRules
{
    public static async Task<Domain.AggregatesModel.CartAggregate.Cart?> RequireProductInCartAsync(
        ICartRepository cartRepository,
        string userIdentifier,
        Guid productId,
        Action<string> addFailure,
        CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetByUserIdentifierAsync(userIdentifier, cancellationToken);
        AddMissingProductFailures(cart, productId, addFailure);
        return cart;
    }

    public static void AddMissingProductFailures(Domain.AggregatesModel.CartAggregate.Cart? cart,
                                                 Guid productId,
                                                 Action<string> addFailure)
    {
        if (cart is null)
        {
            addFailure("Carrinho não encontrado.");
            return;
        }

        if (cart.Products.All(product => product.Id != productId))
            addFailure("Esse produto não se encontra no carrinho");
    }

    public static void AddDuplicateProductFailure(Domain.AggregatesModel.CartAggregate.Cart? cart,
                                                  Guid productId,
                                                  Action<string> addFailure)
    {
        if (cart?.Products.Any(product => product.Id == productId) == true)
            addFailure("Esse produto já existe no carrinho.");
    }
}
