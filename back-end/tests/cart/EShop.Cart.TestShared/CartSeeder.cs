namespace EShop.Cart.TestShared;

public static class CartSeeder
{
    public static Task<InMemoryCartRepository> WithCartAsync(string userIdentifier, Product product)
    {
        return WithProductsAsync(userIdentifier, product);
    }

    public static Task<InMemoryCartRepository> WithEmptyCartAsync(string userIdentifier)
    {
        return WithProductsAsync(userIdentifier);
    }

    public static async Task<InMemoryCartRepository> WithProductsAsync(string userIdentifier, params Product[] products)
    {
        var cart = CartFactory.CreateCart(userIdentifier);
        AddProducts(cart, products);
        var repository = new InMemoryCartRepository();
        await repository.SaveAsync(cart);
        return repository;
    }

    public static Task<CartEntity?> LoadCartAsync(InMemoryCartRepository repository, string userIdentifier)
    {
        return repository.GetByUserIdentifierAsync(userIdentifier);
    }

    private static void AddProducts(CartEntity cart, Product[] products)
    {
        foreach (var product in products)
            cart.AddProduct(product);
    }
}
