namespace EShop.Cart.Domain.Test;

public class ProductCartTests
{
    [Fact]
    public void ProductCart_Constructor_SetsProductId()
    {
        //Arrange
        var productId = Guid.NewGuid();

        //Act
        var productCart = new ProductCart(productId, "Camisa", 10, 100m);

        //Assert
        Assert.Equal(productId, productCart.ProductId);
    }

    [Fact]
    public void ProductCart_Constructor_SetsQuantityToOne()
    {
        //Arrange
        var productId = Guid.NewGuid();

        //Act
        var productCart = new ProductCart(productId, "Camisa", 10, 100m);

        //Assert
        Assert.Equal(1, productCart.Quantity);
    }

    [Fact]
    public void ProductCart_Constructor_SetsTotalValueEqualToPrice()
    {
        //Arrange
        var productId = Guid.NewGuid();

        //Act
        var productCart = new ProductCart(productId, "Camisa", 10, 100m);

        //Assert
        Assert.Equal(100m, productCart.TotalValue);
    }

    [Fact]
    public void ProductCart_IncreaseQuantity_IncrementsQuantity()
    {
        //Arrange
        var productCart = new ProductCart(Guid.NewGuid(), "Camisa", 10, 100m);

        //Act
        productCart.IncreaseQuantity();

        //Assert
        Assert.Equal(2, productCart.Quantity);
    }

    [Fact]
    public void ProductCart_IncreaseQuantity_RecalculatesTotalValue()
    {
        //Arrange
        var productCart = new ProductCart(Guid.NewGuid(), "Camisa", 10, 100m);

        //Act
        productCart.IncreaseQuantity();

        //Assert
        Assert.Equal(200m, productCart.TotalValue);
    }

    [Fact]
    public void ProductCart_DecreaseQuantity_DecrementsQuantity()
    {
        //Arrange
        var productCart = new ProductCart(Guid.NewGuid(), "Camisa", 10, 100m);

        //Act
        productCart.DecreaseQuantity();

        //Assert
        Assert.Equal(0, productCart.Quantity);
    }

    [Fact]
    public void ProductCart_DecreaseQuantity_RecalculatesTotalValue()
    {
        //Arrange
        var productCart = new ProductCart(Guid.NewGuid(), "Camisa", 10, 100m);

        //Act
        productCart.DecreaseQuantity();

        //Assert
        Assert.Equal(0m, productCart.TotalValue);
    }

    [Fact]
    public void ProductCart_UpdateDetails_UpdatesName()
    {
        //Arrange
        var productCart = new ProductCart(Guid.NewGuid(), "Camisa", 10, 100m);

        //Act
        productCart.UpdateDetails("Tênis", 5, 200m);

        //Assert
        Assert.Equal("Tênis", productCart.Name);
    }

    [Fact]
    public void ProductCart_UpdateDetails_UpdatesQuantityInStock()
    {
        //Arrange
        var productCart = new ProductCart(Guid.NewGuid(), "Camisa", 10, 100m);

        //Act
        productCart.UpdateDetails("Tênis", 5, 200m);

        //Assert
        Assert.Equal(5, productCart.QuantityInStock);
    }

    [Fact]
    public void ProductCart_UpdateDetails_RecalculatesTotalValue()
    {
        //Arrange
        var productCart = new ProductCart(Guid.NewGuid(), "Camisa", 10, 100m);

        //Act
        productCart.UpdateDetails("Tênis", 5, 200m);

        //Assert
        Assert.Equal(200m, productCart.TotalValue);
    }
}
