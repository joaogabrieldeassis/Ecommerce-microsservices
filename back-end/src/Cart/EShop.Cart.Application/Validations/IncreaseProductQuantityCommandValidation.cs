namespace EShop.Cart.Application.Validations;

public class IncreaseProductQuantityCommandValidation : AbstractValidator<IncreaseProductQuantityCommand>
{
    private readonly ICartRepository _cartRepository;

    public IncreaseProductQuantityCommandValidation(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
        this.RequireUserIdentifier(command => command.UserIdentifier);
        this.RequireProductId(command => command.Id);
        RuleFor(command => command).CustomAsync(ValidateProductInCartAsync);
    }

    private Task ValidateProductInCartAsync(IncreaseProductQuantityCommand command,
                                            ValidationContext<IncreaseProductQuantityCommand> context,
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
