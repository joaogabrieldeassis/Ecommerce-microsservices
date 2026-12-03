namespace EShop.Cart.TestShared;

public static class TestContextFactory
{
    public static CartContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<CartContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .EnableSensitiveDataLogging()
            .Options;

        return new CartContext(options);
    }
}
