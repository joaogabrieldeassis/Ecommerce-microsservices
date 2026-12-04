using EShop.Cart.Domain.AggregatesModel.CartAggregate;
using CartEntity = EShop.Cart.Domain.AggregatesModel.CartAggregate.Cart;

namespace EShop.Cart.Infraestructure.Data.Repositories;

internal static class CartDocumentMapper
{
    public static CartDocument ToDocument(CartEntity cart)
    {
        return new CartDocument
        {
            UserIdentifier = cart.UserIdentifier,
            IsDeleted = cart.IsDeleted,
            TotalValue = cart.TotalValue,
            Products = cart.Products.Select(ToProductDocument).ToList()
        };
    }

    public static CartEntity ToDomain(CartDocument document)
    {
        var cart = new CartEntity(document.UserIdentifier);
        foreach (var product in document.Products)
            cart.AddProduct(ToProduct(product));

        if (document.IsDeleted)
            cart.Delete();

        return cart;
    }

    private static ProductDocument ToProductDocument(Product product)
    {
        return new ProductDocument
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Quantity = product.Quantity,
            TotalValue = product.TotalValue
        };
    }

    private static Product ToProduct(ProductDocument document)
    {
        var product = new Product(document.Id, document.Name, document.Price);
        ApplyStoredQuantity(product, document.Quantity);
        return product;
    }

    private static void ApplyStoredQuantity(Product product, int quantity)
    {
        for (var current = 1; current < quantity; current++)
            product.IncreaseQuantity();
    }
}
