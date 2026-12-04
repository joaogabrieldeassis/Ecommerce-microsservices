namespace EShop.Cart.Application.Commands;

public record DecreaseProductQuantityCommand(string UserIdentifier, Guid Id) : ICommandRequest;