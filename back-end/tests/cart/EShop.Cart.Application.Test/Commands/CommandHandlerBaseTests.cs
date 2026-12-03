namespace EShop.Cart.Application.Test.Commands;

public class CommandHandlerBaseTests
{
    private readonly INotifier _notifier = new Notifier();

    private TestableCommandHandler CreateHandler(Guid userId)
    {
        return new TestableCommandHandler(_notifier, HttpContextAccessorFactory.Create(userId));
    }

    [Fact]
    public void CommandHandlerBase_GetUserId_ValidClaim_ReturnsUserId()
    {
        //Arrange
        var userId = Guid.NewGuid();
        var handler = CreateHandler(userId);

        //Act
        var result = handler.GetUserIdPublic();

        //Assert
        Assert.Equal(userId, result);
    }

    [Fact]
    public void CommandHandlerBase_GetUserId_DifferentClaim_ReturnsThatUserId()
    {
        //Arrange
        var userId = Guid.NewGuid();
        var handler = CreateHandler(userId);

        //Act
        var result = handler.GetUserIdPublic();

        //Assert
        Assert.NotEqual(Guid.Empty, result);
    }

    [Fact]
    public void CommandHandlerBase_Notify_StringMessage_AddsNotification()
    {
        //Arrange
        var handler = CreateHandler(Guid.NewGuid());

        //Act
        handler.NotifyPublic("erro");

        //Assert
        Assert.True(_notifier.HasNotification());
    }

    [Fact]
    public void CommandHandlerBase_Notify_StringMessage_StoresMessage()
    {
        //Arrange
        var handler = CreateHandler(Guid.NewGuid());

        //Act
        handler.NotifyPublic("erro");

        //Assert
        Assert.Equal("erro", _notifier.GetNotifications().Single().Message);
    }

    [Fact]
    public void CommandHandlerBase_Notify_ValidationResultWithErrors_AddsAllNotifications()
    {
        //Arrange
        var handler = CreateHandler(Guid.NewGuid());
        var failures = new List<ValidationFailure> { new("Name", "a"), new("Price", "b") };

        //Act
        handler.NotifyPublic(new ValidationResult(failures));

        //Assert
        Assert.Equal(2, _notifier.GetNotifications().Count);
    }

    [Fact]
    public void CommandHandlerBase_Notify_ValidationResultWithoutErrors_AddsNothing()
    {
        //Arrange
        var handler = CreateHandler(Guid.NewGuid());

        //Act
        handler.NotifyPublic(new ValidationResult());

        //Assert
        Assert.False(_notifier.HasNotification());
    }

    [Fact]
    public void CommandHandlerBase_TheEntityIsValid_ValidEntity_ReturnsTrue()
    {
        //Arrange
        var handler = CreateHandler(Guid.NewGuid());
        var product = CartFactory.CreateProduct();

        //Act
        var result = handler.TheEntityIsValidPublic(new ProductNameValidator(), product);

        //Assert
        Assert.True(result);
    }

    [Fact]
    public void CommandHandlerBase_TheEntityIsValid_InvalidEntity_ReturnsFalse()
    {
        //Arrange
        var handler = CreateHandler(Guid.NewGuid());
        var product = new Product(Guid.NewGuid(), string.Empty, 10, 100m);

        //Act
        var result = handler.TheEntityIsValidPublic(new ProductNameValidator(), product);

        //Assert
        Assert.False(result);
    }

    [Fact]
    public void CommandHandlerBase_TheEntityIsValid_InvalidEntity_Notifies()
    {
        //Arrange
        var handler = CreateHandler(Guid.NewGuid());
        var product = new Product(Guid.NewGuid(), string.Empty, 10, 100m);

        //Act
        handler.TheEntityIsValidPublic(new ProductNameValidator(), product);

        //Assert
        Assert.True(_notifier.HasNotification());
    }
}
