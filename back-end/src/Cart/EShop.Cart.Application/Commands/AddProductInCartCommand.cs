namespace EShop.Cart.Application.Commands;

public record AddProductInCartCommand(string UserIdentifier, Guid Id, string Name, decimal Price, int Quantity)
    : ICommandRequest;
