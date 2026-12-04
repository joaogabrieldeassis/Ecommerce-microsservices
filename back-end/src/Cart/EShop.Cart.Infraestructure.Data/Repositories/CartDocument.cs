namespace EShop.Cart.Infraestructure.Data.Repositories;

internal sealed class CartDocument
{
    public string UserIdentifier { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public decimal TotalValue { get; set; }
    public List<ProductDocument> Products { get; set; } = [];
}

internal sealed class ProductDocument
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal TotalValue { get; set; }
}
