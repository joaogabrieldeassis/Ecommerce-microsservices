namespace EShop.Cart.Application.Validations;

public class AddProductInCartCommandValidation : AbstractValidator<AddProductInCartCommand>
{
    private readonly ICartRepository _cartRepository;

    public AddProductInCartCommandValidation(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
        AddFieldRules();
        RuleFor(command => command).CustomAsync(ValidateProductNotInCartAsync);
    }

    private void AddFieldRules()
    {
        this.RequireUserIdentifier(command => command.UserIdentifier);
        this.RequireProductId(command => command.Id);

        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("Nome do produto é obrigatório.");

        RuleFor(command => command.Price)
            .GreaterThan(0)
            .WithMessage("Preço deve ser maior que zero.");
    }

    private async Task ValidateProductNotInCartAsync(AddProductInCartCommand command,
                                                     ValidationContext<AddProductInCartCommand> context,
                                                     CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByUserIdentifierAsync(command.UserIdentifier, cancellationToken);
        CartProductRules.AddDuplicateProductFailure(cart, command.Id, message => context.AddFailure(message));
    }
}
