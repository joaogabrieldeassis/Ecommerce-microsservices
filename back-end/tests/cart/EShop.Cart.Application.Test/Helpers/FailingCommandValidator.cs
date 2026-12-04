namespace EShop.Cart.Application.Test.Helpers;

public class FailingCommandValidator : AbstractValidator<RemoveProductCartCommand>
{
    public FailingCommandValidator(string message)
    {
        RuleFor(command => command).Must(_ => false).WithMessage(message);
    }
}
