namespace EShop.Cart.Application.Test.Helpers;

public class TestableCommandHandler(INotifier notifier, IHttpContextAccessor httpContext)
    : CommandHandlerBase(notifier, httpContext)
{
    public Guid GetUserIdPublic()
    {
        return GetUserId();
    }

    public void NotifyPublic(string message)
    {
        Notify(message);
    }

    public void NotifyPublic(ValidationResult validationResult)
    {
        Notify(validationResult);
    }

    public bool TheEntityIsValidPublic<TV, TE>(TV validator, TE entity)
        where TV : AbstractValidator<TE> where TE : Entity
    {
        return TheEntityIsValid(validator, entity);
    }
}
