namespace EShop.Cart.TestShared;

public static class CartFactory
{
    public static Product CreateProduct(string name = "Camisa", int quantityInStock = 10, decimal price = 100m)
    {
        return new Product(Guid.NewGuid(), name, quantityInStock, price);
    }

    public static ProductCart CreateProductCart(Product product)
    {
        return new ProductCart(product.Id, product.Name, product.QuantityInStock, product.Price);
    }

    public static CartEntity CreateCart(Guid userId)
    {
        return new CartEntity(userId);
    }
}
