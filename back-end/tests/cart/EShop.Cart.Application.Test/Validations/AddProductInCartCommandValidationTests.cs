namespace EShop.Cart.Application.Test.Validations;

public class AddProductInCartCommandValidationTests
{
    private readonly AddProductInCartCommandValidation _validator = new();

    private static AddProductInCartCommand CreateCommand(
        string? userIdentifier = null,
        Guid? id = null,
        string name = "Camisa",
        decimal price = 100m,
        int quantity = 1)
    {
        return new AddProductInCartCommand(
            userIdentifier ?? Guid.NewGuid().ToString(),
            id ?? Guid.NewGuid(),
            name,
            price,
            quantity);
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
    public async Task AddProductInCartCommandValidation_Validate_NegativeQuantity_IsInvalid()
    {
        //Arrange
        var command = CreateCommand(quantity: -1);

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
}
