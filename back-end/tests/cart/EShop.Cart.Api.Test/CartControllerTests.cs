namespace EShop.Cart.Api.Test;

public class CartControllerTests
{
    private readonly Mock<IMediator> _mediator = new();
    private readonly Mock<ICartQuerieApplication> _querie = new();
    private readonly INotifier _notifier = new Notifier();
    private readonly string _userIdentifier = Guid.NewGuid().ToString();

    private CartController CreateController()
    {
        return new CartController(_notifier, _mediator.Object, _querie.Object);
    }

    private CartController CreateInvalidController()
    {
        var controller = CreateController();
        controller.ModelState.AddModelError("UserIdentifier", "Identificador do usuário é obrigatório.");
        return controller;
    }

    private AddProductInCartCommand CreateAddCommand()
    {
        return new AddProductInCartCommand(_userIdentifier, Guid.NewGuid(), "Camisa", 100m);
    }

    private RemoveProductCartCommand CreateRemoveCommand()
    {
        return new RemoveProductCartCommand(_userIdentifier, Guid.NewGuid());
    }

    private IncreaseProductQuantityCommand CreateIncreaseCommand()
    {
        return new IncreaseProductQuantityCommand(_userIdentifier, Guid.NewGuid());
    }

    private DecreaseProductQuantityCommand CreateDecreaseCommand()
    {
        return new DecreaseProductQuantityCommand(_userIdentifier, Guid.NewGuid());
    }

    [Fact]
    public async Task CartController_GetCartAsync_ExistingCart_ReturnsOk()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()))
               .ReturnsAsync(new CartEntity(_userIdentifier));
        var controller = CreateController();

        //Act
        var result = await controller.GetCartAsync(_userIdentifier, CancellationToken.None);

        //Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CartController_GetCartAsync_CallsQuerie()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()))
               .ReturnsAsync(new CartEntity(_userIdentifier));
        var controller = CreateController();

        //Act
        await controller.GetCartAsync(_userIdentifier, CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_GetCartAsync_NoCart_ReturnsOk()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()))
               .ReturnsAsync((CartEntity?)null);
        var controller = CreateController();

        //Act
        var result = await controller.GetCartAsync(_userIdentifier, CancellationToken.None);

        //Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Null(ok.Value);
    }

    [Fact]
    public async Task CartController_GetCartAsync_ReturnsQueriedCart()
    {
        //Arrange
        var cart = new CartEntity(_userIdentifier);
        _querie.Setup(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>())).ReturnsAsync(cart);
        var controller = CreateController();

        //Act
        var result = await controller.GetCartAsync(_userIdentifier, CancellationToken.None);

        //Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(cart, ok.Value);
    }

    [Fact]
    public async Task CartController_GetCartAsync_InvalidModel_ReturnsBadRequest()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        var result = await controller.GetCartAsync(_userIdentifier, CancellationToken.None);

        //Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CartController_GetCartAsync_InvalidModel_DoesNotCallQuerie()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        await controller.GetCartAsync(_userIdentifier, CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CartController_AddItemCartAsync_SendsAddProductCommand()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()))
               .ReturnsAsync(new CartEntity(_userIdentifier));
        _mediator.Setup(m => m.Send(It.IsAny<AddProductInCartCommand>(), It.IsAny<CancellationToken>()))
                 .Returns(Task.CompletedTask);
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
        var cart = new CartEntity(_userIdentifier);
        _querie.Setup(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>())).ReturnsAsync(cart);
        _mediator.Setup(m => m.Send(It.IsAny<AddProductInCartCommand>(), It.IsAny<CancellationToken>()))
                 .Returns(Task.CompletedTask);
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
        _querie.Setup(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()))
               .ReturnsAsync(new CartEntity(_userIdentifier));
        _mediator.Setup(m => m.Send(It.IsAny<AddProductInCartCommand>(), It.IsAny<CancellationToken>()))
                 .Returns(Task.CompletedTask);
        var controller = CreateController();

        //Act
        await controller.AddItemCartAsync(CreateAddCommand(), CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_AddItemCartAsync_InvalidModel_ReturnsBadRequest()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        var result = await controller.AddItemCartAsync(CreateAddCommand(), CancellationToken.None);

        //Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CartController_AddItemCartAsync_InvalidModel_DoesNotSend()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        await controller.AddItemCartAsync(CreateAddCommand(), CancellationToken.None);

        //Assert
        _mediator.Verify(m => m.Send(It.IsAny<AddProductInCartCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CartController_AddItemCartAsync_InvalidModel_DoesNotCallQuerie()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        await controller.AddItemCartAsync(CreateAddCommand(), CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CartController_RemoveItemCartAsync_ValidCommand_SendsCommand()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()))
               .ReturnsAsync(new CartEntity(_userIdentifier));
        _mediator.Setup(m => m.Send(It.IsAny<RemoveProductCartCommand>(), It.IsAny<CancellationToken>()))
                 .Returns(Task.CompletedTask);
        var controller = CreateController();

        //Act
        await controller.RemoveItemCartAsync(CreateRemoveCommand(), CancellationToken.None);

        //Assert
        _mediator.Verify(m => m.Send(It.IsAny<RemoveProductCartCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_RemoveItemCartAsync_ValidCommand_ReturnsOk()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()))
               .ReturnsAsync(new CartEntity(_userIdentifier));
        _mediator.Setup(m => m.Send(It.IsAny<RemoveProductCartCommand>(), It.IsAny<CancellationToken>()))
                 .Returns(Task.CompletedTask);
        var controller = CreateController();

        //Act
        var result = await controller.RemoveItemCartAsync(CreateRemoveCommand(), CancellationToken.None);

        //Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CartController_RemoveItemCartAsync_CallsQuerieAfterSend()
    {
        //Arrange
        _querie.Setup(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()))
               .ReturnsAsync(new CartEntity(_userIdentifier));
        _mediator.Setup(m => m.Send(It.IsAny<RemoveProductCartCommand>(), It.IsAny<CancellationToken>()))
                 .Returns(Task.CompletedTask);
        var controller = CreateController();

        //Act
        await controller.RemoveItemCartAsync(CreateRemoveCommand(), CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_RemoveItemCartAsync_InvalidModel_ReturnsBadRequest()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        var result = await controller.RemoveItemCartAsync(CreateRemoveCommand(), CancellationToken.None);

        //Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CartController_RemoveItemCartAsync_InvalidModel_DoesNotSend()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        await controller.RemoveItemCartAsync(CreateRemoveCommand(), CancellationToken.None);

        //Assert
        _mediator.Verify(m => m.Send(It.IsAny<RemoveProductCartCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CartController_RemoveItemCartAsync_InvalidModel_DoesNotCallQuerie()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        await controller.RemoveItemCartAsync(CreateRemoveCommand(), CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CartController_IncreaseItemQuantityAsync_SendsCommand()
    {
        //Arrange
        SetupCartQuery();
        var controller = CreateController();

        //Act
        await controller.IncreaseItemQuantityAsync(CreateIncreaseCommand(), CancellationToken.None);

        //Assert
        _mediator.Verify(m => m.Send(It.IsAny<IncreaseProductQuantityCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_IncreaseItemQuantityAsync_ReturnsOk()
    {
        //Arrange
        SetupCartQuery();
        var controller = CreateController();

        //Act
        var result = await controller.IncreaseItemQuantityAsync(CreateIncreaseCommand(), CancellationToken.None);

        //Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CartController_IncreaseItemQuantityAsync_CallsQuerieAfterSend()
    {
        //Arrange
        SetupCartQuery();
        var controller = CreateController();

        //Act
        await controller.IncreaseItemQuantityAsync(CreateIncreaseCommand(), CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_IncreaseItemQuantityAsync_InvalidModel_ReturnsBadRequest()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        var result = await controller.IncreaseItemQuantityAsync(CreateIncreaseCommand(), CancellationToken.None);

        //Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CartController_IncreaseItemQuantityAsync_InvalidModel_DoesNotSend()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        await controller.IncreaseItemQuantityAsync(CreateIncreaseCommand(), CancellationToken.None);

        //Assert
        _mediator.Verify(m => m.Send(It.IsAny<IncreaseProductQuantityCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CartController_IncreaseItemQuantityAsync_InvalidModel_DoesNotCallQuerie()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        await controller.IncreaseItemQuantityAsync(CreateIncreaseCommand(), CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CartController_DecreaseItemQuantityAsync_SendsCommand()
    {
        //Arrange
        SetupCartQuery();
        var controller = CreateController();

        //Act
        await controller.DecreaseItemQuantityAsync(CreateDecreaseCommand(), CancellationToken.None);

        //Assert
        _mediator.Verify(m => m.Send(It.IsAny<DecreaseProductQuantityCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_DecreaseItemQuantityAsync_ReturnsOk()
    {
        //Arrange
        SetupCartQuery();
        var controller = CreateController();

        //Act
        var result = await controller.DecreaseItemQuantityAsync(CreateDecreaseCommand(), CancellationToken.None);

        //Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CartController_DecreaseItemQuantityAsync_CallsQuerieAfterSend()
    {
        //Arrange
        SetupCartQuery();
        var controller = CreateController();

        //Act
        await controller.DecreaseItemQuantityAsync(CreateDecreaseCommand(), CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CartController_DecreaseItemQuantityAsync_InvalidModel_ReturnsBadRequest()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        var result = await controller.DecreaseItemQuantityAsync(CreateDecreaseCommand(), CancellationToken.None);

        //Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CartController_DecreaseItemQuantityAsync_InvalidModel_DoesNotSend()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        await controller.DecreaseItemQuantityAsync(CreateDecreaseCommand(), CancellationToken.None);

        //Assert
        _mediator.Verify(m => m.Send(It.IsAny<DecreaseProductQuantityCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CartController_DecreaseItemQuantityAsync_InvalidModel_DoesNotCallQuerie()
    {
        //Arrange
        var controller = CreateInvalidController();

        //Act
        await controller.DecreaseItemQuantityAsync(CreateDecreaseCommand(), CancellationToken.None);

        //Assert
        _querie.Verify(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()), Times.Never);
    }

    private void SetupCartQuery()
    {
        _querie.Setup(q => q.GetCartUserAsync(_userIdentifier, It.IsAny<CancellationToken>()))
               .ReturnsAsync(new CartEntity(_userIdentifier));
        _mediator.Setup(m => m.Send(It.IsAny<IncreaseProductQuantityCommand>(), It.IsAny<CancellationToken>()))
                 .Returns(Task.CompletedTask);
        _mediator.Setup(m => m.Send(It.IsAny<DecreaseProductQuantityCommand>(), It.IsAny<CancellationToken>()))
                 .Returns(Task.CompletedTask);
    }
}
