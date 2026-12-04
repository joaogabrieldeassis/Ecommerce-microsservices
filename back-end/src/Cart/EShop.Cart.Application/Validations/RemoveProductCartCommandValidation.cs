namespace EShop.Cart.Application.Validations;

public class RemoveProductCartCommandValidation : AbstractValidator<RemoveProductCartCommand>
{
    private readonly ICartRepository _cartRepository;

    public RemoveProductCartCommandValidation(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
        this.RequireUserIdentifier(command => command.UserIdentifier);
        this.RequireProductId(command => command.Id);
        RuleFor(command => command).CustomAsync(ValidateProductInCartAsync);
    }

    private Task ValidateProductInCartAsync(RemoveProductCartCommand command,
                                            ValidationContext<RemoveProductCartCommand> context,
                                            CancellationToken cancellationToken)
    {
        return CartProductRules.RequireProductInCartAsync(
            _cartRepository,
            command.UserIdentifier,
            command.Id,
            message => context.AddFailure(message),
            cancellationToken);
    }
}
