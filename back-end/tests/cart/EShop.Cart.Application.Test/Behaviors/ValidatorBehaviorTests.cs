namespace EShop.Cart.Application.Test.Behaviors;

public class ValidatorBehaviorTests
{
    private readonly INotifier _notifier = new Notifier();
    private readonly Mock<ILogger<ValidatorBehavior<RemoveProductCartCommand, Unit>>> _logger = new();
    private bool _nextCalled;

    private ValidatorBehavior<RemoveProductCartCommand, Unit> CreateBehavior(
        params IValidator<RemoveProductCartCommand>[] validators)
    {
        return new ValidatorBehavior<RemoveProductCartCommand, Unit>(validators, _logger.Object, _notifier);
    }

    private static RemoveProductCartCommand CreateCommand()
    {
        return new RemoveProductCartCommand(Guid.NewGuid().ToString(), Guid.NewGuid());
    }

    private Task<Unit> Next()
    {
        _nextCalled = true;
        return Task.FromResult(Unit.Value);
    }

    [Fact]
    public async Task ValidatorBehavior_Handle_NoValidators_CallsNext()
    {
        //Arrange
        var behavior = CreateBehavior();

        //Act
        await behavior.Handle(CreateCommand(), Next, CancellationToken.None);

        //Assert
        Assert.True(_nextCalled);
    }

    [Fact]
    public async Task ValidatorBehavior_Handle_ValidCommand_CallsNext()
    {
        //Arrange
        var behavior = CreateBehavior(new PassingRemoveProductValidator());

        //Act
        await behavior.Handle(CreateCommand(), Next, CancellationToken.None);

        //Assert
        Assert.True(_nextCalled);
    }

    [Fact]
    public async Task ValidatorBehavior_Handle_InvalidCommand_DoesNotCallNext()
    {
        //Arrange
        var behavior = CreateBehavior(new FailingCommandValidator("erro"));

        //Act
        await behavior.Handle(CreateCommand(), Next, CancellationToken.None);

        //Assert
        Assert.False(_nextCalled);
    }

    [Fact]
    public async Task ValidatorBehavior_Handle_InvalidCommand_Notifies()
    {
        //Arrange
        var behavior = CreateBehavior(new FailingCommandValidator("erro"));

        //Act
        await behavior.Handle(CreateCommand(), Next, CancellationToken.None);

        //Assert
        Assert.True(_notifier.HasNotification());
    }

    [Fact]
    public async Task ValidatorBehavior_Handle_InvalidCommand_StoresMessage()
    {
        //Arrange
        var behavior = CreateBehavior(new FailingCommandValidator("campo inválido"));

        //Act
        await behavior.Handle(CreateCommand(), Next, CancellationToken.None);

        //Assert
        Assert.Equal("campo inválido", _notifier.GetNotifications().Single().Message);
    }

    [Fact]
    public async Task ValidatorBehavior_Handle_MultipleFailures_NotifiesAll()
    {
        //Arrange
        var behavior = CreateBehavior(
            new FailingCommandValidator("erro 1"),
            new FailingCommandValidator("erro 2"));

        //Act
        await behavior.Handle(CreateCommand(), Next, CancellationToken.None);

        //Assert
        Assert.Equal(2, _notifier.GetNotifications().Count);
    }

    private sealed class PassingRemoveProductValidator : AbstractValidator<RemoveProductCartCommand>;
}
