namespace EShop.Cart.Application.Test.Commands;

public class IncreaseProductQuantityCommandHandlerTests
{
    private readonly string _userIdentifier = Guid.NewGuid().ToString();

    private IncreaseProductQuantityCommandHandler CreateHandler(ICartRepository repository)
    {
        return new IncreaseProductQuantityCommandHandler(repository);
    }

    private Task HandleAsync(IncreaseProductQuantityCommandHandler handler, Guid productId)
    {
        return handler.Handle(new IncreaseProductQuantityCommand(_userIdentifier, productId), CancellationToken.None);
    }

    [Fact]
    public async Task IncreaseProductQuantityCommandHandler_Handle_ExistingProduct_IncrementsQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 1);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(2, cart!.Products.Single().Quantity);
    }

    [Fact]
    public async Task IncreaseProductQuantityCommandHandler_Handle_ExistingProduct_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 50m, quantity: 1);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(100m, cart!.TotalValue);
    }

    [Fact]
    public async Task IncreaseProductQuantityCommandHandler_Handle_ExistingProduct_KeepsSingleProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Single(cart!.Products);
    }

    [Fact]
    public async Task IncreaseProductQuantityCommandHandler_Handle_MultipleProducts_IncrementsOnlyTarget()
    {
        //Arrange
        var target = CartFactory.CreateProduct(quantity: 1);
        var other = CartFactory.CreateProduct(quantity: 4);
        var repository = await CartSeeder.WithProductsAsync(_userIdentifier, target, other);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, target.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(4, cart!.Products.Single(product => product.Id == other.Id).Quantity);
    }

    [Fact]
    public async Task IncreaseProductQuantityCommandHandler_Handle_ExistingProduct_KeepsPrice()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 35m, quantity: 1);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(35m, cart!.Products.Single().Price);
    }

    [Fact]
    public async Task IncreaseProductQuantityCommandHandler_Handle_QuantityThree_BecomesFour()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 3);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(4, cart!.Products.Single().Quantity);
    }

    [Fact]
    public async Task IncreaseProductQuantityCommandHandler_Handle_MultipleProducts_UpdatesTotalValue()
    {
        //Arrange
        var target = CartFactory.CreateProduct(price: 10m, quantity: 1);
        var other = CartFactory.CreateProduct(price: 5m, quantity: 2);
        var repository = await CartSeeder.WithProductsAsync(_userIdentifier, target, other);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, target.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(30m, cart!.TotalValue);
    }

    [Fact]
    public async Task IncreaseProductQuantityCommandHandler_Handle_UnknownProduct_Throws()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 2);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        var act = () => HandleAsync(handler, Guid.NewGuid());

        //Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
        Assert.Equal(2, (await CartSeeder.LoadCartAsync(repository, _userIdentifier))!.Products.Single().Quantity);
    }
}
