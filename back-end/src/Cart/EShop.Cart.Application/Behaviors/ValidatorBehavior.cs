namespace EShop.Cart.Application.Behaviors;

public class ValidatorBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators,
                                                    ILogger<ValidatorBehavior<TRequest, TResponse>> logger,
                                                    INotifier notifier)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICommandRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request,
                                        RequestHandlerDelegate<TResponse> next,
                                        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next();

        return await ValidateAndContinueAsync(request, next, cancellationToken);
    }

    private async Task<TResponse> ValidateAndContinueAsync(TRequest request,
                                                           RequestHandlerDelegate<TResponse> next,
                                                           CancellationToken cancellationToken)
    {
        var requestType = typeof(TRequest).Name;
        logger.LogInformation("Validating request {RequestType}", requestType);

        var failures = await CollectFailuresAsync(request, cancellationToken);
        if (failures.Count == 0)
            return await next();

        NotifyFailures(requestType, failures);
        return default!;
    }

    private async Task<List<ValidationFailure>> CollectFailuresAsync(TRequest request,
                                                                     CancellationToken cancellationToken)
    {
        var validationResults = await Task.WhenAll(
            validators.Select(validator => validator.ValidateAsync(request, cancellationToken)));

        return validationResults.SelectMany(result => result.Errors)
                                .Where(error => error is not null)
                                .ToList();
    }

    private void NotifyFailures(string requestType, List<ValidationFailure> failures)
    {
        foreach (var failure in failures.Where(f => !string.IsNullOrWhiteSpace(f.ErrorMessage)))
            notifier.Handle(new Notification(failure.ErrorMessage));

        logger.LogWarning("Validation errors on {RequestType}: {@Errors}", requestType, failures);
    }
}
