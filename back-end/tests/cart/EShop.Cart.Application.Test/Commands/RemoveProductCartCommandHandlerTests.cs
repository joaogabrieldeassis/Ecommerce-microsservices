namespace EShop.Cart.Application.Test.Commands;

public class RemoveProductCartCommandHandlerTests
{
    private readonly string _userIdentifier = Guid.NewGuid().ToString();

    private RemoveProductCartCommandHandler CreateHandler(ICartRepository repository)
    {
        return new RemoveProductCartCommandHandler(repository);
    }

    private async Task<(InMemoryCartRepository Repository, Product Target, Product Other)> SeedTwoProductsAsync()
    {
        var target = CartFactory.CreateProduct(quantity: 1);
        var other = CartFactory.CreateProduct();
        var cart = CartFactory.CreateCart(_userIdentifier);
        cart.AddOrIncreaseProduct(target);
        cart.AddOrIncreaseProduct(other);
        var repository = new InMemoryCartRepository();
        await repository.SaveAsync(cart);
        return (repository, target, other);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityOne_RemovesFromCart()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 1);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(_userIdentifier, product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Empty(cart!.Products);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityGreaterThanOne_DecrementsQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 3);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(_userIdentifier, product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(2, cart!.Products.Single().Quantity);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityGreaterThanOne_KeepsProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 2);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(_userIdentifier, product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Single(cart!.Products);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityOne_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 100m, quantity: 1);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(_userIdentifier, product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(0m, cart!.TotalValue);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityGreaterThanOne_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 50m, quantity: 3);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(_userIdentifier, product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(100m, cart!.TotalValue);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_MultipleProducts_RemovesOnlyTarget()
    {
        //Arrange
        var (repository, target, other) = await SeedTwoProductsAsync();
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(_userIdentifier, target.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(other.Id, cart!.Products.Single().Id);
    }
}
