namespace EShop.Cart.Application.Test.Commands;

public class CreateCartCommandHandlerTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly INotifier _notifier = new Notifier();

    private CreateCartCommandHandler CreateHandler(CartContext context)
    {
        return new CreateCartCommandHandler(_notifier, context, HttpContextAccessorFactory.Create(_userId));
    }

    [Fact]
    public async Task CreateCartCommandHandler_Handle_ProductNotFound_Notifies()
    {
        //Arrange
        var context = TestContextFactory.CreateContext();
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new CreateCartCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        Assert.True(_notifier.HasNotification());
    }

    [Fact]
    public async Task CreateCartCommandHandler_Handle_ProductNotFound_DoesNotCreateCart()
    {
        //Arrange
        var context = TestContextFactory.CreateContext();
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new CreateCartCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        Assert.Empty(context.Carts);
    }

    [Fact]
    public async Task CreateCartCommandHandler_Handle_ValidProduct_CreatesCart()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithProductAsync(product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new CreateCartCommand(product.Id), CancellationToken.None);

        //Assert
        Assert.NotNull(await CartSeeder.LoadCartAsync(context, _userId));
    }

    [Fact]
    public async Task CreateCartCommandHandler_Handle_ValidProduct_AddsProductToCart()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithProductAsync(product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new CreateCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, _userId);
        Assert.Contains(cart!.Products, p => p.ProductId == product.Id);
    }

    [Fact]
    public async Task CreateCartCommandHandler_Handle_ValidProduct_SetsUserId()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithProductAsync(product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new CreateCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, _userId);
        Assert.Equal(_userId, cart!.UserId);
    }

    [Fact]
    public async Task CreateCartCommandHandler_Handle_ValidProduct_CartTotalValueMatchesPrice()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 150m);
        var context = await CartSeeder.WithProductAsync(product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new CreateCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, _userId);
        Assert.Equal(150m, cart!.TotalValue);
    }

    [Fact]
    public async Task CreateCartCommandHandler_Handle_ValidProduct_DoesNotNotify()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithProductAsync(product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new CreateCartCommand(product.Id), CancellationToken.None);

        //Assert
        Assert.False(_notifier.HasNotification());
    }
}
