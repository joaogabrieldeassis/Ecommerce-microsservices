namespace EShop.Cart.Domain.Test;

public class CartTests
{
    [Fact]
    public void Cart_Constructor_SetsUserIdentifier()
    {
        //Arrange
        var userIdentifier = Guid.NewGuid().ToString();

        //Act
        var cart = new CartEntity(userIdentifier);

        //Assert
        Assert.Equal(userIdentifier, cart.UserIdentifier);
    }

    [Fact]
    public void Cart_Constructor_IsNotDeleted()
    {
        //Arrange
        var userIdentifier = Guid.NewGuid().ToString();

        //Act
        var cart = new CartEntity(userIdentifier);

        //Assert
        Assert.False(cart.IsDeleted);
    }

    [Fact]
    public void Cart_Constructor_StartsWithEmptyProducts()
    {
        //Arrange
        var userIdentifier = Guid.NewGuid().ToString();

        //Act
        var cart = new CartEntity(userIdentifier);

        //Assert
        Assert.Empty(cart.Products);
    }

    [Fact]
    public void Cart_AddProduct_AddsProductToList()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid().ToString());
        var product = CartFactory.CreateProduct();

        //Act
        cart.AddProduct(product);

        //Assert
        Assert.Contains(product, cart.Products);
    }

    [Fact]
    public void Cart_AddProduct_UpdatesTotalValue()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid().ToString());

        //Act
        cart.AddProduct(CartFactory.CreateProduct(price: 50m, quantity: 1));

        //Assert
        Assert.Equal(50m, cart.TotalValue);
    }

    [Fact]
    public void Cart_AddProduct_KeepsRequestedQuantity()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid().ToString());

        //Act
        cart.AddProduct(CartFactory.CreateProduct(quantity: 4));

        //Assert
        Assert.Equal(4, cart.Products.Single().Quantity);
    }

    [Fact]
    public void Cart_AddProduct_CalculatesTotalFromQuantity()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid().ToString());

        //Act
        cart.AddProduct(CartFactory.CreateProduct(price: 10m, quantity: 3));

        //Assert
        Assert.Equal(30m, cart.TotalValue);
    }

    [Fact]
    public void Cart_AddProduct_MultipleProducts_SumsTotalValue()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid().ToString());

        //Act
        cart.AddProduct(CartFactory.CreateProduct(price: 50m));
        cart.AddProduct(CartFactory.CreateProduct(price: 30m));

        //Assert
        Assert.Equal(80m, cart.TotalValue);
    }

    [Fact]
    public void Cart_AddProduct_SecondProduct_KeepsFirstQuantity()
    {
        //Arrange
        var first = CartFactory.CreateProduct(quantity: 2);
        var cart = new CartEntity(Guid.NewGuid().ToString());
        cart.AddProduct(first);

        //Act
        cart.AddProduct(CartFactory.CreateProduct(quantity: 5));

        //Assert
        Assert.Equal(2, first.Quantity);
    }

    [Fact]
    public void Cart_RemoveProduct_QuantityOne_RemovesProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 1);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.RemoveProduct(product.Id);

        //Assert
        Assert.DoesNotContain(product, cart.Products);
    }

    [Fact]
    public void Cart_RemoveProduct_QuantityGreaterThanOne_RemovesProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 5);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.RemoveProduct(product.Id);

        //Assert
        Assert.Empty(cart.Products);
    }

    [Fact]
    public void Cart_RemoveProduct_QuantityOne_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 50m, quantity: 1);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.RemoveProduct(product.Id);

        //Assert
        Assert.Equal(0m, cart.TotalValue);
    }

    [Fact]
    public void Cart_RemoveProduct_QuantityGreaterThanOne_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 40m, quantity: 4);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.RemoveProduct(product.Id);

        //Assert
        Assert.Equal(0m, cart.TotalValue);
    }

    [Fact]
    public void Cart_RemoveProduct_MultipleProducts_RemovesOnlyTarget()
    {
        //Arrange
        var target = CartFactory.CreateProduct(quantity: 3);
        var other = CartFactory.CreateProduct();
        var cart = CreateCart(target, other);

        //Act
        cart.RemoveProduct(target.Id);

        //Assert
        Assert.Equal(other.Id, cart.Products.Single().Id);
    }

    [Fact]
    public void Cart_RemoveProduct_MultipleProducts_UpdatesTotalValue()
    {
        //Arrange
        var target = CartFactory.CreateProduct(price: 40m, quantity: 2);
        var other = CartFactory.CreateProduct(price: 10m, quantity: 1);
        var cart = CreateCart(target, other);

        //Act
        cart.RemoveProduct(target.Id);

        //Assert
        Assert.Equal(10m, cart.TotalValue);
    }

    [Fact]
    public void Cart_IncreaseProductQuantity_IncrementsQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 1);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.IncreaseProductQuantity(product.Id);

        //Assert
        Assert.Equal(2, product.Quantity);
    }

    [Fact]
    public void Cart_IncreaseProductQuantity_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 50m, quantity: 1);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.IncreaseProductQuantity(product.Id);

        //Assert
        Assert.Equal(100m, cart.TotalValue);
    }

    [Fact]
    public void Cart_IncreaseProductQuantity_UpdatesProductTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 20m, quantity: 2);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.IncreaseProductQuantity(product.Id);

        //Assert
        Assert.Equal(60m, product.TotalValue);
    }

    [Fact]
    public void Cart_IncreaseProductQuantity_KeepsSingleProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 1);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.IncreaseProductQuantity(product.Id);

        //Assert
        Assert.Single(cart.Products);
    }

    [Fact]
    public void Cart_IncreaseProductQuantity_DoesNotChangeOtherProductQuantity()
    {
        //Arrange
        var target = CartFactory.CreateProduct(quantity: 1);
        var other = CartFactory.CreateProduct(quantity: 4);
        var cart = CreateCart(target, other);

        //Act
        cart.IncreaseProductQuantity(target.Id);

        //Assert
        Assert.Equal(4, other.Quantity);
    }

    [Fact]
    public void Cart_IncreaseProductQuantity_KeepsPrice()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 35m, quantity: 1);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.IncreaseProductQuantity(product.Id);

        //Assert
        Assert.Equal(35m, product.Price);
    }

    [Fact]
    public void Cart_DecreaseProductQuantity_DecrementsQuantity()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 3);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.DecreaseProductQuantity(product.Id);

        //Assert
        Assert.Equal(2, product.Quantity);
    }

    [Fact]
    public void Cart_DecreaseProductQuantity_UpdatesTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 50m, quantity: 3);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.DecreaseProductQuantity(product.Id);

        //Assert
        Assert.Equal(100m, cart.TotalValue);
    }

    [Fact]
    public void Cart_DecreaseProductQuantity_UpdatesProductTotalValue()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 20m, quantity: 2);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.DecreaseProductQuantity(product.Id);

        //Assert
        Assert.Equal(20m, product.TotalValue);
    }

    [Fact]
    public void Cart_DecreaseProductQuantity_KeepsProduct()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 2);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.DecreaseProductQuantity(product.Id);

        //Assert
        Assert.Contains(product, cart.Products);
    }

    [Fact]
    public void Cart_DecreaseProductQuantity_DoesNotChangeOtherProductQuantity()
    {
        //Arrange
        var target = CartFactory.CreateProduct(quantity: 3);
        var other = CartFactory.CreateProduct(quantity: 4);
        var cart = CreateCart(target, other);

        //Act
        cart.DecreaseProductQuantity(target.Id);

        //Assert
        Assert.Equal(4, other.Quantity);
    }

    [Fact]
    public void Cart_DecreaseProductQuantity_QuantityTwo_BecomesOne()
    {
        //Arrange
        var product = CartFactory.CreateProduct(quantity: 2);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);

        //Act
        cart.DecreaseProductQuantity(product.Id);

        //Assert
        Assert.Equal(1, product.Quantity);
    }

    [Fact]
    public void Cart_Delete_SetsIsDeletedTrue()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid().ToString());

        //Act
        cart.Delete();

        //Assert
        Assert.True(cart.IsDeleted);
    }

    private static CartEntity CreateCart(Product first, Product second)
    {
        var cart = new CartEntity(Guid.NewGuid().ToString());
        cart.AddProduct(first);
        cart.AddProduct(second);
        return cart;
    }
}
