namespace EShop.Cart.Application.Validations;

internal static class CartCommandRuleExtensions
{
    public static void RequireUserIdentifier<T>(this AbstractValidator<T> validator,
                                                Expression<Func<T, string>> userIdentifier)
    {
        validator.RuleFor(userIdentifier)
            .NotEmpty()
            .WithMessage("Identificador do usuário é obrigatório.");
    }

    public static void RequireProductId<T>(this AbstractValidator<T> validator,
                                           Expression<Func<T, Guid>> productId)
    {
        validator.RuleFor(productId)
            .NotEmpty()
            .WithMessage("Id do produto é obrigatório.");
    }
}
