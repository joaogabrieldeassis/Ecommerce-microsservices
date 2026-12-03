namespace EShop.Cart.Application.Test.Queries;

public class CartQuerieApplicationTests
{
    private readonly Guid _userId = Guid.NewGuid();

    private CartQuerieApplication CreateQuerie(CartContext context)
    {
        return new CartQuerieApplication(context, HttpContextAccessorFactory.Create(_userId));
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_ExistingCart_ReturnsCart()
    {
        //Arrange
        var context = await CartSeeder.WithCartAsync(_userId, CartFactory.CreateProduct());
        var querie = CreateQuerie(context);

        //Act
        var result = await querie.GetCartUserAsync(CancellationToken.None);

        //Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_NoCart_ReturnsNull()
    {
        //Arrange
        var context = TestContextFactory.CreateContext();
        var querie = CreateQuerie(context);

        //Act
        var result = await querie.GetCartUserAsync(CancellationToken.None);

        //Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_DeletedCart_ReturnsNull()
    {
        //Arrange
        var context = await CartSeeder.WithCartAsync(_userId, CartFactory.CreateProduct());
        (await CartSeeder.LoadCartAsync(context, _userId))!.Delete();
        await context.SaveChangesAsync();
        var querie = CreateQuerie(context);

        //Act
        var result = await querie.GetCartUserAsync(CancellationToken.None);

        //Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_OtherUserCart_ReturnsNull()
    {
        //Arrange
        var context = await CartSeeder.WithCartAsync(Guid.NewGuid(), CartFactory.CreateProduct());
        var querie = CreateQuerie(context);

        //Act
        var result = await querie.GetCartUserAsync(CancellationToken.None);

        //Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_ExistingCart_IncludesProducts()
    {
        //Arrange
        var context = await CartSeeder.WithCartAsync(_userId, CartFactory.CreateProduct());
        var querie = CreateQuerie(context);

        //Act
        var result = await querie.GetCartUserAsync(CancellationToken.None);

        //Assert
        Assert.Single(result!.Products);
    }

    [Fact]
    public async Task CartQuerieApplication_GetCartUserAsync_ExistingCart_ReturnsCurrentUserCart()
    {
        //Arrange
        var context = await CartSeeder.WithCartAsync(_userId, CartFactory.CreateProduct());
        var querie = CreateQuerie(context);

        //Act
        var result = await querie.GetCartUserAsync(CancellationToken.None);

        //Assert
        Assert.Equal(_userId, result!.UserId);
    }
}
