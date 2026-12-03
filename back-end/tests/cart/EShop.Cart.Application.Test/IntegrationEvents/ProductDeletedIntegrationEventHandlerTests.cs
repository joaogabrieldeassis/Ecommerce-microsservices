namespace EShop.Cart.Application.Test.IntegrationEvents;

public class ProductDeletedIntegrationEventHandlerTests
{
    [Fact]
    public async Task ProductDeletedIntegrationEventHandler_Handle_ExistingProduct_RemovesProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithCartAsync(Guid.NewGuid(), product);
        var handler = new ProductDeletedIntegrationEventHandler(context);

        //Act
        await handler.Handle(new ProductDeletedIntegrationEvent(product.Id));

        //Assert
        Assert.Empty(context.Products);
    }

    [Fact]
    public async Task ProductDeletedIntegrationEventHandler_Handle_ProductInCart_RemovesFromCart()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var userId = Guid.NewGuid();
        var context = await CartSeeder.WithCartAsync(userId, product);
        var handler = new ProductDeletedIntegrationEventHandler(context);

        //Act
        await handler.Handle(new ProductDeletedIntegrationEvent(product.Id));

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, userId);
        Assert.Empty(cart!.Products);
    }

    [Fact]
    public async Task ProductDeletedIntegrationEventHandler_Handle_ProductInCart_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 100m);
        var userId = Guid.NewGuid();
        var context = await CartSeeder.WithCartAsync(userId, product);
        var handler = new ProductDeletedIntegrationEventHandler(context);

        //Act
        await handler.Handle(new ProductDeletedIntegrationEvent(product.Id));

        //Assert
        var cart = await CartSeeder.LoadCartAsync(context, userId);
        Assert.Equal(0m, cart!.TotalValue);
    }

    [Fact]
    public async Task ProductDeletedIntegrationEventHandler_Handle_MultipleCarts_RemovesFromAll()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var firstUser = Guid.NewGuid();
        var secondUser = Guid.NewGuid();
        var context = await CartSeeder.WithCartAsync(firstUser, product);
        await CartSeeder.AddCartWithProductAsync(context, secondUser, product);
        var handler = new ProductDeletedIntegrationEventHandler(context);

        //Act
        await handler.Handle(new ProductDeletedIntegrationEvent(product.Id));

        //Assert
        Assert.Empty((await CartSeeder.LoadCartAsync(context, firstUser))!.Products);
        Assert.Empty((await CartSeeder.LoadCartAsync(context, secondUser))!.Products);
    }

    [Fact]
    public async Task ProductDeletedIntegrationEventHandler_Handle_ProductNotInAnyCart_RemovesProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var context = await CartSeeder.WithProductAsync(product);
        var handler = new ProductDeletedIntegrationEventHandler(context);

        //Act
        await handler.Handle(new ProductDeletedIntegrationEvent(product.Id));

        //Assert
        Assert.Empty(context.Products);
    }

    [Fact]
    public async Task ProductDeletedIntegrationEventHandler_Handle_OtherProductInCart_KeepsOtherProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var other = CartFactory.CreateProduct("Tênis");
        var otherUser = Guid.NewGuid();
        var context = await CartSeeder.WithCartAsync(Guid.NewGuid(), product);
        await CartSeeder.AddCartWithProductAsync(context, otherUser, other);
        var handler = new ProductDeletedIntegrationEventHandler(context);

        //Act
        await handler.Handle(new ProductDeletedIntegrationEvent(product.Id));

        //Assert
        Assert.Single((await CartSeeder.LoadCartAsync(context, otherUser))!.Products);
    }
}
