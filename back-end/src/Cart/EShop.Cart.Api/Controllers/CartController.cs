namespace EShop.Cart.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class CartController(INotifier notifier,
                            IMediator mediator,
                            ICartQuerieApplication cartQuerie) : MainController(notifier)
{
    private readonly IMediator _mediator = mediator;
    private readonly ICartQuerieApplication _cartQuerie = cartQuerie;

    [HttpGet("get-cart")]
    public async Task<ActionResult> GetCartAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);
        var cart = await _cartQuerie.GetCartUserAsync(cancellationToken);

        return Ok(cart);
    }

    [HttpPost("add-item-cart")]
    public async Task<ActionResult> AddItemCartAsync(AddProductInCartCommand command, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        await _mediator.Send(command, cancellationToken);
        return CustomResponse(await _cartQuerie.GetCartUserAsync(cancellationToken));
    }

    [HttpPut("remove-item-cart")]
    public async Task<ActionResult> RemoveItemCartAsync(RemoveProductCartCommand command, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        await _mediator.Send(command, cancellationToken);
        return CustomResponse(await _cartQuerie.GetCartUserAsync(cancellationToken));
    }
}
