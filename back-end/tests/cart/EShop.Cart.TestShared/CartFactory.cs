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

    public static CartEntity CreateCart(Guid userId)
    {
        return new CartEntity(userId);
    }

    public static CartEntity CreateCartWithProduct(Guid userId, Product product)
    {
        var cart = CreateCart(userId);
        cart.AddOrIncreaseProduct(product);
        return cart;
    }
}
