namespace EShop.Cart.Application.Test.Commands;

public class RemoveProductCartCommandHandlerTests
{
    private readonly string _userIdentifier = Guid.NewGuid().ToString();

    private RemoveProductCartCommandHandler CreateHandler(ICartRepository repository)
    {
        return new RemoveProductCartCommandHandler(repository);
    }

    private Task HandleAsync(RemoveProductCartCommandHandler handler, Guid productId)
    {
        return handler.Handle(new RemoveProductCartCommand(_userIdentifier, productId), CancellationToken.None);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityOne_RemovesFromCart()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 1);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Empty(cart!.Products);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityGreaterThanOne_RemovesProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 3);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Empty(cart!.Products);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityOne_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 100m, quantity: 1);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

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
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(0m, cart!.TotalValue);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_MultipleProducts_RemovesOnlyTarget()
    {
        //Arrange
        var target = CartFactory.CreateProduct(quantity: 3);
        var other = CartFactory.CreateProduct();
        var repository = await CartSeeder.WithProductsAsync(_userIdentifier, target, other);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, target.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(other.Id, cart!.Products.Single().Id);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_MultipleProducts_UpdatesTotalValue()
    {
        //Arrange
        var target = CartFactory.CreateProduct(price: 20m, quantity: 3);
        var other = CartFactory.CreateProduct(price: 15m, quantity: 2);
        var repository = await CartSeeder.WithProductsAsync(_userIdentifier, target, other);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, target.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(30m, cart!.TotalValue);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_UnknownProduct_Throws()
    {
        //Arrange
        var repository = await CartSeeder.WithEmptyCartAsync(_userIdentifier);
        var handler = CreateHandler(repository);

        //Act
        var act = () => HandleAsync(handler, Guid.NewGuid());

        //Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_UnknownProduct_KeepsExistingProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        var act = () => HandleAsync(handler, Guid.NewGuid());

        //Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
        Assert.Contains(product, (await CartSeeder.LoadCartAsync(repository, _userIdentifier))!.Products);
    }
}
