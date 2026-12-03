namespace EShop.Cart.Application.Validations;

public class RemoveProductCartCommandValidation : AbstractValidator<RemoveProductCartCommand>
{
    private readonly ICartRepository _cartRepository;

    public RemoveProductCartCommandValidation(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;

        RuleFor(command => command.UserIdentifier)
            .NotEmpty()
            .WithMessage("Identificador do usuário é obrigatório.");

        RuleFor(command => command.Id)
            .NotEmpty()
            .WithMessage("Id do produto é obrigatório.");

        RuleFor(command => command).CustomAsync(ValidateProductInCartAsync);
    }

    private async Task ValidateProductInCartAsync(RemoveProductCartCommand command,
                                                  ValidationContext<RemoveProductCartCommand> context,
                                                  CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByUserIdentifierAsync(command.UserIdentifier, cancellationToken);
        AddCartFailures(cart, command.Id, context);
    }

    private static void AddCartFailures(Domain.AggregatesModel.CartAggregate.Cart? cart,
                                        Guid productId,
                                        ValidationContext<RemoveProductCartCommand> context)
    {
        if (cart is null)
        {
            context.AddFailure("Carrinho não encontrado.");
            return;
        }

        if (cart.Products.All(product => product.Id != productId))
            context.AddFailure("Esse produto não se encontra no carrinho");
    }
}
