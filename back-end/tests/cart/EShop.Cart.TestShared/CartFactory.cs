namespace EShop.Cart.TestShared;

public static class CartFactory
{
    public static Product CreateProduct(string name = "Camisa", decimal price = 100m, int quantity = 1)
    {
        return CreateProduct(Guid.NewGuid(), name, price, quantity);
    }

    public static Product CreateProduct(Guid id, string name = "Camisa", decimal price = 100m, int quantity = 1)
    {
        var product = new Product(id, name, price);
        ApplyQuantity(product, quantity);
        return product;
    }

    private static void ApplyQuantity(Product product, int quantity)
    {
        for (var current = 1; current < quantity; current++)
            product.IncreaseQuantity();
    }

    public static CartEntity CreateCart(string userIdentifier)
    {
        return new CartEntity(userIdentifier);
    }

    public static CartEntity CreateCartWithProduct(string userIdentifier, Product product)
    {
        var cart = CreateCart(userIdentifier);
        cart.AddProduct(product);
        return cart;
    }
}
