namespace EShop.Cart.Application.Test.Queries;

public class CartQuerieApplicationTests
{
    private readonly string _userIdentifier = Guid.NewGuid().ToString();

    private static CartQuerieApplication CreateQuerie(ICartRepository repository)
    {
        return new CartQuerieApplication(repository);
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_ExistingCart_ReturnsCart()
    {
        //Arrange
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, CartFactory.CreateProduct());
        var querie = CreateQuerie(repository);

        //Act
        var result = await querie.GetCartUserAsync(_userIdentifier, CancellationToken.None);

        //Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_NoCart_ReturnsNull()
    {
        //Arrange
        var querie = CreateQuerie(new InMemoryCartRepository());

        //Act
        var result = await querie.GetCartUserAsync(_userIdentifier, CancellationToken.None);

        //Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_DeletedCart_ReturnsNull()
    {
        //Arrange
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, CartFactory.CreateProduct());
        var cart = (await CartSeeder.LoadCartAsync(repository, _userIdentifier))!;
        cart.Delete();
        await repository.SaveAsync(cart);
        var querie = CreateQuerie(repository);

        //Act
        var result = await querie.GetCartUserAsync(_userIdentifier, CancellationToken.None);

        //Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_OtherUserCart_ReturnsNull()
    {
        //Arrange
        var repository = await CartSeeder.WithCartAsync(Guid.NewGuid().ToString(), CartFactory.CreateProduct());
        var querie = CreateQuerie(repository);

        //Act
        var result = await querie.GetCartUserAsync(_userIdentifier, CancellationToken.None);

        //Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_ExistingCart_IncludesProducts()
    {
        //Arrange
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, CartFactory.CreateProduct());
        var querie = CreateQuerie(repository);

        //Act
        var result = await querie.GetCartUserAsync(_userIdentifier, CancellationToken.None);

        //Assert
        Assert.Single(result!.Products);
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_ExistingCart_ReturnsCurrentUserCart()
    {
        //Arrange
        var repository = await CartSeeder.WithCartAsync(_userIdentifier, CartFactory.CreateProduct());
        var querie = CreateQuerie(repository);

        //Act
        var result = await querie.GetCartUserAsync(_userIdentifier, CancellationToken.None);

        //Assert
        Assert.Equal(_userIdentifier, result!.UserIdentifier);
    }
}
