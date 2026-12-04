namespace EShop.Cart.Application.Test.Validations;

public class AddProductInCartCommandValidationTests
{
    private readonly AddProductInCartCommandValidation _validator = new(new InMemoryCartRepository());

    private static AddProductInCartCommand CreateCommand(
        string? userIdentifier = null,
        Guid? id = null,
        string name = "Camisa",
        decimal price = 100m)
    {
        return new AddProductInCartCommand(
            userIdentifier ?? Guid.NewGuid().ToString(),
            id ?? Guid.NewGuid(),
            name,
            price);
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_ValidCommand_IsValid()
    {
        //Arrange
        var command = CreateCommand();

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_EmptyUserIdentifier_IsInvalid()
    {
        //Arrange
        var command = CreateCommand(userIdentifier: string.Empty);

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_EmptyId_IsInvalid()
    {
        //Arrange
        var command = CreateCommand(id: Guid.Empty);

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_EmptyName_IsInvalid()
    {
        //Arrange
        var command = CreateCommand(name: string.Empty);

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_ZeroPrice_IsInvalid()
    {
        //Arrange
        var command = CreateCommand(price: 0m);

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_EmptyId_HasExpectedMessage()
    {
        //Arrange
        var command = CreateCommand(id: Guid.Empty);

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.Contains(result.Errors, e => e.ErrorMessage == "Id do produto é obrigatório.");
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_NoCart_IsValid()
    {
        //Arrange
        var command = CreateCommand();

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_DifferentProductInCart_IsValid()
    {
        //Arrange
        var userIdentifier = Guid.NewGuid().ToString();
        var validator = new AddProductInCartCommandValidation(await CartSeeder.WithCartAsync(userIdentifier, CartFactory.CreateProduct()));
        var command = CreateCommand(userIdentifier);

        //Act
        var result = await validator.ValidateAsync(command);

        //Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_ProductAlreadyInCart_IsInvalid()
    {
        //Arrange
        var userIdentifier = Guid.NewGuid().ToString();
        var product = CartFactory.CreateProduct();
        var validator = new AddProductInCartCommandValidation(await CartSeeder.WithCartAsync(userIdentifier, product));
        var command = CreateCommand(userIdentifier, product.Id);

        //Act
        var result = await validator.ValidateAsync(command);

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_ProductAlreadyInCart_HasExpectedMessage()
    {
        //Arrange
        var userIdentifier = Guid.NewGuid().ToString();
        var product = CartFactory.CreateProduct();
        var validator = new AddProductInCartCommandValidation(await CartSeeder.WithCartAsync(userIdentifier, product));
        var command = CreateCommand(userIdentifier, product.Id);

        //Act
        var result = await validator.ValidateAsync(command);

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Esse produto já existe no carrinho.");
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_NegativePrice_IsInvalid()
    {
        //Arrange
        var command = CreateCommand(price: -1m);

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_NegativePrice_HasExpectedMessage()
    {
        //Arrange
        var command = CreateCommand(price: -1m);

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Preço deve ser maior que zero.");
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_ZeroPrice_HasExpectedMessage()
    {
        //Arrange
        var command = CreateCommand(price: 0m);

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Preço deve ser maior que zero.");
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_EmptyName_HasExpectedMessage()
    {
        //Arrange
        var command = CreateCommand(name: string.Empty);

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Nome do produto é obrigatório.");
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_EmptyUserIdentifier_HasExpectedMessage()
    {
        //Arrange
        var command = CreateCommand(userIdentifier: string.Empty);

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Identificador do usuário é obrigatório.");
    }

    [Fact]
    public async Task AddProductInCartCommandValidation_Validate_WhitespaceName_IsInvalid()
    {
        //Arrange
        var command = CreateCommand(name: " ");

        //Act
        var result = await _validator.ValidateAsync(command);

        //Assert
        Assert.False(result.IsValid);
    }
}
