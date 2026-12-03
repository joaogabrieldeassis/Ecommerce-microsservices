namespace EShop.Cart.Application.Test.Commands;

public class RemoveProductCartCommandHandlerTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly INotifier _notifier = new Notifier();

    private RemoveProductCartCommandHandler CreateHandler(CartContext context)
    {
        return new RemoveProductCartCommandHandler(_notifier, HttpContextAccessorFactory.Create(_userId), context);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_ProductNotInCart_Notifies()
    {
        //Arrange
        var context = await CartSeeder.WithEmptyCartAsync(_userId);
        var handler = CreateHandler(context);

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
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new RemoveProductCartCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        Assert.Single(context.ProductsCarts);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_ExistingProduct_RemovesFromCart()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new RemoveProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, _userId);
        Assert.Empty(cart!.Products);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_ExistingProduct_PersistsRemoval()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new RemoveProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        Assert.Empty(context.ProductsCarts);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_ExistingProduct_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 100m);
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new RemoveProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, _userId);
        Assert.Equal(0m, cart!.TotalValue);
    }

    [Fact]
    public async Task RemoveProductCartCommandHandler_Handle_ExistingProduct_DoesNotNotify()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new RemoveProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        Assert.False(_notifier.HasNotification());
    }
}
