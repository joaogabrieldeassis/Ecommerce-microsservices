namespace EShop.Cart.Application.Queries;

public class CartQuerieApplication(ICartRepository cartRepository, IHttpContextAccessor httpContext)
    : ICartQuerieApplication
{
    private readonly ICartRepository _cartRepository = cartRepository;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContext;

    public Task<Domain.AggregatesModel.CartAggregate.Cart?> GetCartUserAsync(CancellationToken cancellationToken)
    {
        return _cartRepository.GetByUserIdAsync(GetUserId(), cancellationToken);
    }

    private Guid GetUserId()
    {
        return Guid.Parse(_httpContextAccessor.HttpContext!.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }
}
