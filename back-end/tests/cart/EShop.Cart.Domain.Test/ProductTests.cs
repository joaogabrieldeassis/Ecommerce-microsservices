namespace EShop.Cart.Domain.Test;

public class ProductTests
{
    [Fact]
    public void Product_Constructor_SetsId()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 100m, 2);

        //Assert
        Assert.Equal(id, product.Id);
    }

    [Fact]
    public void Product_Constructor_SetsName()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 100m, 2);

        //Assert
        Assert.Equal("Camisa", product.Name);
    }

    [Fact]
    public void Product_Constructor_SetsPrice()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 100m, 2);

        //Assert
        Assert.Equal(100m, product.Price);
    }

    [Fact]
    public void Product_Constructor_SetsQuantity()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 100m, 2);

        //Assert
        Assert.Equal(2, product.Quantity);
    }

    [Fact]
    public void Product_Constructor_CalculatesTotalValue()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 100m, 2);

        //Assert
        Assert.Equal(200m, product.TotalValue);
    }

    [Fact]
    public void Product_IncreaseQuantity_IncrementsQuantity()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 100m, 1);

        //Act
        product.IncreaseQuantity(3);

        //Assert
        Assert.Equal(4, product.Quantity);
    }

    [Fact]
    public void Product_IncreaseQuantity_RecalculatesTotalValue()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 100m, 1);

        //Act
        product.IncreaseQuantity();

        //Assert
        Assert.Equal(200m, product.TotalValue);
    }

    [Fact]
    public void Product_DecreaseQuantity_DecrementsQuantity()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 100m, 2);

        //Act
        product.DecreaseQuantity();

        //Assert
        Assert.Equal(1, product.Quantity);
    }

    [Fact]
    public void Product_DecreaseQuantity_RecalculatesTotalValue()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 100m, 2);

        //Act
        product.DecreaseQuantity();

        //Assert
        Assert.Equal(100m, product.TotalValue);
    }
}
