namespace EShop.Cart.Infraestructure.Data.Test;

public class CartContextTests
{
    [Fact]
    public void CartContext_Constructor_CreatesInstance()
    {
        //Arrange
        using var context = TestContextFactory.CreateContext();

        //Act
        var carts = context.Carts;

        //Assert
        Assert.NotNull(carts);
    }

    [Fact]
    public void CartContext_Products_DbSetIsAvailable()
    {
        //Arrange
        using var context = TestContextFactory.CreateContext();

        //Act
        var products = context.Products;

        //Assert
        Assert.NotNull(products);
    }

    [Fact]
    public void CartContext_ProductsCarts_DbSetIsAvailable()
    {
        //Arrange
        using var context = TestContextFactory.CreateContext();

        //Act
        var productsCarts = context.ProductsCarts;

        //Assert
        Assert.NotNull(productsCarts);
    }

    [Fact]
    public async Task CartContext_CommitAsync_WithChanges_ReturnsTrue()
    {
        //Arrange
        using var context = TestContextFactory.CreateContext();
        context.Products.Add(CartFactory.CreateProduct());

        //Act
        var result = await context.CommitAsync(CancellationToken.None);

        //Assert
        Assert.True(result);
    }

    [Fact]
    public async Task CartContext_CommitAsync_WithoutChanges_ReturnsFalse()
    {
        //Arrange
        using var context = TestContextFactory.CreateContext();

        //Act
        var result = await context.CommitAsync(CancellationToken.None);

        //Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CartContext_CommitAsync_PersistsProduct()
    {
        //Arrange
        using var context = TestContextFactory.CreateContext();
        var product = CartFactory.CreateProduct();
        context.Products.Add(product);

        //Act
        await context.CommitAsync(CancellationToken.None);

        //Assert
        Assert.Equal(product.Id, context.Products.Single().Id);
    }

    [Fact]
    public async Task CartContext_CommitAsync_PersistsCart()
    {
        //Arrange
        using var context = TestContextFactory.CreateContext();
        var userId = Guid.NewGuid();
        context.Carts.Add(CartFactory.CreateCart(userId));

        //Act
        await context.CommitAsync(CancellationToken.None);

        //Assert
        Assert.Equal(userId, context.Carts.Single().UserId);
    }

    [Fact]
    public async Task CartContext_CommitAsync_PersistsProductCart()
    {
        //Arrange
        using var context = TestContextFactory.CreateContext();
        var product = CartFactory.CreateProduct();
        var cart = CartFactory.CreateCart(Guid.NewGuid());
        cart.AddProduct(CartFactory.CreateProductCart(product));
        context.Products.Add(product);
        context.Carts.Add(cart);

        //Act
        await context.CommitAsync(CancellationToken.None);

        //Assert
        Assert.Single(context.ProductsCarts);
    }
}
