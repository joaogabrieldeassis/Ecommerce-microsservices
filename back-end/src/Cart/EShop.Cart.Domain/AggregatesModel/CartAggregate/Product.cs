using EShop.Shared.Entities;

namespace EShop.Cart.Domain.AggregatesModel.CartAggregate;

public class Product : Entity
{
    const int FirstProduct = 1;

    public Product() { }

    public Product(Guid id, string name, decimal price)
        : base(id)
    {        
        Name = name;
        Price = price;
        Quantity = FirstProduct;
        UpdateTotalValue();
    }

    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Quantity { get; private set; }
    public decimal TotalValue { get; private set; }

    public void IncreaseQuantity(int amount = 1)
    {
        Quantity += amount;
        UpdateTotalValue();
    }

    public void DecreaseQuantity(int amount = 1)
    {
        Quantity -= amount;
        UpdateTotalValue();
    }

    private void UpdateTotalValue()
    {
        TotalValue = Quantity * Price;
    }
}