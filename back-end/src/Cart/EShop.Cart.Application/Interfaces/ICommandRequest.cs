namespace EShop.Cart.Application.Interfaces;

public interface ICommandRequest<out TResponse> : IRequest<TResponse>;

public interface ICommandRequest : IRequest, ICommandRequest<Unit>;
