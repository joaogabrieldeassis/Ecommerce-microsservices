namespace EShop.Cart.Domain.Test;

public class ProductTests
{
    [Fact]
    public void Product_Constructor_SetsId()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 10, 100m);

        //Assert
        Assert.Equal(id, product.Id);
    }

    [Fact]
    public void Product_Constructor_SetsName()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 10, 100m);

        //Assert
        Assert.Equal("Camisa", product.Name);
    }

    [Fact]
    public void Product_Constructor_SetsQuantityInStock()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 10, 100m);

        //Assert
        Assert.Equal(10, product.QuantityInStock);
    }

    [Fact]
    public void Product_Constructor_SetsPrice()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 10, 100m);

        //Assert
        Assert.Equal(100m, product.Price);
    }

    [Fact]
    public void Product_UpdateDetails_UpdatesName()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 10, 100m);

        //Act
        product.UpdateDetails("Tênis", 5, 200m);

        //Assert
        Assert.Equal("Tênis", product.Name);
    }

    [Fact]
    public void Product_UpdateDetails_UpdatesQuantityInStock()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 10, 100m);

        //Act
        product.UpdateDetails("Tênis", 5, 200m);

        //Assert
        Assert.Equal(5, product.QuantityInStock);
    }

    [Fact]
    public void Product_UpdateDetails_UpdatesPrice()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 10, 100m);

        //Act
        product.UpdateDetails("Tênis", 5, 200m);

        //Assert
        Assert.Equal(200m, product.Price);
    }
}
