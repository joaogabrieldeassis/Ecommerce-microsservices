namespace EShop.Cart.Application.Test.Commands;

public class RemoveProductCartCommandHandlerTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly INotifier _notifier = new Notifier();

    private RemoveProductCartCommandHandler CreateHandler(ICartRepository repository)
    {
        return new RemoveProductCartCommandHandler(_notifier, HttpContextAccessorFactory.Create(_userId), repository);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_NoCart_Notifies()
    {
        //Arrange
        var handler = CreateHandler(new InMemoryCartRepository());

        //Act
        await handler.Handle(new RemoveProductCartCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        Assert.True(_notifier.HasNotification());
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_ProductNotInCart_Notifies()
    {
        //Arrange
        var repository = await CartSeeder.WithEmptyCartAsync(_userId);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        Assert.True(_notifier.HasNotification());
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_ProductNotInCart_DoesNotRemove()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var repository = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userId);
        Assert.Single(cart!.Products);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityOne_RemovesFromCart()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 1);
        var repository = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userId);
        Assert.Empty(cart!.Products);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityGreaterThanOne_DecrementsQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 3);
        var repository = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userId);
        Assert.Equal(2, cart!.Products.Single().Quantity);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityGreaterThanOne_KeepsProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 2);
        var repository = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userId);
        Assert.Single(cart!.Products);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_QuantityOne_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 100m, quantity: 1);
        var repository = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userId);
        Assert.Equal(0m, cart!.TotalValue);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_ExistingProduct_DoesNotNotify()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var repository = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(new RemoveProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        Assert.False(_notifier.HasNotification());
    }
}
