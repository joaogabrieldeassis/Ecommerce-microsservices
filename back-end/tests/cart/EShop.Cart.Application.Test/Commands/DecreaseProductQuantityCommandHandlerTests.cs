namespace EShop.Cart.Application.Test.Commands;

public class DecreaseProductQuantityCommandHandlerTests
{
    private readonly string _userIdentifier = Guid.NewGuid().ToString();

    private DecreaseProductQuantityCommandHandler CreateHandler(ICartRepository repository)
    {
        return new DecreaseProductQuantityCommandHandler(repository);
    }

    private Task HandleAsync(DecreaseProductQuantityCommandHandler handler, Guid productId)
    {
        return handler.Handle(new DecreaseProductQuantityCommand(_userIdentifier, productId), CancellationToken.None);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandHandler_Handle_QuantityGreaterThanOne_DecrementsQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 3);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(2, cart!.Products.Single().Quantity);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandHandler_Handle_QuantityGreaterThanOne_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 50m, quantity: 3);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(100m, cart!.TotalValue);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandHandler_Handle_QuantityGreaterThanOne_KeepsProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 2);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Single(cart!.Products);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandHandler_Handle_MultipleProducts_DecrementsOnlyTarget()
    {
        //Arrange
        var target = CartFactory.CreateProduct(quantity: 3);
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
    public async Task DecreaseProductQuantityCommandHandler_Handle_QuantityTwo_BecomesOne()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 2);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(1, cart!.Products.Single().Quantity);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandHandler_Handle_ExistingProduct_KeepsPrice()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 35m, quantity: 2);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, product.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(35m, cart!.Products.Single().Price);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandHandler_Handle_MultipleProducts_UpdatesTotalValue()
    {
        //Arrange
        var target = CartFactory.CreateProduct(price: 10m, quantity: 3);
        var other = CartFactory.CreateProduct(price: 5m, quantity: 1);
        var repository = await CartSeeder.WithProductsAsync(_userIdentifier, target, other);
        var handler = CreateHandler(repository);

        //Act
        await HandleAsync(handler, target.Id);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(25m, cart!.TotalValue);
    }

    [Fact]
    public async Task DecreaseProductQuantityCommandHandler_Handle_UnknownProduct_Throws()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 3);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        var act = () => HandleAsync(handler, Guid.NewGuid());

        //Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
        Assert.Equal(3, (await CartSeeder.LoadCartAsync(repository, _userIdentifier))!.Products.Single().Quantity);
    }
}
