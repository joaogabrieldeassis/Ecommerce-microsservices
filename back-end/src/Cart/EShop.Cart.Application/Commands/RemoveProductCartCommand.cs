namespace EShop.Cart.Application.Commands;

public record RemoveProductCartCommand(string UserIdentifier, Guid Id) : ICommandRequest;
