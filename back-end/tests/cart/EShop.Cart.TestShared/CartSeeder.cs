namespace EShop.Cart.TestShared;

public static class CartSeeder
{
    public static async Task<InMemoryCartRepository> WithCartAsync(string userIdentifier, Product product)
    {
        var repository = new InMemoryCartRepository();
        await repository.SaveAsync(CartFactory.CreateCartWithProduct(userIdentifier, product));
        return repository;
    }

    public static async Task<InMemoryCartRepository> WithEmptyCartAsync(string userIdentifier)
    {
        var repository = new InMemoryCartRepository();
        await repository.SaveAsync(CartFactory.CreateCart(userIdentifier));
        return repository;
    }

    public static Task<CartEntity?> LoadCartAsync(InMemoryCartRepository repository, string userIdentifier)
    {
        return repository.GetByUserIdentifierAsync(userIdentifier);
    }
}
