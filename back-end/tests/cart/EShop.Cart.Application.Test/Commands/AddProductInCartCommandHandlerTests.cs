namespace EShop.Cart.Application.Test.Commands;

public class AddProductInCartCommandHandlerTests
{
    private readonly string _userIdentifier = Guid.NewGuid().ToString();

    private AddProductInCartCommandHandler CreateHandler(ICartRepository repository)
    {
        return new AddProductInCartCommandHandler(repository);
    }

    private AddProductInCartCommand CreateCommand(Guid id, decimal price = 100m)
    {
        return new AddProductInCartCommand(_userIdentifier, id, "Camisa", price);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_NoCart_CreatesCart()
    {
        //Arrange
        var repository = new InMemoryCartRepository();
        var handler = CreateHandler(repository);
        var productId = Guid.NewGuid();

        //Act
        await handler.Handle(CreateCommand(productId), CancellationToken.None);

        //Assert
        Assert.NotNull(await repository.GetByUserIdentifierAsync(_userIdentifier));
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_NoCart_AddsProduct()
    {
        //Arrange
        var repository = new InMemoryCartRepository();
        var handler = CreateHandler(repository);
        var productId = Guid.NewGuid();

        //Act
        await handler.Handle(CreateCommand(productId), CancellationToken.None);

        //Assert
        var cart = await repository.GetByUserIdentifierAsync(_userIdentifier);
        Assert.Contains(cart!.Products, p => p.Id == productId);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_NewProduct_AddsToExistingCart()
    {
        //Arrange
        var repository = await CartSeeder.WithEmptyCartAsync(_userIdentifier);
        var handler = CreateHandler(repository);
        var productId = Guid.NewGuid();

        //Act
        await handler.Handle(CreateCommand(productId), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Contains(cart!.Products, p => p.Id == productId);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ValidProduct_SetsQuantityToOne()
    {
        //Arrange
        var repository = await CartSeeder.WithEmptyCartAsync(_userIdentifier);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(CreateCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(1, cart!.Products.Single().Quantity);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_SecondProduct_KeepsFirstQuantity()
    {
        //Arrange
        var first = CartFactory.CreateProduct(quantity: 2);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, first);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(CreateCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(2, cart!.Products.Single(product => product.Id == first.Id).Quantity);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ValidProduct_UpdatesCartTotalValue()
    {
        //Arrange
        var repository = await CartSeeder.WithEmptyCartAsync(_userIdentifier);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(CreateCommand(Guid.NewGuid(), price: 50m), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(50m, cart!.TotalValue);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ValidProduct_SetsUserIdentifier()
    {
        //Arrange
        var repository = new InMemoryCartRepository();
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(CreateCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        var cart = await repository.GetByUserIdentifierAsync(_userIdentifier);
        Assert.Equal(_userIdentifier, cart!.UserIdentifier);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_SecondProduct_UpdatesTotalValue()
    {
        //Arrange
        var first = CartFactory.CreateProduct(price: 20m);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, first);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(CreateCommand(Guid.NewGuid(), price: 30m), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(50m, cart!.TotalValue);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_SecondProduct_KeepsFirstPrice()
    {
        //Arrange
        var first = CartFactory.CreateProduct(price: 20m);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, first);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(CreateCommand(Guid.NewGuid(), price: 30m), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(20m, cart!.Products.Single(product => product.Id == first.Id).Price);
    }
}
