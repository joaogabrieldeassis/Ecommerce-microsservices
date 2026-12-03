namespace EShop.Cart.Api.Test;

public class CartControllerTests
{
    private readonly Mock<IMediator> _mediator = new();
    private readonly Mock<ICartQuerieApplication> _querie = new();
    private readonly INotifier _notifier = new Notifier();

    private CartController CreateController()
    {
        return new CartController(_notifier, _mediator.Object, _querie.Object);
    }

    private static AddProductInCartCommand CreateAddCommand()
    {
        return new AddProductInCartCommand(Guid.NewGuid(), "Camisa", 100m, 1);
    }

    [Fact]
    public async Task CartController_GetCartAsync_ExistingCart_ReturnsOk()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new CartEntity(Guid.NewGuid()));
        var controller = CreateController();

        //Act
        var result = await controller.GetCartAsync(CancellationToken.None);

        //Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CartController_GetCartAsync_CallsQuerie()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new CartEntity(Guid.NewGuid()));
        var controller = CreateController();

        //Act
        await controller.GetCartAsync(CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_AddItemCartAsync_SendsAddProductCommand()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new CartEntity(Guid.NewGuid()));
        _mediator.Setup(m => m.Send(It.IsAny<AddProductInCartCommand>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var controller = CreateController();

        //Act
        await controller.AddItemCartAsync(CreateAddCommand(), CancellationToken.None);

        //Assert
        _mediator.Verify(m => m.Send(It.IsAny<AddProductInCartCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_AddItemCartAsync_ReturnsCartFromQuerie()
    {
        //Arrange
        var cart = new CartEntity(Guid.NewGuid());
        _querie.Setup(q => q.GetCartUserAsync(It.IsAny<CancellationToken>())).ReturnsAsync(cart);
        _mediator.Setup(m => m.Send(It.IsAny<AddProductInCartCommand>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var controller = CreateController();

        //Act
        var result = await controller.AddItemCartAsync(CreateAddCommand(), CancellationToken.None);

        //Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CartController_AddItemCartAsync_CallsQuerieAfterSend()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new CartEntity(Guid.NewGuid()));
        _mediator.Setup(m => m.Send(It.IsAny<AddProductInCartCommand>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var controller = CreateController();

        //Act
        await controller.AddItemCartAsync(CreateAddCommand(), CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_RemoveItemCartAsync_ValidCommand_SendsCommand()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new CartEntity(Guid.NewGuid()));
        _mediator.Setup(m => m.Send(It.IsAny<RemoveProductCartCommand>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var controller = CreateController();

        //Act
        await controller.RemoveItemCartAsync(new RemoveProductCartCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        _mediator.Verify(m => m.Send(It.IsAny<RemoveProductCartCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_RemoveItemCartAsync_ValidCommand_ReturnsOk()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new CartEntity(Guid.NewGuid()));
        _mediator.Setup(m => m.Send(It.IsAny<RemoveProductCartCommand>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var controller = CreateController();

        //Act
        var result = await controller.RemoveItemCartAsync(new RemoveProductCartCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CartController_RemoveItemCartAsync_CallsQuerieAfterSend()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new CartEntity(Guid.NewGuid()));
        _mediator.Setup(m => m.Send(It.IsAny<RemoveProductCartCommand>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var controller = CreateController();

        //Act
        await controller.RemoveItemCartAsync(new RemoveProductCartCommand(Guid.NewGuid()), CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
