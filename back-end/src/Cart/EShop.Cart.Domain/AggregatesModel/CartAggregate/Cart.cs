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

    public void AddProduct(Product product)
    {
        Products.Add(product);
        UpdateTotalValue();
    }

    public void RemoveProduct(Guid productId)
    {
        Products.Remove(Products.First(product => product.Id == productId));
        UpdateTotalValue();
    }

    public void IncreaseProductQuantity(Guid productId)
    {
        Products.First(product => product.Id == productId).IncreaseQuantity();
        UpdateTotalValue();
    }

    public void DecreaseProductQuantity(Guid productId)
    {
        Products.First(product => product.Id == productId).DecreaseQuantity();
        UpdateTotalValue();
    }

    public void Delete()
    {
        IsDeleted = true;
    }

    private void UpdateTotalValue()
    {
        TotalValue = Products.Sum(product => product.TotalValue);
    }
}