namespace EShop.Cart.TestShared;

public static class CartFactory
{
    public static Product CreateProduct(string name = "Camisa", decimal price = 100m, int quantity = 1)
    {
        return new Product(Guid.NewGuid(), name, price, quantity);
    }

    public static Product CreateProduct(Guid id, string name = "Camisa", decimal price = 100m, int quantity = 1)
    {
        return new Product(id, name, price, quantity);
    }

    public static CartEntity CreateCart(string userIdentifier)
    {
        return new CartEntity(userIdentifier);
    }

    public static CartEntity CreateCartWithProduct(string userIdentifier, Product product)
    {
        var cart = CreateCart(userIdentifier);
        cart.AddOrIncreaseProduct(product);
        return cart;
    }
}
