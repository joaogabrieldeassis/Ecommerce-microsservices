namespace EShop.Cart.Api.Controllers;

[Route("api/[controller]")]
public class CartController(INotifier notifier,
                            IMediator mediator,
                            ICartQuerieApplication cartQuerie) : MainController(notifier)
{
    private readonly IMediator _mediator = mediator;
    private readonly ICartQuerieApplication _cartQuerie = cartQuerie;

    [HttpGet("get-cart")]
    public async Task<ActionResult> GetCartAsync(string userIdentifier, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        return CustomResponse(await _cartQuerie.GetCartUserAsync(userIdentifier, cancellationToken));
    }

    [HttpPost("add-item-cart")]
    public async Task<ActionResult> AddItemCartAsync(AddProductInCartCommand command, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        await _mediator.Send(command, cancellationToken);
        return CustomResponse(await _cartQuerie.GetCartUserAsync(command.UserIdentifier, cancellationToken));
    }

    [HttpPut("remove-item-cart")]
    public async Task<ActionResult> RemoveItemCartAsync(RemoveProductCartCommand command, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        await _mediator.Send(command, cancellationToken);
        return CustomResponse(await _cartQuerie.GetCartUserAsync(command.UserIdentifier, cancellationToken));
    }

    [HttpPut("increase-item-quantity")]
    public async Task<ActionResult> IncreaseItemQuantityAsync(IncreaseProductQuantityCommand command,
                                                              CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        await _mediator.Send(command, cancellationToken);
        return CustomResponse(await _cartQuerie.GetCartUserAsync(command.UserIdentifier, cancellationToken));
    }

    [HttpPut("decrease-item-quantity")]
    public async Task<ActionResult> DecreaseItemQuantityAsync(DecreaseProductQuantityCommand command,
                                                              CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        await _mediator.Send(command, cancellationToken);
        return CustomResponse(await _cartQuerie.GetCartUserAsync(command.UserIdentifier, cancellationToken));
    }
}
