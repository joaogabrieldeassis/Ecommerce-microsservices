namespace EShop.Cart.Infraestructure.Data.Test;

public class DomainJsonOptionsTests
{
    [Fact]
    public void DomainJsonOptions_CreateJsonOptions_Product_RestoresId()
    {
        //Arrange
        var product = CartFactory.CreateProduct();

        //Act
        var restored = RoundTrip(product);

        //Assert
        Assert.Equal(product.Id, restored.Id);
    }

    [Fact]
    public void DomainJsonOptions_CreateJsonOptions_Product_RestoresName()
    {
        //Arrange
        var product = CartFactory.CreateProduct(name: "Calca");

        //Act
        var restored = RoundTrip(product);

        //Assert
        Assert.Equal("Calca", restored.Name);
    }

    [Fact]
    public void DomainJsonOptions_CreateJsonOptions_Product_RestoresPrice()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 12.5m);

        //Act
        var restored = RoundTrip(product);

        //Assert
        Assert.Equal(12.5m, restored.Price);
    }

    [Fact]
    public void DomainJsonOptions_CreateJsonOptions_Product_RestoresQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 4);

        //Act
        var restored = RoundTrip(product);

        //Assert
        Assert.Equal(4, restored.Quantity);
    }

    [Fact]
    public void DomainJsonOptions_CreateJsonOptions_Product_RestoresTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 10m, quantity: 3);

        //Act
        var restored = RoundTrip(product);

        //Assert
        Assert.Equal(30m, restored.TotalValue);
    }

    [Fact]
    public void DomainJsonOptions_CreateJsonOptions_Cart_RestoresUserIdentifier()
    {
        //Arrange
        var userIdentifier = Guid.NewGuid().ToString();
        var cart = CartFactory.CreateCart(userIdentifier);

        //Act
        var restored = RoundTrip(cart);

        //Assert
        Assert.Equal(userIdentifier, restored.UserIdentifier);
    }

    [Fact]
    public void DomainJsonOptions_CreateJsonOptions_Cart_RestoresDeletedFlag()
    {
        //Arrange
        var cart = CartFactory.CreateCart(Guid.NewGuid().ToString());
        cart.Delete();

        //Act
        var restored = RoundTrip(cart);

        //Assert
        Assert.True(restored.IsDeleted);
    }

    [Fact]
    public void DomainJsonOptions_CreateJsonOptions_Cart_RestoresTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 10m, quantity: 2);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        var restored = RoundTrip(cart);

        //Assert
        Assert.Equal(20m, restored.TotalValue);
    }

    [Fact]
    public void DomainJsonOptions_CreateJsonOptions_Cart_RestoresProductQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 3);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        var restored = RoundTrip(cart);

        //Assert
        Assert.Equal(3, restored.Products.Single().Quantity);
    }

    [Fact]
    public void DomainJsonOptions_CreateJsonOptions_CamelCaseName_RestoresProductName()
    {
        //Arrange
        var id = Guid.NewGuid();
        var json = $$"""{"id":"{{id}}","name":"Calca","price":15,"quantity":2,"totalValue":30}""";

        //Act
        var product = JsonSerializer.Deserialize<Product>(json, DomainJsonOptions.CreateJsonOptions());

        //Assert
        Assert.Equal("Calca", product!.Name);
    }

    private static T RoundTrip<T>(T value)
    {
        var options = DomainJsonOptions.CreateJsonOptions();
        var json = JsonSerializer.Serialize(value, options);
        return JsonSerializer.Deserialize<T>(json, options)!;
    }
}
