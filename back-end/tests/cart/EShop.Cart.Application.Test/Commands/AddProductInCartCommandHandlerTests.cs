namespace EShop.Cart.Application.Test.Commands;

public class AddProductInCartCommandHandlerTests
{
    private readonly string _userIdentifier = Guid.NewGuid().ToString();
    private readonly INotifier _notifier = new Notifier();

    private AddProductInCartCommandHandler CreateHandler(ICartRepository repository)
    {
        return new AddProductInCartCommandHandler(_notifier, repository);
    }

    private AddProductInCartCommand CreateCommand(Guid id, int quantity = 1, decimal price = 100m)
    {
        return new AddProductInCartCommand(_userIdentifier, id, "Camisa", price, quantity);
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
    public async Task AddProductInCartCommandHandler_Handle_ExistingProduct_IncrementsQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 1);
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(CreateCommand(product.Id, quantity: 2), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(3, cart!.Products.Single().Quantity);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ExistingProduct_DoesNotDuplicate()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, product);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(CreateCommand(product.Id), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Single(cart!.Products);
    }

    [Fact]
    public async Task AddProductInCartCommandHandler_Handle_ValidProduct_UpdatesCartTotalValue()
    {
        //Arrange
        var repository = await CartSeeder.WithEmptyCartAsync(_userIdentifier);
        var handler = CreateHandler(repository);

        //Act
        await handler.Handle(CreateCommand(Guid.NewGuid(), quantity: 2, price: 50m), CancellationToken.None);

        //Assert
        var cart = await CartSeeder.LoadCartAsync(repository, _userIdentifier);
        Assert.Equal(100m, cart!.TotalValue);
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
}
