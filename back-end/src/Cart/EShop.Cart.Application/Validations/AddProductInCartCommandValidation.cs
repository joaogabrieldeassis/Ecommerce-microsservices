namespace EShop.Cart.Application.Validations;

public class AddProductInCartCommandValidation : AbstractValidator<AddProductInCartCommand>
{
    public AddProductInCartCommandValidation()
    {
        RuleFor(command => command.UserIdentifier)
            .NotEmpty()
            .WithMessage("Identificador do usuário é obrigatório.");

        RuleFor(command => command.Id)
            .NotEmpty()
            .WithMessage("Id do produto é obrigatório.");

        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("Nome do produto é obrigatório.");

        RuleFor(command => command.Price)
            .GreaterThan(0)
            .WithMessage("Preço deve ser maior que zero.");

        RuleFor(command => command.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantidade deve ser maior que zero.");
    }
}
