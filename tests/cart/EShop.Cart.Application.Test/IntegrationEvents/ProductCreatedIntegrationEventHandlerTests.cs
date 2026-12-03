namespace EShop.Cart.Application.Test.IntegrationEvents;

public class ProductCreatedIntegrationEventHandlerTests
{
    private static ProductCreatedIntegrationEvent CreateEvent(Guid productId)
    {
        return new ProductCreatedIntegrationEvent(productId, "Camisa", 10, 100m);
    }

    [Fact]
    public async Task ProductCreatedIntegrationEventHandler_Handle_NewProduct_AddsProduct()
    {
        //Arrange
        var context = TestContextFactory.CreateContext();
        var handler = new ProductCreatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(Guid.NewGuid()));

        //Assert
        Assert.Single(context.Products);
    }

    [Fact]
    public async Task ProductCreatedIntegrationEventHandler_Handle_NewProduct_SetsProductId()
    {
        //Arrange
        var context = TestContextFactory.CreateContext();
        var productId = Guid.NewGuid();
        var handler = new ProductCreatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(productId));

        //Assert
        Assert.Equal(productId, context.Products.Single().Id);
    }

    [Fact]
    public async Task ProductCreatedIntegrationEventHandler_Handle_NewProduct_SetsName()
    {
        //Arrange
        var context = TestContextFactory.CreateContext();
        var handler = new ProductCreatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(Guid.NewGuid()));

        //Assert
        Assert.Equal("Camisa", context.Products.Single().Name);
    }

    [Fact]
    public async Task ProductCreatedIntegrationEventHandler_Handle_NewProduct_SetsPrice()
    {
        //Arrange
        var context = TestContextFactory.CreateContext();
        var handler = new ProductCreatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(Guid.NewGuid()));

        //Assert
        Assert.Equal(100m, context.Products.Single().Price);
    }

    [Fact]
    public async Task ProductCreatedIntegrationEventHandler_Handle_NewProduct_SetsQuantityInStock()
    {
        //Arrange
        var context = TestContextFactory.CreateContext();
        var handler = new ProductCreatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(Guid.NewGuid()));

        //Assert
        Assert.Equal(10, context.Products.Single().QuantityInStock);
    }

    [Fact]
    public async Task ProductCreatedIntegrationEventHandler_Handle_TwoEvents_AddsBothProducts()
    {
        //Arrange
        var context = TestContextFactory.CreateContext();
        var handler = new ProductCreatedIntegrationEventHandler(context);

        //Act
        await handler.Handle(CreateEvent(Guid.NewGuid()));
        await handler.Handle(CreateEvent(Guid.NewGuid()));

        //Assert
        Assert.Equal(2, context.Products.Count());
    }
}
