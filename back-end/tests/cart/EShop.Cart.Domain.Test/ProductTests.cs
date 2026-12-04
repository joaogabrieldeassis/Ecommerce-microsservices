namespace EShop.Cart.Domain.Test;

public class ProductTests
{
    [Fact]
    public void Product_Constructor_SetsId()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 100m);

        //Assert
        Assert.Equal(id, product.Id);
    }

    [Fact]
    public void Product_Constructor_SetsName()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 100m);

        //Assert
        Assert.Equal("Camisa", product.Name);
    }

    [Fact]
    public void Product_Constructor_SetsPrice()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 100m);

        //Assert
        Assert.Equal(100m, product.Price);
    }

    [Fact]
    public void Product_Constructor_SetsQuantity()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 100m);

        //Assert
        Assert.Equal(1, product.Quantity);
    }

    [Fact]
    public void Product_Constructor_CalculatesTotalValue()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 100m);

        //Assert
        Assert.Equal(100m, product.TotalValue);
    }

    [Fact]
    public void Product_IncreaseQuantity_IncrementsQuantity()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 100m);

        //Act
        product.IncreaseQuantity(3);

        //Assert
        Assert.Equal(4, product.Quantity);
    }

    [Fact]
    public void Product_IncreaseQuantity_RecalculatesTotalValue()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 100m);

        //Act
        product.IncreaseQuantity();

        //Assert
        Assert.Equal(200m, product.TotalValue);
    }

    [Fact]
    public void Product_DecreaseQuantity_DecrementsQuantity()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 100m);
        product.IncreaseQuantity();

        //Act
        product.DecreaseQuantity();

        //Assert
        Assert.Equal(1, product.Quantity);
    }

    [Fact]
    public void Product_DecreaseQuantity_RecalculatesTotalValue()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 100m);
        product.IncreaseQuantity();

        //Act
        product.DecreaseQuantity();

        //Assert
        Assert.Equal(100m, product.TotalValue);
    }

    [Fact]
    public void Product_Constructor_ZeroPrice_SetsTotalValueToZero()
    {
        //Arrange
        var id = Guid.NewGuid();

        //Act
        var product = new Product(id, "Camisa", 0m);

        //Assert
        Assert.Equal(0m, product.TotalValue);
    }

    [Fact]
    public void Product_IncreaseQuantity_DefaultAmount_IncrementsByOne()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 100m);

        //Act
        product.IncreaseQuantity();

        //Assert
        Assert.Equal(2, product.Quantity);
    }

    [Fact]
    public void Product_IncreaseQuantity_CustomAmount_RecalculatesTotalValue()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 10m);

        //Act
        product.IncreaseQuantity(4);

        //Assert
        Assert.Equal(50m, product.TotalValue);
    }

    [Fact]
    public void Product_IncreaseQuantity_KeepsName()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 100m);

        //Act
        product.IncreaseQuantity();

        //Assert
        Assert.Equal("Camisa", product.Name);
    }

    [Fact]
    public void Product_IncreaseQuantity_KeepsPrice()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 35m);

        //Act
        product.IncreaseQuantity(2);

        //Assert
        Assert.Equal(35m, product.Price);
    }

    [Fact]
    public void Product_IncreaseQuantity_KeepsId()
    {
        //Arrange
        var id = Guid.NewGuid();
        var product = new Product(id, "Camisa", 100m);

        //Act
        product.IncreaseQuantity();

        //Assert
        Assert.Equal(id, product.Id);
    }

    [Fact]
    public void Product_DecreaseQuantity_CustomAmount_DecrementsQuantity()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 10m);
        product.IncreaseQuantity(4);

        //Act
        product.DecreaseQuantity(2);

        //Assert
        Assert.Equal(3, product.Quantity);
    }

    [Fact]
    public void Product_DecreaseQuantity_CustomAmount_RecalculatesTotalValue()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 10m);
        product.IncreaseQuantity(4);

        //Act
        product.DecreaseQuantity(2);

        //Assert
        Assert.Equal(30m, product.TotalValue);
    }

    [Fact]
    public void Product_DecreaseQuantity_KeepsName()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 100m);
        product.IncreaseQuantity();

        //Act
        product.DecreaseQuantity();

        //Assert
        Assert.Equal("Camisa", product.Name);
    }

    [Fact]
    public void Product_DecreaseQuantity_KeepsPrice()
    {
        //Arrange
        var product = new Product(Guid.NewGuid(), "Camisa", 35m);
        product.IncreaseQuantity();

        //Act
        product.DecreaseQuantity();

        //Assert
        Assert.Equal(35m, product.Price);
    }

    [Fact]
    public void Product_DecreaseQuantity_KeepsId()
    {
        //Arrange
        var id = Guid.NewGuid();
        var product = new Product(id, "Camisa", 100m);
        product.IncreaseQuantity();

        //Act
        product.DecreaseQuantity();

        //Assert
        Assert.Equal(id, product.Id);
    }
}
