namespace EShop.Cart.Application.Test.Validations;

public class RemoveProductCartCommandValidationTests
{
    private readonly string _userIdentifier = Guid.NewGuid().ToString();

    private static RemoveProductCartCommandValidation CreateValidator(ICartRepository repository)
    {
        return new RemoveProductCartCommandValidation(repository);
    }

    [Fact]
    public async Task RemoveProductCartCommandValidation_Validate_ExistingProduct_IsValid()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var validator = CreateValidator(await CartSeeder.WithCartAsync(_userIdentifier, product));

        //Act
        var result = await validator.ValidateAsync(new RemoveProductCartCommand(_userIdentifier, product.Id));

        //Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task RemoveProductCartCommandValidation_Validate_NoCart_IsInvalid()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(new RemoveProductCartCommand(_userIdentifier, Guid.NewGuid()));

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task RemoveProductCartCommandValidation_Validate_NoCart_HasExpectedMessage()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(new RemoveProductCartCommand(_userIdentifier, Guid.NewGuid()));

        //Assert
        Assert.Contains(result.Errors, e => e.ErrorMessage == "Carrinho não encontrado.");
    }

    [Fact]
    public async Task RemoveProductCartCommandValidation_Validate_ProductNotInCart_IsInvalid()
    {
        //Arrange
        var validator = CreateValidator(await CartSeeder.WithEmptyCartAsync(_userIdentifier));

        //Act
        var result = await validator.ValidateAsync(new RemoveProductCartCommand(_userIdentifier, Guid.NewGuid()));

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task RemoveProductCartCommandValidation_Validate_ProductNotInCart_HasExpectedMessage()
    {
        //Arrange
        var validator = CreateValidator(await CartSeeder.WithEmptyCartAsync(_userIdentifier));

        //Act
        var result = await validator.ValidateAsync(new RemoveProductCartCommand(_userIdentifier, Guid.NewGuid()));

        //Assert
        Assert.Contains(result.Errors, e => e.ErrorMessage == "Esse produto não se encontra no carrinho");
    }

    [Fact]
    public async Task RemoveProductCartCommandValidation_Validate_EmptyId_IsInvalid()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(new RemoveProductCartCommand(_userIdentifier, Guid.Empty));

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task RemoveProductCartCommandValidation_Validate_EmptyUserIdentifier_IsInvalid()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(new RemoveProductCartCommand(string.Empty, Guid.NewGuid()));

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task RemoveProductCartCommandValidation_Validate_EmptyId_HasExpectedMessage()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(new RemoveProductCartCommand(_userIdentifier, Guid.Empty));

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Id do produto é obrigatório.");
    }

    [Fact]
    public async Task RemoveProductCartCommandValidation_Validate_EmptyUserIdentifier_HasExpectedMessage()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(new RemoveProductCartCommand(string.Empty, Guid.NewGuid()));

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Identificador do usuário é obrigatório.");
    }
}
