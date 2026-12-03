namespace EShop.Cart.TestShared;

public static class CartSeeder
{
    public static async Task<InMemoryCartRepository> WithCartAsync(Guid userId, Product product)
    {
        var repository = new InMemoryCartRepository();
        await repository.SaveAsync(CartFactory.CreateCartWithProduct(userId, product));
        return repository;
    }

    public static async Task<InMemoryCartRepository> WithEmptyCartAsync(Guid userId)
    {
        var repository = new InMemoryCartRepository();
        await repository.SaveAsync(CartFactory.CreateCart(userId));
        return repository;
    }

    public static Task<CartEntity?> LoadCartAsync(InMemoryCartRepository repository, Guid userId)
    {
        return repository.GetByUserIdAsync(userId);
    }
}
