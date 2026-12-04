namespace EShop.Cart.Application.Test.Validations;

public class DecreaseProductQuantityCommandValidationTests
{
    private readonly string _userIdentifier = Guid.NewGuid().ToString();

    private static DecreaseProductQuantityCommandValidation CreateValidator(ICartRepository repository)
    {
        return new DecreaseProductQuantityCommandValidation(repository);
    }

    private DecreaseProductQuantityCommand CreateCommand(Guid productId)
    {
        return new DecreaseProductQuantityCommand(_userIdentifier, productId);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandValidation_Validate_QuantityGreaterThanOne_IsValid()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 2);
        var validator = CreateValidator(await CartSeeder.WithCartAsync(_userIdentifier, product));

        //Act
        var result = await validator.ValidateAsync(CreateCommand(product.Id));

        //Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandValidation_Validate_QuantityOne_IsInvalid()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 1);
        var validator = CreateValidator(await CartSeeder.WithCartAsync(_userIdentifier, product));

        //Act
        var result = await validator.ValidateAsync(CreateCommand(product.Id));

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandValidation_Validate_QuantityOne_HasExpectedMessage()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 1);
        var validator = CreateValidator(await CartSeeder.WithCartAsync(_userIdentifier, product));

        //Act
        var result = await validator.ValidateAsync(CreateCommand(product.Id));

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "A quantidade mínima do produto é 1.");
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandValidation_Validate_NoCart_IsInvalid()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(CreateCommand(Guid.NewGuid()));

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandValidation_Validate_ProductNotInCart_IsInvalid()
    {
        //Arrange
        var validator = CreateValidator(await CartSeeder.WithEmptyCartAsync(_userIdentifier));

        //Act
        var result = await validator.ValidateAsync(CreateCommand(Guid.NewGuid()));

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandValidation_Validate_ProductNotInCart_HasExpectedMessage()
    {
        //Arrange
        var validator = CreateValidator(await CartSeeder.WithEmptyCartAsync(_userIdentifier));

        //Act
        var result = await validator.ValidateAsync(CreateCommand(Guid.NewGuid()));

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Esse produto não se encontra no carrinho");
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandValidation_Validate_EmptyUserIdentifier_IsInvalid()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(new DecreaseProductQuantityCommand(string.Empty, Guid.NewGuid()));

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandValidation_Validate_EmptyId_IsInvalid()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(new DecreaseProductQuantityCommand(_userIdentifier, Guid.Empty));

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandValidation_Validate_EmptyId_HasExpectedMessage()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(new DecreaseProductQuantityCommand(_userIdentifier, Guid.Empty));

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Id do produto é obrigatório.");
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandValidation_Validate_NoCart_HasExpectedMessage()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(CreateCommand(Guid.NewGuid()));

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Carrinho não encontrado.");
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandValidation_Validate_EmptyUserIdentifier_HasExpectedMessage()
    {
        //Arrange
        var validator = CreateValidator(new InMemoryCartRepository());

        //Act
        var result = await validator.ValidateAsync(new DecreaseProductQuantityCommand(string.Empty, Guid.NewGuid()));

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Identificador do usuário é obrigatório.");
    }
}
