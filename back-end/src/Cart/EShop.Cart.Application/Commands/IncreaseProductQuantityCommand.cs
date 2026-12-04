namespace EShop.Cart.Application.Commands;

public record IncreaseProductQuantityCommand(string UserIdentifier, Guid Id) : ICommandRequest;