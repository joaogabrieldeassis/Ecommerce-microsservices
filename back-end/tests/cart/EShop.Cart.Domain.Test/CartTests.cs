namespace EShop.Cart.Domain.Test;

public class CartTests
{
    [Fact]
    public void Cart_Constructor_SetsUserId()
    {
        //Arrange
        var userId = Guid.NewGuid();

        //Act
        var cart = new CartEntity(userId);

        //Assert
        Assert.Equal(userId, cart.UserId);
    }

    [Fact]
    public void Cart_Constructor_IsNotDeleted()
    {
        //Arrange
        var userId = Guid.NewGuid();

        //Act
        var cart = new CartEntity(userId);

        //Assert
        Assert.False(cart.IsDeleted);
    }

    [Fact]
    public void Cart_Constructor_StartsWithEmptyProducts()
    {
        //Arrange
        var userId = Guid.NewGuid();

        //Act
        var cart = new CartEntity(userId);

        //Assert
        Assert.Empty(cart.Products);
    }

    [Fact]
    public void Cart_AddProduct_AddsProductToList()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid());
        var productCart = CartFactory.CreateProductCart(CartFactory.CreateProduct());

        //Act
        cart.AddProduct(productCart);

        //Assert
        Assert.Contains(productCart, cart.Products);
    }

    [Fact]
    public void Cart_AddProduct_UpdatesTotalValue()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid());
        var productCart = CartFactory.CreateProductCart(CartFactory.CreateProduct(price: 50m));

        //Act
        cart.AddProduct(productCart);

        //Assert
        Assert.Equal(50m, cart.TotalValue);
    }

    [Fact]
    public void Cart_AddProduct_MultipleProducts_SumsTotalValue()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid());

        //Act
        cart.AddProduct(CartFactory.CreateProductCart(CartFactory.CreateProduct(price: 50m)));
        cart.AddProduct(CartFactory.CreateProductCart(CartFactory.CreateProduct(price: 30m)));

        //Assert
        Assert.Equal(80m, cart.TotalValue);
    }

    [Fact]
    public void Cart_RemoveProduct_RemovesFromList()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid());
        var productCart = CartFactory.CreateProductCart(CartFactory.CreateProduct());
        cart.AddProduct(productCart);

        //Act
        cart.RemoveProduct(productCart);

        //Assert
        Assert.DoesNotContain(productCart, cart.Products);
    }

    [Fact]
    public void Cart_RemoveProduct_UpdatesTotalValue()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid());
        var productCart = CartFactory.CreateProductCart(CartFactory.CreateProduct(price: 50m));
        cart.AddProduct(productCart);

        //Act
        cart.RemoveProduct(productCart);

        //Assert
        Assert.Equal(0m, cart.TotalValue);
    }

    [Fact]
    public void Cart_IncreaseQuantityProduct_IncrementsProductQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var cart = new CartEntity(Guid.NewGuid());
        var productCart = CartFactory.CreateProductCart(product);
        cart.AddProduct(productCart);

        //Act
        cart.IncreaseQuantityProduct(product.Id);

        //Assert
        Assert.Equal(2, productCart.Quantity);
    }

    [Fact]
    public void Cart_IncreaseQuantityProduct_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 40m);
        var cart = new CartEntity(Guid.NewGuid());
        cart.AddProduct(CartFactory.CreateProductCart(product));

        //Act
        cart.IncreaseQuantityProduct(product.Id);

        //Assert
        Assert.Equal(80m, cart.TotalValue);
    }

    [Fact]
    public void Cart_DecreaseQuantityProduct_DecrementsProductQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct();
        var cart = new CartEntity(Guid.NewGuid());
        var productCart = CartFactory.CreateProductCart(product);
        cart.AddProduct(productCart);

        //Act
        cart.DecreaseQuantityProduct(product.Id);

        //Assert
        Assert.Equal(0, productCart.Quantity);
    }

    [Fact]
    public void Cart_Delete_SetsIsDeletedTrue()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid());

        //Act
        cart.Delete();

        //Assert
        Assert.True(cart.IsDeleted);
    }
}
