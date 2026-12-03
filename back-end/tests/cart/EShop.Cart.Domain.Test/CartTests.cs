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
    public void Cart_AddOrIncreaseProduct_AddsProductToList()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid());
        var product = CartFactory.CreateProduct();

        //Act
        cart.AddOrIncreaseProduct(product);

        //Assert
        Assert.Contains(product, cart.Products);
    }

    [Fact]
    public void Cart_AddOrIncreaseProduct_UpdatesTotalValue()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid());

        //Act
        cart.AddOrIncreaseProduct(CartFactory.CreateProduct(price: 50m, quantity: 1));

        //Assert
        Assert.Equal(50m, cart.TotalValue);
    }

    [Fact]
    public void Cart_AddOrIncreaseProduct_ExistingProduct_IncrementsQuantity()
    {
        //Arrange
        var productId = Guid.NewGuid();
        var cart = new CartEntity(Guid.NewGuid());
        cart.AddOrIncreaseProduct(CartFactory.CreateProduct(productId, quantity: 1));

        //Act
        cart.AddOrIncreaseProduct(CartFactory.CreateProduct(productId, quantity: 2));

        //Assert
        Assert.Equal(3, cart.Products.Single().Quantity);
    }

    [Fact]
    public void Cart_AddOrIncreaseProduct_MultipleProducts_SumsTotalValue()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid());

        //Act
        cart.AddOrIncreaseProduct(CartFactory.CreateProduct(price: 50m));
        cart.AddOrIncreaseProduct(CartFactory.CreateProduct(price: 30m));

        //Assert
        Assert.Equal(80m, cart.TotalValue);
    }

    [Fact]
    public void Cart_RemoveOrDecreaseProduct_QuantityGreaterThanOne_DecrementsQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 3);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid(), product);

        //Act
        cart.RemoveOrDecreaseProduct(product.Id);

        //Assert
        Assert.Equal(2, product.Quantity);
    }

    [Fact]
    public void Cart_RemoveOrDecreaseProduct_QuantityGreaterThanOne_KeepsProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 2);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid(), product);

        //Act
        cart.RemoveOrDecreaseProduct(product.Id);

        //Assert
        Assert.Contains(product, cart.Products);
    }

    [Fact]
    public void Cart_RemoveOrDecreaseProduct_QuantityGreaterThanOne_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 40m, quantity: 2);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid(), product);

        //Act
        cart.RemoveOrDecreaseProduct(product.Id);

        //Assert
        Assert.Equal(40m, cart.TotalValue);
    }

    [Fact]
    public void Cart_RemoveOrDecreaseProduct_QuantityOne_RemovesProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 1);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid(), product);

        //Act
        cart.RemoveOrDecreaseProduct(product.Id);

        //Assert
        Assert.DoesNotContain(product, cart.Products);
    }

    [Fact]
    public void Cart_RemoveOrDecreaseProduct_QuantityOne_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 50m, quantity: 1);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid(), product);

        //Act
        cart.RemoveOrDecreaseProduct(product.Id);

        //Assert
        Assert.Equal(0m, cart.TotalValue);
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
