namespace EShop.Cart.Application.Validations;

public class DecreaseProductQuantityCommandValidation : AbstractValidator<DecreaseProductQuantityCommand>
{
    private readonly ICartRepository _cartRepository;

    public DecreaseProductQuantityCommandValidation(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
        this.RequireUserIdentifier(command => command.UserIdentifier);
        this.RequireProductId(command => command.Id);
        RuleFor(command => command).CustomAsync(ValidateProductInCartAsync);
    }

    private async Task ValidateProductInCartAsync(DecreaseProductQuantityCommand command,
                                                  ValidationContext<DecreaseProductQuantityCommand> context,
                                                  CancellationToken cancellationToken)
    {
        var cart = await CartProductRules.RequireProductInCartAsync(
            _cartRepository,
            command.UserIdentifier,
            command.Id,
            message => context.AddFailure(message),
            cancellationToken);

        AddMinimumQuantityFailure(cart, command.Id, context);
    }

    private static void AddMinimumQuantityFailure(Domain.AggregatesModel.CartAggregate.Cart? cart,
                                                  Guid productId,
                                                  ValidationContext<DecreaseProductQuantityCommand> context)
    {
        var product = cart?.Products.FirstOrDefault(item => item.Id == productId);
        if (product is not null && product.Quantity <= 1)
            context.AddFailure("A quantidade mínima do produto é 1.");
    }
}
