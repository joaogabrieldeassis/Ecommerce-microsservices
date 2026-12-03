namespace EShop.Cart.Api.Extensions;

public static class ResolveDepenciInjectionExtensions
{
    public static IServiceCollection ResolveDepenciInjection(this IServiceCollection services, IConfiguration configuration)
    {
        services.ResolveDependiciInjection();
        services.ResolveCommands();
        services.AddCartRedis(configuration);

        return services;
    }

    private static IServiceCollection ResolveDependiciInjection(this IServiceCollection services)
    {
        services.AddScoped<INotifier, Notifier>();
        services.AddScoped<ICartQuerieApplication, CartQuerieApplication>();

        return services;
    }

    private static IServiceCollection ResolveCommands(this IServiceCollection services)
    {
        services.AddScoped<IRequestHandler<AddProductInCartCommand>, AddProductInCartCommandHandler>();
        services.AddScoped<IRequestHandler<RemoveProductCartCommand>, RemoveProductCartCommandHandler>();
        services.AddScoped<IValidator<AddProductInCartCommand>, AddProductInCartCommandValidation>();
        services.AddScoped<IValidator<RemoveProductCartCommand>, RemoveProductCartCommandValidation>();

        return services;
    }
}
