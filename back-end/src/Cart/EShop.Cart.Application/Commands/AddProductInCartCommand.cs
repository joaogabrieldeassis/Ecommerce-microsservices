namespace EShop.Cart.Application.Commands;

public record AddProductInCartCommand(Guid Id, string Name, decimal Price, int Quantity) : IRequest;
