namespace EShop.Cart.Application.Test.IntegrationEvents;

public class ProductUpdatedIntegrationEventHandlerTests
{
    private static ProductUpdatedIntegrationEvent CreateEvent(Guid productId)
    {
        return new ProductUpdatedIntegrationEvent(productId, "Tênis", 5, 250m);
    }

    [Fact]
    public async Task ProductUpdatedIntegrationEventHandler_Handle_ExistingProduct_UpdatesName()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithProductAsync(product);
        var handler = new ProductUpdatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(product.Id));

        //Assert
        Assert.Equal("Tênis", context.Products.Single().Name);
    }

    [Fact]
    public async Task ProductUpdatedIntegrationEventHandler_Handle_ExistingProduct_UpdatesPrice()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithProductAsync(product);
        var handler = new ProductUpdatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(product.Id));

        //Assert
        Assert.Equal(250m, context.Products.Single().Price);
    }

    [Fact]
    public async Task ProductUpdatedIntegrationEventHandler_Handle_ExistingProduct_UpdatesQuantityInStock()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithProductAsync(product);
        var handler = new ProductUpdatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(product.Id));

        //Assert
        Assert.Equal(5, context.Products.Single().QuantityInStock);
    }

    [Fact]
    public async Task ProductUpdatedIntegrationEventHandler_Handle_ProductInCart_UpdatesProductCartName()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var userId = Guid.NewGuid();
        var context = await CartSeeder.WithCartAsync(userId, product);
        var handler = new ProductUpdatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(product.Id));

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, userId);
        Assert.Equal("Tênis", cart!.Products.Single().Name);
    }

    [Fact]
    public async Task ProductUpdatedIntegrationEventHandler_Handle_ProductInCart_RecalculatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 100m);
        var userId = Guid.NewGuid();
        var context = await CartSeeder.WithCartAsync(userId, product);
        var handler = new ProductUpdatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(product.Id));

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, userId);
        Assert.Equal(250m, cart!.Products.Single().TotalValue);
    }

    [Fact]
    public async Task ProductUpdatedIntegrationEventHandler_Handle_MultipleCarts_UpdatesAll()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(Guid.NewGuid(), product);
        await CartSeeder.AddCartWithProductAsync(context, Guid.NewGuid(), product);
        var handler = new ProductUpdatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(product.Id));

        //Assert
        Assert.All(context.ProductsCarts, p => Assert.Equal("Tênis", p.Name));
    }
}
