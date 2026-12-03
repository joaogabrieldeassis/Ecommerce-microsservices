using EShop.Shared.Entities;
using EShop.Shared.Interfaces;

namespace EShop.Cart.Domain.AggregatesModel.CartAggregate;

public class Cart : Entity, IAggregateRoot
{
    public Cart() { }

    public Cart(string userIdentifier)
    {
        UserIdentifier = userIdentifier;
        IsDeleted = false;
    }

    public string UserIdentifier { get; private set; } = string.Empty;
    public bool IsDeleted { get; private set; }
    public List<Product> Products { get; private set; } = [];
    public decimal TotalValue { get; private set; }

    public void AddOrIncreaseProduct(Product product)
    {
        var existing = Products.FirstOrDefault(p => p.Id == product.Id);
        if (existing is null)
            Products.Add(product);
        else
            existing.IncreaseQuantity(product.Quantity);

        UpdateTotalValue();
    }

    public void RemoveOrDecreaseProduct(Guid productId)
    {
        var product = FindProduct(productId);
        if (product.Quantity > 1)
            product.DecreaseQuantity();
        else
            Products.Remove(product);

        UpdateTotalValue();
    }

    public void Delete()
    {
        IsDeleted = true;
    }

    private Product FindProduct(Guid productId)
    {
        return Products.First(p => p.Id == productId);
    }

    private void UpdateTotalValue()
    {
        TotalValue = Products.Sum(p => p.TotalValue);
    }
}
