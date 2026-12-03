namespace EShop.Cart.Application.Test.Helpers;

public class ProductNameValidator : AbstractValidator<Product>
{
    public ProductNameValidator()
    {
        RuleFor(p => p.Name).NotEmpty();
    }
}
