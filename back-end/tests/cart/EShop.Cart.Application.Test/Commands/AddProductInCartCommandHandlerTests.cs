namespace EShop.Cart.Application.Test.Commands;

public class AddProductInCartCommandHandlerTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly INotifier _notifier = new Notifier();

    private AddProductInCartCommandHandler CreateHandler(CartContext context)
    {
        return new AddProductInCartCommandHandler(_notifier, context, HttpContextAccessorFactory.Create(_userId));
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ProductNotFound_Notifies()
    {
        //Arrange
        var context = await CartSeeder.WithEmptyCartAsync(_userId);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new AddProductInCartCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        Assert.True(_notifier.HasNotification());
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ProductNotFound_DoesNotAddProductCart()
    {
        //Arrange
        var context = await CartSeeder.WithEmptyCartAsync(_userId);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new AddProductInCartCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        Assert.Empty(context.ProductsCarts);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ProductAlreadyInCart_Notifies()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new AddProductInCartCommand(product.Id), CancellationToken.None);

        //Assert
        Assert.True(_notifier.HasNotification());
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ProductAlreadyInCart_DoesNotDuplicate()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new AddProductInCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, _userId);
        Assert.Single(cart!.Products);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ValidProduct_AddsProductToCart()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithEmptyCartAndProductAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new AddProductInCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, _userId);
        Assert.Contains(cart!.Products, p => p.ProductId == product.Id);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ValidProduct_PersistsProductCart()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithEmptyCartAndProductAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new AddProductInCartCommand(product.Id), CancellationToken.None);

        //Assert
        Assert.Single(context.ProductsCarts);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ValidProduct_UpdatesCartTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 100m);
        var context = await CartSeeder.WithEmptyCartAndProductAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new AddProductInCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, _userId);
        Assert.Equal(100m, cart!.TotalValue);
    }
}
