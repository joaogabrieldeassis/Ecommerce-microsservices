namespace EShop.Cart.Application.Test.Commands;

public class DecreaseQuantityProductCartCommandHandlerTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly INotifier _notifier = new Notifier();

    private DecreaseQuantityProductCartCommandHandler CreateHandler(CartContext context)
    {
        return new DecreaseQuantityProductCartCommandHandler(_notifier, context, HttpContextAccessorFactory.Create(_userId));
    }

    [Fact]
    public async Task DecreaseQuantityProductCartCommandHandler_Handle_ExistingProduct_DecrementsQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new DecreaseQuantityProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, _userId);
        Assert.Equal(0, cart!.Products.First().Quantity);
    }

    [Fact]
    public async Task DecreaseQuantityProductCartCommandHandler_Handle_TwoUnits_DecrementsToOne()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(_userId, product);
        context.ProductsCarts.First().IncreaseQuantity();
        await context.SaveChangesAsync();
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new DecreaseQuantityProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        Assert.Equal(1, context.ProductsCarts.First().Quantity);
    }

    [Fact]
    public async Task DecreaseQuantityProductCartCommandHandler_Handle_ExistingProduct_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 40m);
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new DecreaseQuantityProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, _userId);
        Assert.Equal(0m, cart!.TotalValue);
    }

    [Fact]
    public async Task DecreaseQuantityProductCartCommandHandler_Handle_ExistingProduct_ReturnsCart()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        var result = await handler.Handle(new DecreaseQuantityProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task DecreaseQuantityProductCartCommandHandler_Handle_ExistingProduct_ReturnedCartBelongsToUser()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        var result = await handler.Handle(new DecreaseQuantityProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        Assert.Equal(_userId, result.UserId);
    }

    [Fact]
    public async Task DecreaseQuantityProductCartCommandHandler_Handle_ExistingProduct_DoesNotNotify()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(_userId, product);
        var handler = CreateHandler(context);

        //Act
        await handler.Handle(new DecreaseQuantityProductCartCommand(product.Id), CancellationToken.None);

        //Assert
        Assert.False(_notifier.HasNotification());
    }
}
