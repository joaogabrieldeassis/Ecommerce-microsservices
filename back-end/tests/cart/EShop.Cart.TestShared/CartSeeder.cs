namespace EShop.Cart.TestShared;

public static class CartSeeder
{
    public static async Task<CartContext> WithCartAsync(Guid userId, Product product)
    {
        var context = TestContextFactory.CreateContext();
        var cart = CartFactory.CreateCart(userId);
        cart.AddProduct(CartFactory.CreateProductCart(product));

        context.Products.Add(product);
        context.Carts.Add(cart);
        await context.SaveChangesAsync();

        return context;
    }

    public static async Task<CartContext> WithProductAsync(Product product)
    {
        var context = TestContextFactory.CreateContext();
        context.Products.Add(product);
        await context.SaveChangesAsync();

        return context;
    }

    public static async Task<CartContext> WithEmptyCartAsync(Guid userId)
    {
        var context = TestContextFactory.CreateContext();
        context.Carts.Add(CartFactory.CreateCart(userId));
        await context.SaveChangesAsync();

        return context;
    }

    public static async Task<CartContext> WithEmptyCartAndProductAsync(Guid userId, Product product)
    {
        var context = TestContextFactory.CreateContext();
        context.Carts.Add(CartFactory.CreateCart(userId));
        context.Products.Add(product);
        await context.SaveChangesAsync();

        return context;
    }

    public static async Task AddCartWithProductAsync(CartContext context, Guid userId, Product product)
    {
        var cart = CartFactory.CreateCart(userId);
        cart.AddProduct(CartFactory.CreateProductCart(product));
        context.Carts.Add(cart);
        await context.SaveChangesAsync();
    }

    public static async Task<CartEntity?> LoadCartAsync(CartContext context, Guid userId)
    {
        return await context.Carts
                            .Include(c => c.Products)
                            .FirstOrDefaultAsync(c => c.UserId == userId && !c.IsDeleted);
    }
}
